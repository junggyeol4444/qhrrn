using System;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class SystemFileRepair
    {
        private readonly Action<string> _logCallback;

        public SystemFileRepair(Action<string> logCallback)
        {
            _logCallback = logCallback;
        }

        public async Task<bool> RunSfcAsync()
        {
            Log("=== SFC (시스템 파일 검사) 시작 ===");
            Log("명령: sfc /scannow");
            Log("이 작업은 몇 분에서 수십 분까지 걸릴 수 있습니다...");

            try
            {
                int exitCode = await ProcessRunner.RunAsync(
                    "sfc.exe",
                    "/scannow",
                    line => Log(line),
                    line => Log("[ERR] " + line));

                if (exitCode == 0)
                {
                    Log("=== SFC 검사 완료 (정상) ===");
                    return true;
                }
                else
                {
                    Log("=== SFC 검사 종료 (코드: " + exitCode + ") ===");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("[ERROR] SFC 실행 중 예외 발생: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RunDismAsync()
        {
            Log("=== DISM 이미지 복구 시작 ===");
            Log("명령: DISM /Online /Cleanup-Image /RestoreHealth");
            Log("Windows 업데이트를 통해 손상된 파일을 복구합니다...");

            try
            {
                int exitCode = await ProcessRunner.RunAsync(
                    "dism.exe",
                    "/Online /Cleanup-Image /RestoreHealth",
                    line => Log(line),
                    line => Log("[ERR] " + line));

                if (exitCode == 0)
                {
                    Log("=== DISM 복구 완료 (정상) ===");
                    return true;
                }
                else
                {
                    Log("=== DISM 종료 (코드: " + exitCode + ") ===");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("[ERROR] DISM 실행 중 예외 발생: " + ex.Message);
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
