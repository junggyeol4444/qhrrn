using System;
using System.IO;
using System.Text;

namespace WindowsRecoveryTool.Helpers
{
    public static class LogWriter
    {
        public static string SaveLog(string logContent, string suggestedPrefix = "RecoveryLog")
        {
            string fileName = string.Format("{0}_{1:yyyyMMdd_HHmmss}.txt", suggestedPrefix, DateTime.Now);
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "WindowsRecoveryTool",
                "Logs");

            Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, fileName);
            File.WriteAllText(fullPath, logContent, Encoding.UTF8);
            return fullPath;
        }

        public static string FormatTimestamp(string message)
        {
            return string.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, message);
        }
    }
}
