using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class CleanTarget
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public bool Recursive { get; set; }
        public bool Enabled { get; set; }

        public CleanTarget(string name, string path, bool recursive, bool enabled)
        {
            Name = name;
            Path = path;
            Recursive = recursive;
            Enabled = enabled;
        }
    }

    public class CleanResult
    {
        public long BytesFreed { get; set; }
        public int FilesDeleted { get; set; }
        public int FilesFailed { get; set; }
    }

    public class TempCleaner
    {
        private readonly Logger _log;

        public TempCleaner(Logger log)
        {
            _log = log;
        }

        public List<CleanTarget> GetDefaultTargets()
        {
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string userTemp = Path.GetTempPath();

            return new List<CleanTarget>
            {
                new CleanTarget("사용자 임시 폴더 (%TEMP%)", userTemp, true, true),
                new CleanTarget("Windows 임시 폴더", Path.Combine(winDir, "Temp"), true, true),
                new CleanTarget("Windows Prefetch", Path.Combine(winDir, "Prefetch"), false, false),
                new CleanTarget("Windows Update 다운로드", Path.Combine(winDir, "SoftwareDistribution", "Download"), true, false),
                new CleanTarget("썸네일 캐시", Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Microsoft", "Windows", "Explorer"), false, false),
                new CleanTarget("최근 사용 항목", Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Microsoft", "Windows", "Recent"), false, false)
            };
        }

        public async Task<CleanResult> ScanSizeAsync(CleanTarget target, CancellationToken token)
        {
            var result = new CleanResult();
            await Task.Run(() =>
            {
                if (!Directory.Exists(target.Path)) return;

                SearchOption opt = target.Recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                foreach (string file in SecurityHelper.EnumerateFilesSafe(target.Path, "*", opt))
                {
                    if (token.IsCancellationRequested) return;
                    try
                    {
                        var fi = new FileInfo(file);
                        result.BytesFreed += fi.Length;
                    }
                    catch { /* 무시 */ }
                }
            }, token).ConfigureAwait(false);
            return result;
        }

        public async Task<CleanResult> CleanAsync(IEnumerable<CleanTarget> targets, CancellationToken token)
        {
            _log.Header("=== 임시 파일 정리 시작 ===");
            var total = new CleanResult();

            foreach (var target in targets)
            {
                if (token.IsCancellationRequested)
                {
                    _log.Warning("취소됨");
                    break;
                }

                if (!target.Enabled) continue;

                _log.Info("[정리] " + target.Name);
                _log.Info("  경로: " + target.Path);

                if (!Directory.Exists(target.Path))
                {
                    _log.Warning("  폴더가 존재하지 않습니다.");
                    continue;
                }

                var r = await CleanSingleAsync(target, token).ConfigureAwait(false);
                total.BytesFreed += r.BytesFreed;
                total.FilesDeleted += r.FilesDeleted;
                total.FilesFailed += r.FilesFailed;

                _log.Success(string.Format("  → {0}개 삭제, {1}개 실패, {2}",
                    r.FilesDeleted, r.FilesFailed, FormatSize(r.BytesFreed)));
            }

            _log.Header(string.Format("=== 정리 완료: 총 {0} 확보, {1}개 파일 삭제 ===",
                FormatSize(total.BytesFreed), total.FilesDeleted));

            return total;
        }

        private async Task<CleanResult> CleanSingleAsync(CleanTarget target, CancellationToken token)
        {
            var result = new CleanResult();

            await Task.Run(() =>
            {
                SearchOption opt = target.Recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                foreach (string file in SecurityHelper.EnumerateFilesSafe(target.Path, "*", opt))
                {
                    if (token.IsCancellationRequested) return;
                    try
                    {
                        var fi = new FileInfo(file);
                        long size = fi.Length;
                        // 읽기 전용 속성 제거
                        if ((fi.Attributes & FileAttributes.ReadOnly) != 0)
                        {
                            fi.Attributes &= ~FileAttributes.ReadOnly;
                        }
                        fi.Delete();
                        result.BytesFreed += size;
                        result.FilesDeleted++;
                    }
                    catch
                    {
                        result.FilesFailed++;
                    }
                }

                // 빈 하위 폴더 제거 시도
                if (target.Recursive)
                {
                    try
                    {
                        foreach (var dir in Directory.GetDirectories(target.Path))
                        {
                            TryRemoveIfEmpty(dir);
                        }
                    }
                    catch { /* 무시 */ }
                }
            }, token).ConfigureAwait(false);

            return result;
        }

        private void TryRemoveIfEmpty(string dir)
        {
            try
            {
                foreach (var sub in Directory.GetDirectories(dir)) TryRemoveIfEmpty(sub);
                if (Directory.GetFileSystemEntries(dir).Length == 0)
                {
                    Directory.Delete(dir, false);
                }
            }
            catch { /* 무시 */ }
        }

        public static string FormatSize(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            if (bytes < 1024L * 1024) return (bytes / 1024.0).ToString("0.0") + " KB";
            if (bytes < 1024L * 1024 * 1024) return (bytes / 1024.0 / 1024).ToString("0.0") + " MB";
            return (bytes / 1024.0 / 1024 / 1024).ToString("0.00") + " GB";
        }
    }
}
