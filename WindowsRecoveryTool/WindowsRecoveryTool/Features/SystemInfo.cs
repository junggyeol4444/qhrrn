using System;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class SystemInfoReport
    {
        public string OsName { get; set; }
        public string OsVersion { get; set; }
        public string OsBuild { get; set; }
        public string Architecture { get; set; }
        public string ComputerName { get; set; }
        public string UserName { get; set; }
        public string CpuName { get; set; }
        public int CpuCores { get; set; }
        public long TotalMemoryBytes { get; set; }
        public long AvailableMemoryBytes { get; set; }
        public string BiosVersion { get; set; }
        public DateTime LastBootTime { get; set; }
        public string ActivationStatus { get; set; }
        public string ProductId { get; set; }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("════════════ 시스템 정보 ════════════");
            sb.AppendLine("OS:             " + OsName);
            sb.AppendLine("버전 / 빌드:    " + OsVersion + " / " + OsBuild);
            sb.AppendLine("아키텍처:       " + Architecture);
            sb.AppendLine("컴퓨터 이름:    " + ComputerName);
            sb.AppendLine("사용자:         " + UserName);
            sb.AppendLine();
            sb.AppendLine("CPU:            " + CpuName + " (" + CpuCores + " 코어)");
            sb.AppendLine("RAM:            " + TempCleaner.FormatSize(TotalMemoryBytes) +
                          " (사용 가능: " + TempCleaner.FormatSize(AvailableMemoryBytes) + ")");
            sb.AppendLine("BIOS:           " + BiosVersion);
            sb.AppendLine();
            sb.AppendLine("마지막 부팅:    " + LastBootTime.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("가동 시간:      " + (DateTime.Now - LastBootTime).ToString(@"d\일\ hh\:mm\:ss"));
            sb.AppendLine();
            sb.AppendLine("활성화 상태:    " + ActivationStatus);
            sb.AppendLine("제품 ID:        " + ProductId);
            return sb.ToString();
        }
    }

    public class SystemInfo
    {
        private readonly Logger _log;

        public SystemInfo(Logger log)
        {
            _log = log;
        }

        public async Task<SystemInfoReport> CollectAsync(CancellationToken token)
        {
            _log.Header("=== 시스템 정보 수집 시작 ===");
            var report = new SystemInfoReport();

            await Task.Run(() =>
            {
                CollectOsInfo(report);
                if (token.IsCancellationRequested) return;
                CollectComputerInfo(report);
                if (token.IsCancellationRequested) return;
                CollectCpuInfo(report);
                if (token.IsCancellationRequested) return;
                CollectMemoryInfo(report);
                if (token.IsCancellationRequested) return;
                CollectBiosInfo(report);
                if (token.IsCancellationRequested) return;
                CollectBootTime(report);
                if (token.IsCancellationRequested) return;
                CollectActivationStatus(report);
                if (token.IsCancellationRequested) return;
                CollectDiskInfo();
                CollectNetworkInfo();
            }, token).ConfigureAwait(false);

            _log.Header("=== 시스템 정보 수집 완료 ===");
            return report;
        }

        private void CollectOsInfo(SystemInfoReport r)
        {
            try
            {
                using (var key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        r.OsName = key.GetValue("ProductName", "Unknown").ToString();
                        r.OsBuild = key.GetValue("CurrentBuild", "?") + "." +
                                    key.GetValue("UBR", "0");
                        r.OsVersion = key.GetValue("DisplayVersion",
                            key.GetValue("ReleaseId", "?")).ToString();
                    }
                }
                r.Architecture = Environment.Is64BitOperatingSystem ? "64-bit" : "32-bit";
                _log.Success("[OS] " + r.OsName + " " + r.OsVersion + " (Build " + r.OsBuild + ")");
            }
            catch (Exception ex) { _log.Error("[OS] " + ex.Message); }
        }

        private void CollectComputerInfo(SystemInfoReport r)
        {
            try
            {
                r.ComputerName = Environment.MachineName;
                r.UserName = Environment.UserName;
                _log.Success("[기기] " + r.ComputerName + " / 사용자: " + r.UserName);
            }
            catch (Exception ex) { _log.Error("[기기] " + ex.Message); }
        }

        private void CollectCpuInfo(SystemInfoReport r)
        {
            try
            {
                using (var s = new ManagementObjectSearcher("SELECT Name, NumberOfCores FROM Win32_Processor"))
                {
                    foreach (ManagementObject mo in s.Get())
                    {
                        r.CpuName = mo["Name"] != null ? mo["Name"].ToString().Trim() : "Unknown";
                        r.CpuCores = mo["NumberOfCores"] != null ? Convert.ToInt32(mo["NumberOfCores"]) : 0;
                        break;
                    }
                }
                _log.Success("[CPU] " + r.CpuName + " (" + r.CpuCores + " 코어)");
            }
            catch (Exception ex) { _log.Error("[CPU] " + ex.Message); }
        }

        private void CollectMemoryInfo(SystemInfoReport r)
        {
            try
            {
                using (var s = new ManagementObjectSearcher(
                    "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject mo in s.Get())
                    {
                        r.TotalMemoryBytes = Convert.ToInt64(mo["TotalVisibleMemorySize"]) * 1024L;
                        r.AvailableMemoryBytes = Convert.ToInt64(mo["FreePhysicalMemory"]) * 1024L;
                        break;
                    }
                }
                _log.Success("[RAM] " + TempCleaner.FormatSize(r.TotalMemoryBytes) +
                             " (사용 가능: " + TempCleaner.FormatSize(r.AvailableMemoryBytes) + ")");
            }
            catch (Exception ex) { _log.Error("[RAM] " + ex.Message); }
        }

        private void CollectBiosInfo(SystemInfoReport r)
        {
            try
            {
                using (var s = new ManagementObjectSearcher("SELECT Manufacturer, SMBIOSBIOSVersion FROM Win32_BIOS"))
                {
                    foreach (ManagementObject mo in s.Get())
                    {
                        r.BiosVersion = (mo["Manufacturer"] != null ? mo["Manufacturer"].ToString() : "") +
                                        " " + (mo["SMBIOSBIOSVersion"] != null ? mo["SMBIOSBIOSVersion"].ToString() : "");
                        break;
                    }
                }
                _log.Success("[BIOS] " + r.BiosVersion);
            }
            catch (Exception ex) { _log.Error("[BIOS] " + ex.Message); }
        }

        private void CollectBootTime(SystemInfoReport r)
        {
            try
            {
                using (var s = new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject mo in s.Get())
                    {
                        string raw = mo["LastBootUpTime"].ToString();
                        r.LastBootTime = ManagementDateTimeConverter.ToDateTime(raw);
                        break;
                    }
                }
                _log.Success("[부팅] " + r.LastBootTime.ToString("yyyy-MM-dd HH:mm:ss") +
                             " (가동: " + (DateTime.Now - r.LastBootTime).ToString(@"d\일\ hh\:mm\:ss") + ")");
            }
            catch (Exception ex) { _log.Error("[부팅] " + ex.Message); }
        }

        private void CollectActivationStatus(SystemInfoReport r)
        {
            try
            {
                using (var s = new ManagementObjectSearcher(
                    "SELECT LicenseStatus FROM SoftwareLicensingProduct " +
                    "WHERE PartialProductKey IS NOT NULL AND ApplicationID = '55c92734-d682-4d71-983e-d6ec3f16059f'"))
                {
                    foreach (ManagementObject mo in s.Get())
                    {
                        uint status = Convert.ToUInt32(mo["LicenseStatus"]);
                        r.ActivationStatus = LicenseStatusText(status);
                        break;
                    }
                }
                if (string.IsNullOrEmpty(r.ActivationStatus)) r.ActivationStatus = "확인 불가";

                using (var key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        var pid = key.GetValue("ProductId");
                        r.ProductId = pid != null ? pid.ToString() : "Unknown";
                    }
                }
                _log.Success("[활성화] " + r.ActivationStatus);
            }
            catch (Exception ex)
            {
                _log.Warning("[활성화] " + ex.Message);
                r.ActivationStatus = "확인 불가";
            }
        }

        private string LicenseStatusText(uint status)
        {
            switch (status)
            {
                case 0: return "Unlicensed (라이선스 없음)";
                case 1: return "Licensed (정품 인증됨)";
                case 2: return "OOBGrace (초기 유예 기간)";
                case 3: return "OOTGrace (추가 유예 기간)";
                case 4: return "Non-Genuine Grace";
                case 5: return "Notification (알림 모드)";
                case 6: return "ExtendedGrace";
                default: return "Unknown (" + status + ")";
            }
        }

        private void CollectDiskInfo()
        {
            try
            {
                foreach (var d in DriveInfo.GetDrives())
                {
                    if (!d.IsReady) continue;
                    if (d.DriveType != DriveType.Fixed) continue;

                    double pctUsed = d.TotalSize > 0
                        ? 100.0 * (d.TotalSize - d.AvailableFreeSpace) / d.TotalSize
                        : 0;

                    _log.Info(string.Format("[디스크] {0} {1} {2}/{3} ({4:0.0}% 사용)",
                        d.Name, d.DriveFormat,
                        TempCleaner.FormatSize(d.TotalSize - d.AvailableFreeSpace),
                        TempCleaner.FormatSize(d.TotalSize),
                        pctUsed));
                }
            }
            catch (Exception ex) { _log.Error("[디스크] " + ex.Message); }
        }

        private void CollectNetworkInfo()
        {
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                    var props = ni.GetIPProperties();
                    foreach (var addr in props.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            _log.Info("[네트워크] " + ni.Name + " : " + addr.Address);
                        }
                    }
                }
            }
            catch (Exception ex) { _log.Error("[네트워크] " + ex.Message); }
        }
    }
}
