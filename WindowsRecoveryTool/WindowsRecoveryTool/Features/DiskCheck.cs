using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool.Features
{
    public class DiskCheck
    {
        private readonly Logger _log;

        public DiskCheck(Logger log)
        {
            _log = log;
        }

        public static List<string> GetAvailableDrives()
        {
            var drives = new List<string>();
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                if (d.IsReady && (d.DriveType == DriveType.Fixed || d.DriveType == DriveType.Removable))
                {
                    drives.Add(d.Name.TrimEnd('\\'));
                }
            }
            return drives;
        }

        public async Task<bool> RunChkdskAsync(string driveLetter, bool fixErrors, bool recoverSectors,
            CancellationToken token)
        {
            if (!SecurityHelper.IsValidDriveLetter(driveLetter))
            {
                _log.Error("잘못된 드라이브 문자입니다: " + driveLetter);
                return false;
            }

            string options = "";
            if (fixErrors) options += " /f";
            if (recoverSectors) options += " /r";

            _log.Header("=== 디스크 오류 검사 시작 ===");
            _log.Info("드라이브: " + driveLetter + " / 옵션:" + (options.Length == 0 ? " (읽기 전용)" : options));

            bool isSystem = driveLetter.StartsWith("C", StringComparison.OrdinalIgnoreCase);
            if (isSystem && (fixErrors || recoverSectors))
            {
                _log.Warning("시스템 드라이브(C:)에 대한 /f 또는 /r 옵션은 즉시 실행되지 않습니다.");
                _log.Warning("재부팅 시 검사가 예약될 수 있습니다.");
            }

            try
            {
                // chkdsk가 사용 중 디스크 잠금이 필요할 때 묻는 프롬프트에 N(No)으로 응답하여
                // 재부팅 후 검사 예약 경로로 진입 (시스템 드라이브 대응)
                int code = await ProcessRunner.RunCmdAsync(
                    "echo n | chkdsk " + driveLetter + options,
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                _log.Header("=== 디스크 검사 종료 (코드: " + code + ") ===");

                switch (code)
                {
                    case 0: _log.Success("디스크에 문제가 없거나 검사가 정상 완료되었습니다."); break;
                    case 1: _log.Success("일부 오류가 발견되어 수정되었습니다."); break;
                    case 2: _log.Warning("디스크 정리가 수행되었거나 정리 옵션이 필요합니다."); break;
                    case 3: _log.Warning("재부팅 후 검사가 예약되었거나, 디스크에 접근할 수 없습니다."); break;
                    case -2: _log.Warning("사용자에 의해 취소되었습니다."); break;
                    default: _log.Warning("알 수 없는 종료 코드: " + code); break;
                }

                return code == 0 || code == 1;
            }
            catch (Exception ex)
            {
                _log.Error("chkdsk 실행 예외: " + ex.Message);
                return false;
            }
        }

        public async Task<bool> ScheduleAtBootAsync(string driveLetter, CancellationToken token)
        {
            if (!SecurityHelper.IsValidDriveLetter(driveLetter))
            {
                _log.Error("잘못된 드라이브 문자: " + driveLetter);
                return false;
            }

            _log.Header("=== 부팅 시 chkdsk 예약 ===");
            _log.Info("명령: chkntfs " + driveLetter + " (확인) / 예약: fsutil dirty set " + driveLetter);

            try
            {
                int code = await ProcessRunner.RunAsync(
                    "fsutil.exe", "dirty set " + driveLetter,
                    line => _log.Info(line),
                    line => _log.Error(line),
                    token).ConfigureAwait(false);

                if (code == 0)
                {
                    _log.Success("재부팅 시 자동 검사가 예약되었습니다.");
                    return true;
                }
                _log.Warning("예약 실패 (코드: " + code + ")");
                return false;
            }
            catch (Exception ex)
            {
                _log.Error("예약 실패: " + ex.Message);
                return false;
            }
        }
    }
}
