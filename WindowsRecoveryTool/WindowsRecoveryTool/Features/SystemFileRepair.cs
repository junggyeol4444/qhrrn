using System;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class SystemFileRepair
    {
        private readonly Logger _log;

        public SystemFileRepair(Logger log)
        {
            _log = log;
        }

        public async Task<bool> RunSfcAsync(CancellationToken token)
        {
            _log.Header("=== SFC (시스템 파일 검사) 시작 ===");
            _log.Info("명령: sfc /scannow");
            _log.Info("이 작업은 몇 분에서 수십 분까지 걸릴 수 있습니다.");

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "sfc.exe", "/scannow",
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                return HandleExitCode("SFC", code);
            }
            catch (Exception ex)
            {
                _log.Error("SFC 실행 예외: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RunDismAsync(CancellationToken token)
        {
            _log.Header("=== DISM 이미지 복구 시작 ===");
            _log.Info("명령: DISM /Online /Cleanup-Image /RestoreHealth");
            _log.Info("Windows 업데이트를 통해 손상된 파일을 복구합니다 (네트워크 필요).");

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "dism.exe", "/Online /Cleanup-Image /RestoreHealth",
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                return HandleExitCode("DISM", code);
            }
            catch (Exception ex)
            {
                _log.Error("DISM 실행 예외: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> RunDismCheckHealthAsync(CancellationToken token)
        {
            _log.Header("=== DISM 무결성 확인 시작 ===");
            _log.Info("명령: DISM /Online /Cleanup-Image /ScanHealth");

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "dism.exe", "/Online /Cleanup-Image /ScanHealth",
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                return HandleExitCode("DISM ScanHealth", code);
            }
            catch (Exception ex)
            {
                _log.Error("DISM 실행 예외: " + ex.Message);
                return false;
            }
        }

        private bool HandleExitCode(string name, int code)
        {
            if (code == 0)
            {
                _log.Success("=== " + name + " 정상 완료 ===");
                return true;
            }
            if (code == -2)
            {
                _log.Warning("=== " + name + " 사용자 취소 ===");
                return false;
            }
            _log.Warning("=== " + name + " 종료 (코드: " + code + ") ===");
            return false;
        }
    }
}
