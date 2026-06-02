using System;
using System.Diagnostics;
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
            string workingDirectory = null)
        {
            var tcs = new TaskCompletionSource<int>();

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
                if (e.Data != null && onOutput != null)
                {
                    onOutput(e.Data);
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null && onError != null)
                {
                    onError(e.Data);
                }
            };

            process.Exited += (s, e) =>
            {
                try
                {
                    tcs.TrySetResult(process.ExitCode);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            };

            try
            {
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
                return -1;
            }

            int exitCode = await tcs.Task.ConfigureAwait(false);
            process.Dispose();
            return exitCode;
        }

        public static async Task<int> RunCmdAsync(
            string commandLine,
            Action<string> onOutput,
            Action<string> onError)
        {
            return await RunAsync(
                "cmd.exe",
                "/c " + commandLine,
                onOutput,
                onError).ConfigureAwait(false);
        }

        public static async Task<int> RunPowerShellAsync(
            string script,
            Action<string> onOutput,
            Action<string> onError)
        {
            string escapedScript = script.Replace("\"", "\\\"");
            return await RunAsync(
                "powershell.exe",
                "-NoProfile -ExecutionPolicy Bypass -Command \"" + escapedScript + "\"",
                onOutput,
                onError).ConfigureAwait(false);
        }
    }
}
