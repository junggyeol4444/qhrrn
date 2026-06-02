using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class DiskCheck
    {
        private readonly Action<string> _logCallback;

        public DiskCheck(Action<string> logCallback)
        {
            _logCallback = logCallback;
        }

        public static List<string> GetAvailableDrives()
        {
            var drives = new List<string>();
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable)
                {
                    drives.Add(d.Name.TrimEnd('\\'));
                }
            }
            return drives;
        }

        public async Task<bool> RunChkdskAsync(string driveLetter, bool fixErrors, bool recoverSectors)
        {
            if (string.IsNullOrEmpty(driveLetter))
            {
                Log("[ERROR] 드라이브가 선택되지 않았습니다.");
                return false;
            }

            string options = "";
            if (fixErrors) options += " /f";
            if (recoverSectors) options += " /r";

            string command = "chkdsk " + driveLetter + options;
            Log("=== 디스크 오류 검사 시작 ===");
            Log("명령: " + command);

            if (driveLetter.StartsWith("C", StringComparison.OrdinalIgnoreCase) && (fixErrors || recoverSectors))
            {
                Log("[안내] 시스템 드라이브(C:)에 대한 /f 또는 /r 옵션은 즉시 실행되지 않습니다.");
                Log("[안내] Windows가 다음 부팅 시 검사를 예약할 수 있습니다.");
            }

            try
            {
                int exitCode = await ProcessRunner.RunCmdAsync(
                    "echo n | " + command,
                    line => Log(line),
                    line => Log("[ERR] " + line));

                Log("=== 디스크 검사 종료 (코드: " + exitCode + ") ===");

                if (exitCode == 0)
                {
                    Log("디스크에 문제가 없거나 검사가 정상 완료되었습니다.");
                }
                else if (exitCode == 1)
                {
                    Log("일부 오류가 발견되어 수정되었습니다.");
                }
                else if (exitCode == 2)
                {
                    Log("디스크 정리가 수행되었거나 정리 옵션이 필요한 상태입니다.");
                }
                else if (exitCode == 3)
                {
                    Log("재부팅 후 검사가 예약되었거나, 디스크에 접근할 수 없습니다.");
                }

                return exitCode == 0 || exitCode == 1;
            }
            catch (Exception ex)
            {
                Log("[ERROR] chkdsk 실행 중 예외 발생: " + ex.Message);
                return false;
            }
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
