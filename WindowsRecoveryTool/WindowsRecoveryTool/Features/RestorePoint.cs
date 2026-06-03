using System;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class RestorePoint
    {
        private readonly Logger _log;

        public RestorePoint(Logger log)
        {
            _log = log;
        }

        public async Task<bool> CreateRestorePointAsync(string description, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                description = "Manual Restore Point - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }

            string err;
            if (!SecurityHelper.IsValidRestorePointName(description, out err))
            {
                _log.Error("복원 지점 이름 검증 실패: " + err);
                return false;
            }

            _log.Header("=== 시스템 복원 지점 생성 시작 ===");
            _log.Info("설명: " + description);

            // PowerShell 인용 부호 이스케이프 (안전 처리)
            string escaped = SecurityHelper.EscapePowerShellLiteral(description);

            string script =
                "$ErrorActionPreference = 'Stop';\n" +
                "try {\n" +
                "  Enable-ComputerRestore -Drive 'C:\\' -ErrorAction SilentlyContinue;\n" +
                "  Checkpoint-Computer -Description '" + escaped + "' -RestorePointType 'MODIFY_SETTINGS';\n" +
                "  Write-Output 'RESTORE_POINT_CREATED';\n" +
                "} catch {\n" +
                "  Write-Error $_.Exception.Message;\n" +
                "  exit 1;\n" +
                "}";

            try
            {
                bool created = false;
                int code = await ProcessRunner.RunPowerShellAsync(
                    script,
                    line =>
                    {
                        _log.Info(line);
                        if (line != null && line.Contains("RESTORE_POINT_CREATED")) created = true;
                    },
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                if (code == 0 && created)
                {
                    _log.Success("=== 복원 지점 생성 완료 ===");
                    return true;
                }

                _log.Error("=== 복원 지점 생성 실패 (코드: " + code + ") ===");
                _log.Warning("원인 후보:");
                _log.Warning("  - 시스템 보호가 비활성화되어 있음");
                _log.Warning("  - 동일 시점에 여러 복원 지점 불가 (24시간 제한)");
                _log.Warning("  - 디스크 공간 부족");
                return false;
            }
            catch (Exception ex)
            {
                _log.Error("복원 지점 생성 예외: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> EnableSystemProtectionAsync(CancellationToken token)
        {
            _log.Header("=== 시스템 보호 활성화 ===");

            string script =
                "$ErrorActionPreference = 'Stop';\n" +
                "try {\n" +
                "  Enable-ComputerRestore -Drive 'C:\\';\n" +
                "  Write-Output 'PROTECTION_ENABLED';\n" +
                "} catch {\n" +
                "  Write-Error $_.Exception.Message;\n" +
                "  exit 1;\n" +
                "}";

            try
            {
                int code = await ProcessRunner.RunPowerShellAsync(
                    script,
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                if (code == 0)
                {
                    _log.Success("시스템 보호가 활성화되었습니다.");
                    return true;
                }
                _log.Error("활성화 실패 (코드: " + code + ")");
                return false;
            }
            catch (Exception ex)
            {
                _log.Error("예외: " + ex.Message);
                return false;
            }
        }
    }
}
