using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class HostsManager
    {
        private const string DEFAULT_HOSTS_CONTENT =
            "# Copyright (c) 1993-2009 Microsoft Corp.\r\n" +
            "#\r\n" +
            "# This is a sample HOSTS file used by Microsoft TCP/IP for Windows.\r\n" +
            "#\r\n" +
            "# This file contains the mappings of IP addresses to host names.\r\n" +
            "# localhost name resolution is handled within DNS itself.\r\n" +
            "#\t127.0.0.1       localhost\r\n" +
            "#\t::1             localhost\r\n";

        private readonly Logger _log;

        public HostsManager(Logger log)
        {
            _log = log;
        }

        public string GetHostsPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.System),
                "drivers", "etc", "hosts");
        }

        public async Task<string> ReadAsync(CancellationToken token)
        {
            string path = GetHostsPath();
            _log.Info("[hosts] 읽기: " + path);

            try
            {
                using (var sr = new StreamReader(path, Encoding.UTF8))
                {
                    string content = await sr.ReadToEndAsync().ConfigureAwait(false);
                    _log.Success("[hosts] " + content.Length + "자 로드");
                    return content;
                }
            }
            catch (Exception ex)
            {
                _log.Error("[hosts] 읽기 실패: " + ex.Message);
                return null;
            }
        }

        public async Task<string> BackupAsync(CancellationToken token)
        {
            string path = GetHostsPath();
            if (!File.Exists(path))
            {
                _log.Error("[hosts] 원본 파일이 없습니다.");
                return null;
            }

            string backupDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "WindowsRecoveryTool", "HostsBackup");

            try
            {
                Directory.CreateDirectory(backupDir);
                string backupPath = Path.Combine(backupDir,
                    string.Format("hosts_{0:yyyyMMdd_HHmmss}.bak", DateTime.Now));

                using (var src = File.OpenRead(path))
                using (var dst = File.Create(backupPath))
                {
                    await src.CopyToAsync(dst, 81920, token).ConfigureAwait(false);
                }

                _log.Success("[hosts] 백업 완료: " + backupPath);
                return backupPath;
            }
            catch (Exception ex)
            {
                _log.Error("[hosts] 백업 실패: " + ex.Message);
                return null;
            }
        }

        public async Task<bool> WriteAsync(string content, CancellationToken token)
        {
            string path = GetHostsPath();

            // 쓰기 전 자동 백업
            await BackupAsync(token).ConfigureAwait(false);

            try
            {
                // hosts 파일은 시스템 파일 — 읽기 전용 속성이 있을 수 있음
                if (File.Exists(path))
                {
                    var attrs = File.GetAttributes(path);
                    if ((attrs & FileAttributes.ReadOnly) != 0)
                    {
                        File.SetAttributes(path, attrs & ~FileAttributes.ReadOnly);
                    }
                }

                // 원자적 쓰기: 임시 파일 → 교체
                string tempPath = path + ".new";
                using (var sw = new StreamWriter(tempPath, false, new UTF8Encoding(false)))
                {
                    await sw.WriteAsync(content).ConfigureAwait(false);
                }

                File.Copy(tempPath, path, true);
                File.Delete(tempPath);

                _log.Success("[hosts] 저장 완료");
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("[hosts] 저장 실패: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> ResetToDefaultAsync(CancellationToken token)
        {
            _log.Header("=== hosts 파일 기본값 복원 ===");
            return await WriteAsync(DEFAULT_HOSTS_CONTENT, token).ConfigureAwait(false);
        }

        public async Task<bool> RestoreFromFileAsync(string backupFile, CancellationToken token)
        {
            if (string.IsNullOrEmpty(backupFile) || !File.Exists(backupFile))
            {
                _log.Error("[hosts] 백업 파일이 존재하지 않습니다: " + backupFile);
                return false;
            }

            try
            {
                string content = await Task.Run(() => File.ReadAllText(backupFile, Encoding.UTF8), token)
                    .ConfigureAwait(false);
                return await WriteAsync(content, token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _log.Error("[hosts] 복원 실패: " + ex.Message);
                return false;
            }
        }
    }
}
