using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class WindowsUpdateReset
    {
        private static readonly string[] _services =
        {
            "wuauserv",   // Windows Update
            "bits",       // Background Intelligent Transfer Service
            "cryptsvc",   // Cryptographic Services
            "msiserver",  // Windows Installer
            "appidsvc"    // Application Identity
        };

        private readonly Logger _log;

        public WindowsUpdateReset(Logger log)
        {
            _log = log;
        }

        public async Task<bool> RunAsync(CancellationToken token)
        {
            _log.Header("=== Windows Update 구성 요소 재설정 시작 ===");
            _log.Warning("이 작업은 Windows Update 캐시를 초기화합니다.");

            bool ok = true;

            // 1) 관련 서비스 중지
            _log.Info("[1/4] Windows Update 관련 서비스 중지");
            foreach (var svc in _services)
            {
                if (token.IsCancellationRequested) return false;
                ok &= await RunService("stop", svc, token);
            }

            if (token.IsCancellationRequested) return false;

            // 2) 캐시 폴더 이름 변경 (.old 백업)
            _log.Info("[2/4] 캐시 폴더 백업 (이름 변경)");
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string sdPath = Path.Combine(winDir, "SoftwareDistribution");
            string catrootPath = Path.Combine(winDir, "System32", "catroot2");

            ok &= RenameWithBackup(sdPath, "SoftwareDistribution");
            ok &= RenameWithBackup(catrootPath, "catroot2");

            if (token.IsCancellationRequested) return false;

            // 3) BITS 큐 정리 (qmgr.db 등)
            _log.Info("[3/4] BITS 큐 정리");
            string bitsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "Microsoft", "Network", "Downloader");
            TryDeleteBitsQueue(bitsPath);

            // 4) 서비스 다시 시작
            _log.Info("[4/4] 서비스 재시작");
            foreach (var svc in _services)
            {
                if (token.IsCancellationRequested) return false;
                ok &= await RunService("start", svc, token);
            }

            if (ok)
            {
                _log.Success("=== Windows Update 재설정 완료 ===");
                _log.Info("기존 캐시 폴더는 .old 접미사로 백업되어 있습니다.");
                _log.Info("문제가 해결되었다면 .old 폴더를 수동으로 제거해도 됩니다.");
            }
            else
            {
                _log.Warning("=== 일부 작업 실패 - 로그를 확인하세요 ===");
            }

            return ok;
        }

        private async Task<bool> RunService(string action, string serviceName, CancellationToken token)
        {
            string args = action + " " + serviceName;
            _log.Info("  net " + args);
            try
            {
                int code = await ProcessRunner.RunAsync(
                    "net.exe", args,
                    line => _log.Debug("    " + line),
                    line => _log.Warning("    " + line),
                    token).ConfigureAwait(false);

                if (code == 0)
                {
                    _log.Success("    → " + serviceName + " " + action + " 성공");
                    return true;
                }
                else
                {
                    // 서비스가 이미 중지/시작되어 있어도 코드가 0이 아닐 수 있음 — 경고로만 처리
                    _log.Warning("    → " + serviceName + " " + action + " 코드 " + code);
                    return true; // 치명적 오류 아님
                }
            }
            catch (Exception ex)
            {
                _log.Error("    → 예외: " + ex.Message);
                return false;
            }
        }

        private bool RenameWithBackup(string folder, string label)
        {
            try
            {
                if (!Directory.Exists(folder))
                {
                    _log.Warning("  " + label + ": 폴더가 없음 (" + folder + ")");
                    return true;
                }

                string backup = folder + ".old_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                Directory.Move(folder, backup);
                _log.Success("  " + label + " → " + Path.GetFileName(backup));
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("  " + label + " 이름 변경 실패: " + ex.Message);
                _log.Info("  (관련 서비스가 완전히 중지되지 않았을 수 있습니다)");
                return false;
            }
        }

        private void TryDeleteBitsQueue(string folder)
        {
            try
            {
                if (!Directory.Exists(folder)) return;

                foreach (var file in Directory.GetFiles(folder, "qmgr*.dat"))
                {
                    try
                    {
                        File.Delete(file);
                        _log.Success("  삭제: " + Path.GetFileName(file));
                    }
                    catch (Exception ex)
                    {
                        _log.Warning("  " + Path.GetFileName(file) + " 삭제 실패: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Warning("  BITS 큐 정리 실패: " + ex.Message);
            }
        }
    }
}
