using System;
using System.Collections.Generic;
using System.IO;
using System.Management;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class DriverInfo
    {
        public string DeviceName { get; set; }
        public string DriverVersion { get; set; }
        public string DriverDate { get; set; }
        public string Manufacturer { get; set; }
        public string InfName { get; set; }
    }

    public class DriverBackup
    {
        private readonly Logger _log;

        public DriverBackup(Logger log)
        {
            _log = log;
        }

        public async Task<List<DriverInfo>> GetInstalledDriversAsync(CancellationToken token)
        {
            _log.Header("=== 설치된 드라이버 목록 조회 ===");
            var drivers = new List<DriverInfo>();

            await Task.Run(() =>
            {
                try
                {
                    using (var searcher = new ManagementObjectSearcher(
                        "SELECT DeviceName, DriverVersion, DriverDate, Manufacturer, InfName FROM Win32_PnPSignedDriver"))
                    {
                        foreach (ManagementObject driver in searcher.Get())
                        {
                            if (token.IsCancellationRequested) break;

                            try
                            {
                                drivers.Add(new DriverInfo
                                {
                                    DeviceName = SafeGet(driver, "DeviceName", "(알 수 없음)"),
                                    DriverVersion = SafeGet(driver, "DriverVersion", ""),
                                    DriverDate = SafeGet(driver, "DriverDate", ""),
                                    Manufacturer = SafeGet(driver, "Manufacturer", ""),
                                    InfName = SafeGet(driver, "InfName", "")
                                });
                            }
                            catch { /* 개별 드라이버 실패 무시 */ }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("드라이버 목록 조회 실패: " + ex.Message);
                }
            }, token).ConfigureAwait(false);

            _log.Success("=== 드라이버 " + drivers.Count + "개 발견 ===");
            return drivers;
        }

        private string SafeGet(ManagementObject mo, string field, string fallback)
        {
            try
            {
                var v = mo[field];
                return v != null ? v.ToString() : fallback;
            }
            catch { return fallback; }
        }

        public async Task<bool> BackupDriversAsync(string backupFolder, CancellationToken token)
        {
            string err;
            if (!SecurityHelper.IsValidBackupFolder(backupFolder, out err))
            {
                _log.Error("백업 폴더 검증 실패: " + err);
                return false;
            }

            try { Directory.CreateDirectory(backupFolder); }
            catch (Exception ex)
            {
                _log.Error("폴더 생성 실패: " + ex.Message);
                return false;
            }

            _log.Header("=== 드라이버 백업 시작 ===");
            _log.Info("백업 폴더: " + backupFolder);

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "pnputil.exe",
                    "/export-driver * \"" + backupFolder + "\"",
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                if (code == 0)
                {
                    _log.Success("=== 드라이버 백업 완료 ===");
                    Settings.DriverBackupFolder = backupFolder;
                    return true;
                }
                if (code == -2)
                {
                    _log.Warning("=== 백업 취소됨 ===");
                    return false;
                }
                _log.Error("=== 백업 실패 (코드: " + code + ") ===");
                return false;
            }
            catch (Exception ex)
            {
                _log.Error("백업 예외: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RestoreDriversAsync(string backupFolder, CancellationToken token)
        {
            string err;
            if (!SecurityHelper.IsValidBackupFolder(backupFolder, out err))
            {
                _log.Error("복원 폴더 검증 실패: " + err);
                return false;
            }

            if (!Directory.Exists(backupFolder))
            {
                _log.Error("백업 폴더가 존재하지 않습니다: " + backupFolder);
                return false;
            }

            _log.Header("=== 드라이버 복원 시작 ===");
            _log.Info("백업 폴더: " + backupFolder);

            var infFiles = new List<string>();
            try
            {
                infFiles.AddRange(Directory.GetFiles(backupFolder, "*.inf", SearchOption.AllDirectories));
            }
            catch (Exception ex)
            {
                _log.Error("INF 파일 검색 실패: " + ex.Message);
                return false;
            }

            _log.Info("발견된 INF 파일: " + infFiles.Count + "개");
            if (infFiles.Count == 0)
            {
                _log.Error("복원할 INF 파일이 없습니다.");
                return false;
            }

            int success = 0;
            int idx = 0;
            foreach (string inf in infFiles)
            {
                idx++;
                if (token.IsCancellationRequested)
                {
                    _log.Warning("복원 취소됨 (" + idx + "/" + infFiles.Count + ")");
                    break;
                }

                _log.Info(string.Format("[{0}/{1}] {2}", idx, infFiles.Count, Path.GetFileName(inf)));
                try
                {
                    int code = await ProcessRunner.RunAsync(
                        "pnputil.exe",
                        "/add-driver \"" + inf + "\" /install",
                        line => _log.Debug("  " + line),
                        line => _log.Warning("  " + line),
                        token).ConfigureAwait(false);

                    // 0: 성공 / 259: 변경 없음 / 3010: 재부팅 필요 (정상)
                    if (code == 0 || code == 259 || code == 3010)
                    {
                        success++;
                    }
                }
                catch (Exception ex)
                {
                    _log.Error("  예외: " + ex.Message);
                }
            }

            _log.Header(string.Format("=== 복원 완료: {0}/{1} ===", success, infFiles.Count));
            return success > 0;
        }
    }
}
