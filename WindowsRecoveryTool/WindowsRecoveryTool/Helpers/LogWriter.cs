using System;
using System.Drawing;
using System.IO;
using System.Text;

namespace WindowsRecoveryTool.Helpers
{
    public enum LogLevel
    {
        Info,
        Success,
        Warning,
        Error,
        Header,
        Debug
    }

    public class Logger
    {
        private readonly Action<string, LogLevel> _logAction;

        public Logger(Action<string, LogLevel> logAction)
        {
            _logAction = logAction;
        }

        public void Info(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Info); }
        public void Success(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Success); }
        public void Warning(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Warning); }
        public void Error(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Error); }
        public void Header(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Header); }
        public void Debug(string msg) { if (_logAction != null) _logAction(msg, LogLevel.Debug); }
    }

    public static class LogWriter
    {
        private static readonly object _fileLock = new object();
        private static string _autoSavePath;
        private static bool _autoSaveEnabled;

        public static bool AutoSaveEnabled
        {
            get { return _autoSaveEnabled; }
            set
            {
                _autoSaveEnabled = value;
                if (value && string.IsNullOrEmpty(_autoSavePath))
                {
                    _autoSavePath = GetDefaultLogPath();
                }
            }
        }

        public static string AutoSavePath
        {
            get { return _autoSavePath; }
        }

        public static Color GetColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Success: return Color.FromArgb(80, 220, 100);
                case LogLevel.Warning: return Color.FromArgb(255, 200, 60);
                case LogLevel.Error:   return Color.FromArgb(240, 100, 100);
                case LogLevel.Header:  return Color.FromArgb(100, 180, 255);
                case LogLevel.Debug:   return Color.FromArgb(150, 150, 150);
                default:               return Color.FromArgb(220, 220, 220);
            }
        }

        public static string GetPrefix(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Success: return "[OK]   ";
                case LogLevel.Warning: return "[WARN] ";
                case LogLevel.Error:   return "[ERR]  ";
                case LogLevel.Header:  return "[===]  ";
                case LogLevel.Debug:   return "[DBG]  ";
                default:               return "[INFO] ";
            }
        }

        public static string FormatLine(string message, LogLevel level)
        {
            return string.Format("[{0:HH:mm:ss}] {1}{2}",
                DateTime.Now, GetPrefix(level), message);
        }

        public static string SaveLog(string logContent, string suggestedPrefix = "RecoveryLog")
        {
            string fileName = string.Format("{0}_{1:yyyyMMdd_HHmmss}.txt", suggestedPrefix, DateTime.Now);
            string folder = GetLogFolder();
            Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, fileName);
            File.WriteAllText(fullPath, logContent, Encoding.UTF8);
            return fullPath;
        }

        public static void AutoAppend(string line)
        {
            if (!_autoSaveEnabled || string.IsNullOrEmpty(_autoSavePath)) return;

            try
            {
                lock (_fileLock)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_autoSavePath));
                    File.AppendAllText(_autoSavePath, line + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch
            {
                // 로그 자동 저장 실패는 무시 (UI 로그는 정상 동작)
            }
        }

        public static string GetLogFolder()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "WindowsRecoveryTool",
                "Logs");
        }

        private static string GetDefaultLogPath()
        {
            string folder = GetLogFolder();
            return Path.Combine(folder,
                string.Format("AutoLog_{0:yyyyMMdd}.txt", DateTime.Now));
        }
    }
}
