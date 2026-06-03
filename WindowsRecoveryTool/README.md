# Windows Recovery Tool

윈도우 시스템 문제 발생 시 사용자가 쉽게 복구 작업을 수행할 수 있도록 돕는 GUI 기반 도구입니다.

## 주요 기능

### 기획안 5종 (보강 완료)
1. **시스템 파일 복구** — SFC (`sfc /scannow`), DISM `ScanHealth` / `RestoreHealth`, 자동 시퀀스(SFC → DISM → SFC)
2. **디스크 오류 검사** — `chkdsk` 실행 (드라이브 드롭다운, /f /r 옵션, 부팅 시 검사 예약)
3. **레지스트리 정리** — App Paths / SharedDLLs / Uninstall (32/64) / Run / RunOnce / MUI Cache 스캔, `.reg` 자동 백업, 체크박스로 선택 삭제
4. **드라이버 백업 / 복원** — `pnputil /export-driver`, `/add-driver /install`, WMI로 드라이버 목록 표시, 마지막 폴더 기억
5. **시스템 복원 지점 생성** — `Checkpoint-Computer`, 시스템 보호 활성화 토글

### 신규 추가 5종
6. **네트워크 초기화** — `ipconfig /flushdns`, `/release` `/renew`, `netsh winsock reset`, `netsh int ip reset`, `netsh advfirewall reset`, `netsh winhttp reset proxy` (체크박스로 선택)
7. **임시 파일 정리** — `%TEMP%`, `Windows\Temp`, Prefetch, SoftwareDistribution\Download, 썸네일 캐시 등 정리 + 크기 계산
8. **Windows Update 재설정** — 관련 서비스 중지 → SoftwareDistribution / catroot2 백업(이름 변경) → BITS 큐 정리 → 서비스 재시작
9. **시스템 정보** — OS / 빌드 / CPU / RAM / BIOS / 디스크 / 네트워크 IP / 가동 시간 / Windows 활성화 상태 (LicenseStatus), 클립보드 복사
10. **Hosts 파일 관리** — 보기 / 편집 / 저장(자동 백업) / 백업 파일에서 복원 / Windows 기본값 초기화

## 보강 / 보안 사항

- **취소 기능**: 모든 비동기 작업이 `CancellationToken`을 받아 [작업 취소] 버튼으로 즉시 중단 (자식 프로세스 트리까지 `taskkill /T /F`)
- **PowerShell 인젝션 방어**: 사용자 입력은 `EncodedCommand`(Base64) 방식으로 PowerShell에 전달, 단일 따옴표 이스케이프
- **경로 검증**: 백업/복원 폴더가 `C:\Windows`, `System32`, `Program Files`, `ProgramData` 등 시스템 폴더면 거부 (`SecurityHelper.IsValidBackupFolder`)
- **복원 지점 이름 검증**: 길이 64자 제한, 위험 문자(`'`, `"`, `;`, `|`, `&`, `<`, `>`, 줄바꿈 등) 차단
- **레지스트리 삭제 이중 확인**: 백업 권장 메시지 + Yes/No 확인 다이얼로그
- **hosts 자동 백업**: 저장 시점에 무조건 백업, 원자적 쓰기(임시 파일 → 복사)
- **로그 메모리 보호**: RichTextBox가 100만 자 초과 시 자동 잘림
- **권한 부족 시 경고**: 관리자 권한 없이 시작하면 경고 표시, 상단 상태 라벨에 표시
- **장시간 작업 종료 방어**: 작업 중 창 닫기 시 확인 + 진행 중 작업 자동 취소

## UX 개선

- **컬러 로그 (RichTextBox)** — Info/Success/Warning/Error/Header 색상 구분
- **메뉴 바** — 파일(저장/지우기/로그 폴더 열기/종료), 도구(자동 저장 토글/설정 폴더), 도움말(정보)
- **단축키** — Ctrl+S 로그 저장, Ctrl+L 로그 지우기, F1 정보, Alt+F4 종료
- **자동 저장 로그** — 토글 시 `Documents\WindowsRecoveryTool\Logs\AutoLog_yyyyMMdd.txt`에 실시간 추가
- **설정 영속화** — 마지막 사용 기능, 백업 폴더 등 `%LOCALAPPDATA%\WindowsRecoveryTool\settings.ini`에 저장
- **About 다이얼로그** — 버전 및 기능 목록

## 기술 스택

- C# / WinForms / **.NET Framework 4.8**
- 명령 실행: `System.Diagnostics.Process` (UTF-8 stdout 파이프, 비동기 + CancellationToken)
- 드라이버 / 시스템 정보: `pnputil`, `System.Management` (WMI)
- 레지스트리: `Microsoft.Win32.Registry`
- 복원 지점: PowerShell `Checkpoint-Computer` (EncodedCommand)
- 권한: app.manifest `requireAdministrator`
- 대상 OS: Windows 10 / Windows 11

## 빌드

Visual Studio 2019 이상에서 `WindowsRecoveryTool.sln`을 열고 빌드합니다.

```
WindowsRecoveryTool/
├── WindowsRecoveryTool.sln
└── WindowsRecoveryTool/
    ├── Program.cs              진입점, 관리자 권한 체크
    ├── MainForm.cs / .Designer 메인 UI (메뉴바, 로그, 10개 기능 패널)
    ├── AboutForm.cs / .Designer 정보 다이얼로그
    ├── Features/
    │   ├── SystemFileRepair.cs     SFC / DISM
    │   ├── DiskCheck.cs            chkdsk + 부팅 예약
    │   ├── RegistryCleaner.cs      6종 위치 스캔 + 백업/삭제
    │   ├── DriverBackup.cs         pnputil + WMI
    │   ├── RestorePoint.cs         Checkpoint-Computer + 보호 활성화
    │   ├── NetworkReset.cs         Winsock/TCP/DNS/방화벽/프록시
    │   ├── TempCleaner.cs          Temp/Prefetch/캐시 정리
    │   ├── WindowsUpdateReset.cs   WU 캐시 초기화
    │   ├── SystemInfo.cs           OS/CPU/RAM/활성화 상태
    │   └── HostsManager.cs         hosts 보기/편집/백업/복원
    ├── Helpers/
    │   ├── ProcessRunner.cs        CancellationToken 지원
    │   ├── LogWriter.cs            레벨/색상/자동저장
    │   ├── Settings.cs             INI 영속화
    │   └── SecurityHelper.cs       경로/입력 검증
    ├── Properties/AssemblyInfo.cs
    └── Resources/app.manifest      requireAdministrator UAC
```

## 주의사항

- 모든 작업은 관리자 권한으로 실행되어야 합니다.
- 레지스트리/hosts 수정은 자동 백업되지만, 추가 백업을 권장합니다.
- C: 드라이브 chkdsk(/f, /r)는 재부팅 후 검사가 예약됩니다.
- Winsock/TCP/IP 초기화, Windows Update 재설정 후에는 재부팅을 권장합니다.
- UI 프리징 방지를 위해 모든 명령은 `async/await` + 별도 프로세스로 실행됩니다.
