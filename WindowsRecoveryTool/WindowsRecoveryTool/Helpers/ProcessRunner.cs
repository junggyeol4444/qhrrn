using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace WindowsRecoveryTool.Helpers
{
    public static class ProcessRunner
    {
        public static async Task<int> RunAsync(
            string fileName,
            string arguments,
            Action<string> onOutput,
            Action<string> onError,
            CancellationToken token = default(CancellationToken),
            string workingDirectory = null,
            int timeoutMs = 0)
        {
            var tcs = new TaskCompletionSource<int>();
            CancellationTokenRegistration ctr = default(CancellationTokenRegistration);

            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
                StandardErrorEncoding = System.Text.Encoding.UTF8
            };

            if (!string.IsNullOrEmpty(workingDirectory))
            {
                psi.WorkingDirectory = workingDirectory;
            }

            var process = new Process
            {
                StartInfo = psi,
                EnableRaisingEvents = true
            };

            process.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null && onOutput != null) onOutput(e.Data);
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null && onError != null) onError(e.Data);
            };

            process.Exited += (s, e) =>
            {
                try { tcs.TrySetResult(process.ExitCode); }
                catch (Exception ex) { tcs.TrySetException(ex); }
            };

            try
            {
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                process.Dispose();
                return -1;
            }

            ctr = token.Register(() =>
            {
                try
                {
                    if (!process.HasExited)
                    {
                        KillProcessTree(process.Id);
                        tcs.TrySetResult(-2);
                    }
                }
                catch { /* 무시 */ }
            });

            Task winnerTask;
            if (timeoutMs > 0)
            {
                var delay = Task.Delay(timeoutMs);
                winnerTask = await Task.WhenAny(tcs.Task, delay).ConfigureAwait(false);
                if (winnerTask == delay)
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            KillProcessTree(process.Id);
                            tcs.TrySetResult(-3);
                        }
                    }
                    catch { /* 무시 */ }
                }
            }

            int exitCode;
            try
            {
                exitCode = await tcs.Task.ConfigureAwait(false);
            }
            finally
            {
                ctr.Dispose();
                process.Dispose();
            }

            return exitCode;
        }

        public static async Task<int> RunCmdAsync(
            string commandLine,
            Action<string> onOutput,
            Action<string> onError,
            CancellationToken token = default(CancellationToken))
        {
            return await RunAsync("cmd.exe", "/c " + commandLine, onOutput, onError, token).ConfigureAwait(false);
        }

        public static async Task<int> RunPowerShellAsync(
            string script,
            Action<string> onOutput,
            Action<string> onError,
            CancellationToken token = default(CancellationToken))
        {
            // Base64로 인코딩하여 인용 이슈/인젝션 가능성 차단
            byte[] bytes = System.Text.Encoding.Unicode.GetBytes(script);
            string encoded = Convert.ToBase64String(bytes);

            return await RunAsync(
                "powershell.exe",
                "-NoProfile -ExecutionPolicy Bypass -NonInteractive -EncodedCommand " + encoded,
                onOutput, onError, token).ConfigureAwait(false);
        }

        private static void KillProcessTree(int pid)
        {
            try
            {
                using (var killer = new Process())
                {
                    killer.StartInfo.FileName = "taskkill.exe";
                    killer.StartInfo.Arguments = "/PID " + pid + " /T /F";
                    killer.StartInfo.UseShellExecute = false;
                    killer.StartInfo.CreateNoWindow = true;
                    killer.Start();
                    killer.WaitForExit(3000);
                }
            }
            catch { /* 무시 */ }
        }
    }
}
