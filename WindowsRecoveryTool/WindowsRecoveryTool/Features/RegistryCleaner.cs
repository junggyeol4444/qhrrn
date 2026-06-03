using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class RegistryEntry
    {
        public string Hive { get; set; }
        public string Path { get; set; }
        public string ValueName { get; set; }
        public string ValueData { get; set; }
        public string Reason { get; set; }
        public bool DeleteWholeSubKey { get; set; }
    }

    public class RegistryCleaner
    {
        private readonly Logger _log;
        private List<RegistryEntry> _scannedEntries;

        public RegistryCleaner(Logger log)
        {
            _log = log;
            _scannedEntries = new List<RegistryEntry>();
        }

        public List<RegistryEntry> LastScanResults
        {
            get { return _scannedEntries; }
        }

        public async Task<List<RegistryEntry>> ScanAsync(CancellationToken token)
        {
            _log.Header("=== 레지스트리 스캔 시작 ===");
            _scannedEntries = new List<RegistryEntry>();

            await Task.Run(() =>
            {
                ScanAppPaths(token);
                if (token.IsCancellationRequested) return;
                ScanSharedDlls(token);
                if (token.IsCancellationRequested) return;
                ScanUninstall(token);
                if (token.IsCancellationRequested) return;
                ScanStartupEntries(token);
                if (token.IsCancellationRequested) return;
                ScanRecentDocs(token);
            }, token).ConfigureAwait(false);

            if (token.IsCancellationRequested)
            {
                _log.Warning("=== 스캔 취소됨 (부분 결과: " + _scannedEntries.Count + "건) ===");
            }
            else
            {
                _log.Header("=== 스캔 완료: 의심 항목 " + _scannedEntries.Count + "건 ===");
            }
            return _scannedEntries;
        }

        private void ScanAppPaths(CancellationToken token)
        {
            _log.Info("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths");
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths", false))
                {
                    if (key == null) return;

                    foreach (string subKeyName in key.GetSubKeyNames())
                    {
                        if (token.IsCancellationRequested) return;

                        using (var sub = key.OpenSubKey(subKeyName, false))
                        {
                            if (sub == null) continue;

                            object def = sub.GetValue("");
                            if (def == null) continue;

                            string path = def.ToString().Trim('"');
                            if (!string.IsNullOrEmpty(path) && !File.Exists(path))
                            {
                                _scannedEntries.Add(new RegistryEntry
                                {
                                    Hive = "HKLM",
                                    Path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + subKeyName,
                                    ValueName = "(기본값)",
                                    ValueData = path,
                                    Reason = "참조된 실행 파일이 존재하지 않음",
                                    DeleteWholeSubKey = true
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _log.Error("App Paths 스캔: " + ex.Message); }
        }

        private void ScanSharedDlls(CancellationToken token)
        {
            _log.Info("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\SharedDLLs");
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\SharedDLLs", false))
                {
                    if (key == null) return;

                    foreach (string valueName in key.GetValueNames())
                    {
                        if (token.IsCancellationRequested) return;

                        if (!string.IsNullOrEmpty(valueName) && !File.Exists(valueName))
                        {
                            object data = key.GetValue(valueName);
                            _scannedEntries.Add(new RegistryEntry
                            {
                                Hive = "HKLM",
                                Path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\SharedDLLs",
                                ValueName = valueName,
                                ValueData = data != null ? data.ToString() : "",
                                Reason = "공유 DLL 파일이 존재하지 않음",
                                DeleteWholeSubKey = false
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { _log.Error("SharedDLLs 스캔: " + ex.Message); }
        }

        private void ScanUninstall(CancellationToken token)
        {
            _log.Info("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
            ScanUninstallBase(token, Registry.LocalMachine,
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", "HKLM");
            if (Environment.Is64BitOperatingSystem)
            {
                _log.Info("[스캔] HKLM\\SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
                ScanUninstallBase(token, Registry.LocalMachine,
                    @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall", "HKLM");
            }
        }

        private void ScanUninstallBase(CancellationToken token, RegistryKey root, string basePath, string hive)
        {
            try
            {
                using (var key = root.OpenSubKey(basePath, false))
                {
                    if (key == null) return;

                    foreach (string subKeyName in key.GetSubKeyNames())
                    {
                        if (token.IsCancellationRequested) return;

                        using (var sub = key.OpenSubKey(subKeyName, false))
                        {
                            if (sub == null) continue;
                            object u = sub.GetValue("UninstallString");
                            if (u == null) continue;

                            string raw = u.ToString();
                            string exe = ExtractExecutablePath(raw);
                            if (string.IsNullOrEmpty(exe)) continue;

                            // 경로에 시스템 변수가 있으면 확장
                            string expanded = Environment.ExpandEnvironmentVariables(exe);
                            if (!File.Exists(expanded))
                            {
                                _scannedEntries.Add(new RegistryEntry
                                {
                                    Hive = hive,
                                    Path = basePath + "\\" + subKeyName,
                                    ValueName = "UninstallString",
                                    ValueData = raw,
                                    Reason = "제거 프로그램 실행 파일이 존재하지 않음",
                                    DeleteWholeSubKey = true
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _log.Error("Uninstall 스캔: " + ex.Message); }
        }

        private void ScanStartupEntries(CancellationToken token)
        {
            string[] runKeys = {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce"
            };

            foreach (var rk in runKeys)
            {
                if (token.IsCancellationRequested) return;
                _log.Info("[스캔] HKLM\\" + rk);
                ScanRunKey(token, Registry.LocalMachine, rk, "HKLM");
                _log.Info("[스캔] HKCU\\" + rk);
                ScanRunKey(token, Registry.CurrentUser, rk, "HKCU");
            }
        }

        private void ScanRunKey(CancellationToken token, RegistryKey root, string path, string hive)
        {
            try
            {
                using (var key = root.OpenSubKey(path, false))
                {
                    if (key == null) return;

                    foreach (string valueName in key.GetValueNames())
                    {
                        if (token.IsCancellationRequested) return;

                        object data = key.GetValue(valueName);
                        if (data == null) continue;
                        string raw = data.ToString();
                        string exe = ExtractExecutablePath(raw);
                        if (string.IsNullOrEmpty(exe)) continue;

                        string expanded = Environment.ExpandEnvironmentVariables(exe);
                        if (!File.Exists(expanded))
                        {
                            _scannedEntries.Add(new RegistryEntry
                            {
                                Hive = hive,
                                Path = path,
                                ValueName = valueName,
                                ValueData = raw,
                                Reason = "시작 프로그램 실행 파일이 존재하지 않음",
                                DeleteWholeSubKey = false
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { _log.Error("Run 스캔: " + ex.Message); }
        }

        private void ScanRecentDocs(CancellationToken token)
        {
            // HKCU MUICache 검사
            _log.Info("[스캔] HKCU\\SOFTWARE\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\Shell\\MuiCache");
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache", false))
                {
                    if (key == null) return;

                    foreach (string valueName in key.GetValueNames())
                    {
                        if (token.IsCancellationRequested) return;
                        if (string.IsNullOrEmpty(valueName) || !valueName.Contains("\\")) continue;

                        // valueName이 실제로 실행 파일 경로 형식인 경우만 검사
                        string exePath = valueName;
                        int dot = exePath.LastIndexOf('.');
                        if (dot < 0) continue;
                        // 끝에 .FriendlyAppName 등 메타 토큰이 붙어 있을 수 있음 → 제거
                        int sep = exePath.IndexOf(".", StringComparison.OrdinalIgnoreCase);
                        // 단순화: 첫 ".exe" 이후 잘라냄
                        int exeIdx = exePath.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
                        if (exeIdx > 0) exePath = exePath.Substring(0, exeIdx + 4);

                        try
                        {
                            string expanded = Environment.ExpandEnvironmentVariables(exePath);
                            if (!File.Exists(expanded))
                            {
                                object d = key.GetValue(valueName);
                                _scannedEntries.Add(new RegistryEntry
                                {
                                    Hive = "HKCU",
                                    Path = @"SOFTWARE\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache",
                                    ValueName = valueName,
                                    ValueData = d != null ? d.ToString() : "",
                                    Reason = "MUI 캐시 - 실행 파일 없음",
                                    DeleteWholeSubKey = false
                                });
                            }
                        }
                        catch { /* 무시 */ }
                    }
                }
            }
            catch (Exception ex) { _log.Error("MUI Cache 스캔: " + ex.Message); }
        }

        private string ExtractExecutablePath(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            raw = raw.Trim();

            if (raw.StartsWith("\""))
            {
                int endQuote = raw.IndexOf('"', 1);
                if (endQuote > 0) return raw.Substring(1, endQuote - 1);
                return raw.Trim('"');
            }

            int spaceIdx = raw.IndexOf(' ');
            if (spaceIdx > 0) return raw.Substring(0, spaceIdx);
            return raw;
        }

        public async Task<string> BackupAsync(string backupFolder, CancellationToken token)
        {
            string err;
            if (!SecurityHelper.IsValidBackupFolder(backupFolder, out err))
            {
                _log.Error("백업 폴더 검증 실패: " + err);
                return null;
            }

            Directory.CreateDirectory(backupFolder);
            string backupFile = Path.Combine(backupFolder,
                string.Format("RegistryBackup_{0:yyyyMMdd_HHmmss}.reg", DateTime.Now));

            _log.Header("=== 레지스트리 백업 시작 ===");
            _log.Info("백업 파일: " + backupFile);

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "reg.exe",
                    "export \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\" \"" + backupFile + "\" /y",
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                if (code == 0)
                {
                    _log.Success("=== 레지스트리 백업 완료 ===");
                    Settings.RegistryBackupFolder = backupFolder;
                    return backupFile;
                }
                _log.Error("=== 백업 실패 (코드: " + code + ") ===");
                return null;
            }
            catch (Exception ex)
            {
                _log.Error("백업 예외: " + ex.Message);
                return null;
            }
        }

        public async Task<int> DeleteEntriesAsync(List<RegistryEntry> entries, CancellationToken token)
        {
            _log.Header("=== 레지스트리 항목 삭제 시작: " + entries.Count + "건 ===");
            int deleted = 0;

            await Task.Run(() =>
            {
                foreach (var entry in entries)
                {
                    if (token.IsCancellationRequested) break;

                    try
                    {
                        var root = entry.Hive == "HKLM" ? Registry.LocalMachine : Registry.CurrentUser;

                        if (entry.DeleteWholeSubKey)
                        {
                            int sep = entry.Path.LastIndexOf('\\');
                            if (sep <= 0) continue;
                            string parentPath = entry.Path.Substring(0, sep);
                            string subName = entry.Path.Substring(sep + 1);

                            using (var parent = root.OpenSubKey(parentPath, true))
                            {
                                if (parent != null)
                                {
                                    parent.DeleteSubKeyTree(subName, false);
                                    _log.Success("[삭제] " + entry.Hive + "\\" + entry.Path);
                                    deleted++;
                                }
                            }
                        }
                        else
                        {
                            using (var k = root.OpenSubKey(entry.Path, true))
                            {
                                if (k != null)
                                {
                                    k.DeleteValue(entry.ValueName, false);
                                    _log.Success("[삭제] " + entry.Hive + "\\" + entry.Path + " :: " + entry.ValueName);
                                    deleted++;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _log.Error("[실패] " + entry.Path + ": " + ex.Message);
                    }
                }
            }, token).ConfigureAwait(false);

            _log.Header("=== 정리 완료: " + deleted + "건 삭제 ===");
            return deleted;
        }
    }
}
