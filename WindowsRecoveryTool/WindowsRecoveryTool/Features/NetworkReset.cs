using System;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    [Flags]
    public enum NetworkResetOptions
    {
        None = 0,
        FlushDns = 1,
        WinsockReset = 2,
        TcpIpReset = 4,
        ReleaseRenew = 8,
        FirewallReset = 16,
        ProxyReset = 32,
        All = FlushDns | WinsockReset | TcpIpReset | ReleaseRenew | FirewallReset | ProxyReset
    }

    public class NetworkReset
    {
        private readonly Logger _log;

        public NetworkReset(Logger log)
        {
            _log = log;
        }

        public async Task<bool> RunAsync(NetworkResetOptions options, CancellationToken token)
        {
            _log.Header("=== 네트워크 초기화 시작 ===");

            bool anyFailed = false;

            if (options.HasFlag(NetworkResetOptions.FlushDns))
            {
                await Step("DNS 캐시 정리", "ipconfig", "/flushdns", token, ref anyFailed);
            }

            if (options.HasFlag(NetworkResetOptions.ReleaseRenew))
            {
                await Step("IP 주소 해제", "ipconfig", "/release", token, ref anyFailed);
                if (token.IsCancellationRequested) return !anyFailed;
                await Step("IP 주소 갱신", "ipconfig", "/renew", token, ref anyFailed);
            }

            if (options.HasFlag(NetworkResetOptions.WinsockReset))
            {
                await Step("Winsock 카탈로그 재설정", "netsh", "winsock reset", token, ref anyFailed);
            }

            if (options.HasFlag(NetworkResetOptions.TcpIpReset))
            {
                await Step("TCP/IP 스택 재설정", "netsh", "int ip reset", token, ref anyFailed);
            }

            if (options.HasFlag(NetworkResetOptions.FirewallReset))
            {
                await Step("Windows 방화벽 초기화", "netsh", "advfirewall reset", token, ref anyFailed);
            }

            if (options.HasFlag(NetworkResetOptions.ProxyReset))
            {
                await Step("프록시 설정 초기화", "netsh", "winhttp reset proxy", token, ref anyFailed);
            }

            if (anyFailed)
            {
                _log.Warning("일부 작업이 실패했습니다. 로그를 확인하세요.");
            }
            else
            {
                _log.Success("=== 네트워크 초기화 완료 ===");
                _log.Warning("적용을 완료하려면 시스템을 재부팅하세요.");
            }

            return !anyFailed;
        }

        private async Task Step(string name, string exe, string args,
            CancellationToken token, ref bool anyFailed)
        {
            if (token.IsCancellationRequested)
            {
                _log.Warning("[" + name + "] 사용자에 의해 취소됨");
                return;
            }

            _log.Info("[작업] " + name + ": " + exe + " " + args);
            try
            {
                int exitCode = await ProcessRunner.RunAsync(
                    exe, args,
                    line => _log.Info("  " + line),
                    line => _log.Error("  " + line),
                    token).ConfigureAwait(false);

                if (exitCode == 0)
                {
                    _log.Success("[" + name + "] 완료");
                }
                else if (exitCode == -2)
                {
                    _log.Warning("[" + name + "] 취소됨");
                }
                else
                {
                    _log.Error("[" + name + "] 실패 (코드 " + exitCode + ")");
                    anyFailed = true;
                }
            }
            catch (Exception ex)
            {
                _log.Error("[" + name + "] 예외: " + ex.Message);
                anyFailed = true;
            }
        }
    }
}
