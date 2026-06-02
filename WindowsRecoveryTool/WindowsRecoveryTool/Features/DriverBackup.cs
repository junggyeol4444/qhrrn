using System;
using System.Collections.Generic;
using System.IO;
using System.Management;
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
        private readonly Action<string> _logCallback;

        public DriverBackup(Action<string> logCallback)
        {
            _logCallback = logCallback;
        }

        public async Task<List<DriverInfo>> GetInstalledDriversAsync()
        {
            Log("=== 설치된 드라이버 목록 조회 시작 ===");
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
                            try
                            {
                                drivers.Add(new DriverInfo
                                {
                                    DeviceName = driver["DeviceName"] != null ? driver["DeviceName"].ToString() : "(알 수 없음)",
                                    DriverVersion = driver["DriverVersion"] != null ? driver["DriverVersion"].ToString() : "",
                                    DriverDate = driver["DriverDate"] != null ? driver["DriverDate"].ToString() : "",
                                    Manufacturer = driver["Manufacturer"] != null ? driver["Manufacturer"].ToString() : "",
                                    InfName = driver["InfName"] != null ? driver["InfName"].ToString() : ""
                                });
                            }
                            catch
                            {
                                // 개별 드라이버 정보 읽기 실패는 무시
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log("[ERR] 드라이버 목록 조회 실패: " + ex.Message);
                }
            }).ConfigureAwait(false);

            Log("=== 드라이버 " + drivers.Count + "개 발견 ===");
            return drivers;
        }

        public async Task<bool> BackupDriversAsync(string backupFolder)
        {
            if (string.IsNullOrEmpty(backupFolder))
            {
                Log("[ERROR] 백업 폴더가 지정되지 않았습니다.");
                return false;
            }

            try
            {
                Directory.CreateDirectory(backupFolder);
            }
            catch (Exception ex)
            {
                Log("[ERROR] 폴더 생성 실패: " + ex.Message);
                return false;
            }

            Log("=== 드라이버 백업 시작 ===");
            Log("백업 폴더: " + backupFolder);
            Log("명령: pnputil /export-driver * \"" + backupFolder + "\"");

            try
            {
                int exitCode = await ProcessRunner.RunAsync(
                    "pnputil.exe",
                    "/export-driver * \"" + backupFolder + "\"",
                    line => Log(line),
                    line => Log("[ERR] " + line));

                if (exitCode == 0)
                {
                    Log("=== 드라이버 백업 완료 ===");
                    return true;
                }
                else
                {
                    Log("=== 드라이버 백업 종료 (코드: " + exitCode + ") ===");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("[ERROR] 드라이버 백업 중 예외 발생: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RestoreDriversAsync(string backupFolder)
        {
            if (string.IsNullOrEmpty(backupFolder) || !Directory.Exists(backupFolder))
            {
                Log("[ERROR] 백업 폴더가 존재하지 않습니다: " + backupFolder);
                return false;
            }

            Log("=== 드라이버 복원 시작 ===");
            Log("백업 폴더: " + backupFolder);

            string[] infFiles = Directory.GetFiles(backupFolder, "*.inf", SearchOption.AllDirectories);
            Log("발견된 INF 파일: " + infFiles.Length + "개");

            if (infFiles.Length == 0)
            {
                Log("[ERROR] 복원할 INF 파일이 없습니다.");
                return false;
            }

            int successCount = 0;
            foreach (string infFile in infFiles)
            {
                Log("[복원] " + Path.GetFileName(infFile));
                try
                {
                    int exitCode = await ProcessRunner.RunAsync(
                        "pnputil.exe",
                        "/add-driver \"" + infFile + "\" /install",
                        line => Log("  " + line),
                        line => Log("  [ERR] " + line));

                    if (exitCode == 0 || exitCode == 259 || exitCode == 3010)
                    {
                        successCount++;
                    }
                }
                catch (Exception ex)
                {
                    Log("  [ERR] 예외 발생: " + ex.Message);
                }
            }

            Log("=== 드라이버 복원 완료: " + successCount + "/" + infFiles.Length + " ===");
            return successCount > 0;
        }

        private void Log(string message)
        {
            if (_logCallback != null)
            {
                _logCallback(message);
            }
        }
    }
}
