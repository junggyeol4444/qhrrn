using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WindowsRecoveryTool.Helpers
{
    public static class Settings
    {
        private static readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static readonly object _lock = new object();
        private static bool _loaded;

        private const string KEY_DRIVER_BACKUP_FOLDER = "DriverBackupFolder";
        private const string KEY_REGISTRY_BACKUP_FOLDER = "RegistryBackupFolder";
        private const string KEY_AUTO_SAVE_LOG = "AutoSaveLog";
        private const string KEY_DARK_THEME = "DarkTheme";
        private const string KEY_LAST_FEATURE = "LastFeature";

        public static string DriverBackupFolder
        {
            get { return Get(KEY_DRIVER_BACKUP_FOLDER, ""); }
            set { Set(KEY_DRIVER_BACKUP_FOLDER, value); }
        }

        public static string RegistryBackupFolder
        {
            get { return Get(KEY_REGISTRY_BACKUP_FOLDER, ""); }
            set { Set(KEY_REGISTRY_BACKUP_FOLDER, value); }
        }

        public static bool AutoSaveLog
        {
            get { return Get(KEY_AUTO_SAVE_LOG, "false").Equals("true", StringComparison.OrdinalIgnoreCase); }
            set { Set(KEY_AUTO_SAVE_LOG, value ? "true" : "false"); }
        }

        public static bool DarkTheme
        {
            get { return Get(KEY_DARK_THEME, "true").Equals("true", StringComparison.OrdinalIgnoreCase); }
            set { Set(KEY_DARK_THEME, value ? "true" : "false"); }
        }

        public static string LastFeature
        {
            get { return Get(KEY_LAST_FEATURE, ""); }
            set { Set(KEY_LAST_FEATURE, value); }
        }

        public static string Get(string key, string defaultValue)
        {
            EnsureLoaded();
            lock (_lock)
            {
                string val;
                return _values.TryGetValue(key, out val) ? val : defaultValue;
            }
        }

        public static void Set(string key, string value)
        {
            EnsureLoaded();
            lock (_lock)
            {
                _values[key] = value ?? "";
            }
            Save();
        }

        public static void Save()
        {
            try
            {
                string path = GetSettingsPath();
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                lock (_lock)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("# Windows Recovery Tool Settings");
                    sb.AppendLine("# Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    foreach (var kvp in _values)
                    {
                        if (string.IsNullOrEmpty(kvp.Key)) continue;
                        sb.Append(kvp.Key);
                        sb.Append('=');
                        sb.AppendLine(EscapeValue(kvp.Value));
                    }
                    File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // 설정 저장 실패는 무시
            }
        }

        private static void EnsureLoaded()
        {
            if (_loaded) return;

            lock (_lock)
            {
                if (_loaded) return;
                _loaded = true;

                try
                {
                    string path = GetSettingsPath();
                    if (!File.Exists(path)) return;

                    foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                    {
                        string line = raw.Trim();
                        if (line.Length == 0 || line.StartsWith("#")) continue;

                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;

                        string k = line.Substring(0, eq).Trim();
                        string v = UnescapeValue(line.Substring(eq + 1).Trim());
                        if (k.Length > 0) _values[k] = v;
                    }
                }
                catch
                {
                    // 설정 로드 실패 시 빈 설정으로 시작
                }
            }
        }

        private static string GetSettingsPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WindowsRecoveryTool",
                "settings.ini");
        }

        private static string EscapeValue(string v)
        {
            if (v == null) return "";
            return v.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private static string UnescapeValue(string v)
        {
            if (v == null) return "";
            return v.Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\\\", "\\");
        }
    }
}
