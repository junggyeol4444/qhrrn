using System;
using System.Collections.Generic;
using System.IO;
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
    }

    public class RegistryCleaner
    {
        private readonly Action<string> _logCallback;
        private List<RegistryEntry> _scannedEntries;

        public RegistryCleaner(Action<string> logCallback)
        {
            _logCallback = logCallback;
            _scannedEntries = new List<RegistryEntry>();
        }

        public List<RegistryEntry> LastScanResults
        {
            get { return _scannedEntries; }
        }

        public async Task<List<RegistryEntry>> ScanAsync()
        {
            Log("=== 레지스트리 스캔 시작 ===");
            _scannedEntries = new List<RegistryEntry>();

            await Task.Run(() =>
            {
                ScanAppPaths();
                ScanSharedDlls();
                ScanUninstall();
            }).ConfigureAwait(false);

            Log("=== 레지스트리 스캔 완료: 의심 항목 " + _scannedEntries.Count + "건 발견 ===");
            return _scannedEntries;
        }

        private void ScanAppPaths()
        {
            try
            {
                Log("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths");
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths", false))
                {
                    if (key == null) return;

                    foreach (string subKeyName in key.GetSubKeyNames())
                    {
                        using (RegistryKey sub = key.OpenSubKey(subKeyName, false))
                        {
                            if (sub == null) continue;

                            object defaultVal = sub.GetValue("");
                            if (defaultVal != null)
                            {
                                string path = defaultVal.ToString().Trim('"');
                                if (!string.IsNullOrEmpty(path) && !File.Exists(path))
                                {
                                    _scannedEntries.Add(new RegistryEntry
                                    {
                                        Hive = "HKLM",
                                        Path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + subKeyName,
                                        ValueName = "(기본값)",
                                        ValueData = path,
                                        Reason = "참조된 실행 파일이 존재하지 않음"
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[ERR] App Paths 스캔 중 오류: " + ex.Message);
            }
        }

        private void ScanSharedDlls()
        {
            try
            {
                Log("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\SharedDLLs");
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\SharedDLLs", false))
                {
                    if (key == null) return;

                    foreach (string valueName in key.GetValueNames())
                    {
                        if (!string.IsNullOrEmpty(valueName) && !File.Exists(valueName))
                        {
                            _scannedEntries.Add(new RegistryEntry
                            {
                                Hive = "HKLM",
                                Path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\SharedDLLs",
                                ValueName = valueName,
                                ValueData = key.GetValue(valueName) != null ? key.GetValue(valueName).ToString() : "",
                                Reason = "공유 DLL 파일이 존재하지 않음"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[ERR] SharedDLLs 스캔 중 오류: " + ex.Message);
            }
        }

        private void ScanUninstall()
        {
            try
            {
                Log("[스캔] HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall");
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", false))
                {
                    if (key == null) return;

                    foreach (string subKeyName in key.GetSubKeyNames())
                    {
                        using (RegistryKey sub = key.OpenSubKey(subKeyName, false))
                        {
                            if (sub == null) continue;

                            object uninstallString = sub.GetValue("UninstallString");
                            if (uninstallString != null)
                            {
                                string raw = uninstallString.ToString();
                                string exePath = ExtractExecutablePath(raw);
                                if (!string.IsNullOrEmpty(exePath) && !File.Exists(exePath))
                                {
                                    _scannedEntries.Add(new RegistryEntry
                                    {
                                        Hive = "HKLM",
                                        Path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + subKeyName,
                                        ValueName = "UninstallString",
                                        ValueData = raw,
                                        Reason = "제거 프로그램 실행 파일이 존재하지 않음"
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("[ERR] Uninstall 스캔 중 오류: " + ex.Message);
            }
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

        public async Task<string> BackupAsync(string backupFolder)
        {
            if (string.IsNullOrEmpty(backupFolder))
            {
                backupFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "WindowsRecoveryTool",
                    "RegistryBackup");
            }

            Directory.CreateDirectory(backupFolder);
            string backupFile = Path.Combine(
                backupFolder,
                string.Format("RegistryBackup_{0:yyyyMMdd_HHmmss}.reg", DateTime.Now));

            Log("=== 레지스트리 백업 시작 ===");
            Log("백업 파일: " + backupFile);

            try
            {
                int exitCode = await ProcessRunner.RunAsync(
                    "reg.exe",
                    "export HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion \"" + backupFile + "\" /y",
                    line => Log(line),
                    line => Log("[ERR] " + line));

                if (exitCode == 0)
                {
                    Log("=== 레지스트리 백업 완료 ===");
                    return backupFile;
                }
                else
                {
                    Log("=== 레지스트리 백업 실패 (코드: " + exitCode + ") ===");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Log("[ERROR] 레지스트리 백업 중 예외 발생: " + ex.Message);
                return null;
            }
        }

        public async Task<int> DeleteEntriesAsync(List<RegistryEntry> entries)
        {
            Log("=== 레지스트리 항목 삭제 시작: " + entries.Count + "건 ===");
            int deletedCount = 0;

            await Task.Run(() =>
            {
                foreach (var entry in entries)
                {
                    try
                    {
                        RegistryKey root = entry.Hive == "HKLM" ? Registry.LocalMachine : Registry.CurrentUser;
                        if (entry.ValueName == "(기본값)" || entry.ValueName == "UninstallString")
                        {
                            string parentPath = entry.Path.Substring(0, entry.Path.LastIndexOf('\\'));
                            string subKeyName = entry.Path.Substring(entry.Path.LastIndexOf('\\') + 1);

                            using (RegistryKey parent = root.OpenSubKey(parentPath, true))
                            {
                                if (parent != null)
                                {
                                    parent.DeleteSubKeyTree(subKeyName, false);
                                    Log("[삭제] " + entry.Hive + "\\" + entry.Path);
                                    deletedCount++;
                                }
                            }
                        }
                        else
                        {
                            using (RegistryKey key = root.OpenSubKey(entry.Path, true))
                            {
                                if (key != null)
                                {
                                    key.DeleteValue(entry.ValueName, false);
                                    Log("[삭제] " + entry.Hive + "\\" + entry.Path + " :: " + entry.ValueName);
                                    deletedCount++;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log("[ERR] 항목 삭제 실패 (" + entry.Path + "): " + ex.Message);
                    }
                }
            }).ConfigureAwait(false);

            Log("=== 레지스트리 정리 완료: " + deletedCount + "건 삭제 ===");
            return deletedCount;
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
