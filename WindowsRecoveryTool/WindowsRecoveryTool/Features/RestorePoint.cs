using System;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class RestorePoint
    {
        private readonly Action<string> _logCallback;

        public RestorePoint(Action<string> logCallback)
        {
            _logCallback = logCallback;
        }

        public async Task<bool> CreateRestorePointAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                description = "Manual Restore Point - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }

            Log("=== 시스템 복원 지점 생성 시작 ===");
            Log("설명: " + description);

            string script =
                "Try { " +
                "Enable-ComputerRestore -Drive 'C:\\' -ErrorAction SilentlyContinue; " +
                "Checkpoint-Computer -Description '" + description.Replace("'", "''") + "' -RestorePointType 'MODIFY_SETTINGS'; " +
                "Write-Output 'RESTORE_POINT_CREATED'; " +
                "} Catch { Write-Error $_.Exception.Message; Exit 1 }";

            try
            {
                bool created = false;
                int exitCode = await ProcessRunner.RunPowerShellAsync(
                    script,
                    line =>
                    {
                        Log(line);
                        if (line.Contains("RESTORE_POINT_CREATED"))
                        {
                            created = true;
                        }
                    },
                    line => Log("[ERR] " + line));

                if (exitCode == 0 && created)
                {
                    Log("=== 복원 지점 생성 완료 ===");
                    return true;
                }
                else
                {
                    Log("=== 복원 지점 생성 실패 (코드: " + exitCode + ") ===");
                    Log("[안내] 시스템 보호가 비활성화되어 있을 수 있습니다.");
                    Log("[안내] 또한 동일 시점에 여러 복원 지점을 만들 수 없습니다 (24시간 제한).");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("[ERROR] 복원 지점 생성 중 예외 발생: " + ex.Message);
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
