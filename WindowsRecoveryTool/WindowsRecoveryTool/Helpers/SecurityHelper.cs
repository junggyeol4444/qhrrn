using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace WindowsRecoveryTool.Helpers
{
    public static class SecurityHelper
    {
        private static readonly HashSet<string> _criticalFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            @"C:\",
            @"C:\Windows",
            @"C:\Windows\System32",
            @"C:\Windows\SysWOW64",
            @"C:\Windows\Boot",
            @"C:\Windows\WinSxS",
            @"C:\Program Files",
            @"C:\Program Files (x86)",
            @"C:\ProgramData",
            @"C:\Users",
            @"C:\$Recycle.Bin",
            @"C:\System Volume Information"
        };

        private static readonly Regex _restorePointNameRegex = new Regex(
            @"^[\w\s\-_.가-힣()\[\]]{1,64}$", RegexOptions.Compiled);

        public static bool IsValidBackupFolder(string path, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(path))
            {
                errorMessage = "폴더 경로가 비어 있습니다.";
                return false;
            }

            string normalized;
            try
            {
                normalized = Path.GetFullPath(path).TrimEnd('\\');
            }
            catch (Exception ex)
            {
                errorMessage = "잘못된 경로 형식입니다: " + ex.Message;
                return false;
            }

            if (normalized.Length > 240)
            {
                errorMessage = "경로가 너무 깁니다 (최대 240자).";
                return false;
            }

            foreach (string critical in _criticalFolders)
            {
                string c = critical.TrimEnd('\\');
                if (normalized.Equals(c, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "시스템 폴더는 백업/복원 경로로 사용할 수 없습니다: " + critical;
                    return false;
                }
            }

            // C:\Windows 하위 경로 차단 (예: C:\Windows\Logs 등)
            string winRoot = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\');
            if (normalized.StartsWith(winRoot + "\\", StringComparison.OrdinalIgnoreCase) ||
                normalized.Equals(winRoot, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Windows 폴더 내부는 사용할 수 없습니다.";
                return false;
            }

            // System32 류 차단
            if (normalized.IndexOf("\\System32\\", StringComparison.OrdinalIgnoreCase) >= 0 ||
                normalized.IndexOf("\\SysWOW64\\", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                errorMessage = "시스템 디렉터리는 사용할 수 없습니다.";
                return false;
            }

            return true;
        }

        public static bool IsValidRestorePointName(string name, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(name))
            {
                errorMessage = "복원 지점 이름이 비어 있습니다.";
                return false;
            }

            if (name.Length > 64)
            {
                errorMessage = "복원 지점 이름은 64자를 초과할 수 없습니다.";
                return false;
            }

            if (!_restorePointNameRegex.IsMatch(name))
            {
                errorMessage = "복원 지점 이름에 사용할 수 없는 문자가 포함되어 있습니다.";
                return false;
            }

            // PowerShell 인젝션 방어용 추가 차단 문자
            char[] forbidden = { '\'', '"', '`', '$', ';', '|', '&', '<', '>', '\r', '\n' };
            if (name.IndexOfAny(forbidden) >= 0)
            {
                errorMessage = "복원 지점 이름에 따옴표/특수문자는 사용할 수 없습니다.";
                return false;
            }

            return true;
        }

        public static bool IsValidDriveLetter(string drive)
        {
            if (string.IsNullOrWhiteSpace(drive)) return false;
            drive = drive.TrimEnd('\\', '/');
            if (drive.Length != 2) return false;
            if (!char.IsLetter(drive[0])) return false;
            if (drive[1] != ':') return false;
            return true;
        }

        public static string EscapePowerShellLiteral(string input)
        {
            if (input == null) return "";
            // PowerShell 단일 따옴표 리터럴 내부의 따옴표는 두 번 사용해 이스케이프
            return input.Replace("'", "''");
        }

        public static IEnumerable<string> EnumerateFilesSafe(string folder, string pattern, SearchOption option)
        {
            DirectoryInfo di;
            try { di = new DirectoryInfo(folder); }
            catch { yield break; }

            if (!di.Exists) yield break;

            Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
            stack.Push(di);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                FileInfo[] files = null;
                DirectoryInfo[] subs = null;

                try { files = current.GetFiles(pattern); }
                catch { /* 접근 불가 폴더는 건너뜀 */ }

                if (files != null)
                {
                    foreach (var f in files) yield return f.FullName;
                }

                if (option == SearchOption.AllDirectories)
                {
                    try { subs = current.GetDirectories(); }
                    catch { /* 접근 불가 폴더는 건너뜀 */ }

                    if (subs != null)
                    {
                        foreach (var s in subs) stack.Push(s);
                    }
                }
            }
        }
    }
}
