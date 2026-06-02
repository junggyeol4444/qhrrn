# Windows Recovery Tool

윈도우 시스템 문제 발생 시 사용자가 쉽게 복구 작업을 수행할 수 있도록 돕는 GUI 기반 도구입니다.

## 주요 기능

1. **시스템 파일 복구** - SFC (`sfc /scannow`) 및 DISM (`DISM /Online /Cleanup-Image /RestoreHealth`) 실행
2. **디스크 오류 검사** - `chkdsk` 실행 (드라이브 선택 가능, /f /r 옵션)
3. **레지스트리 정리** - 고아 키 검색 및 정리 (자동 백업 지원)
4. **드라이버 백업 / 복원** - `pnputil`을 이용한 드라이버 백업/복원
5. **시스템 복원 지점 생성** - PowerShell `Checkpoint-Computer` 실행

## 기술 스택

- 언어: **C#**
- UI 프레임워크: **WinForms**
- 런타임: **.NET Framework 4.8**
- 대상 OS: **Windows 10 / Windows 11**
- 실행 권한: **관리자 권한 필요 (UAC)**

## 빌드

Visual Studio 2019 이상에서 `WindowsRecoveryTool.sln`을 열고 빌드합니다.

```
WindowsRecoveryTool/
├── WindowsRecoveryTool.sln
├── WindowsRecoveryTool/
│   ├── Program.cs                  진입점, 관리자 권한 체크
│   ├── MainForm.cs                 메인 화면
│   ├── MainForm.Designer.cs
│   ├── Features/
│   │   ├── SystemFileRepair.cs     SFC/DISM
│   │   ├── DiskCheck.cs            chkdsk
│   │   ├── RegistryCleaner.cs      레지스트리 정리
│   │   ├── DriverBackup.cs         드라이버 백업/복원
│   │   └── RestorePoint.cs         복원 지점 생성
│   ├── Helpers/
│   │   ├── ProcessRunner.cs        명령 실행 공통 헬퍼
│   │   └── LogWriter.cs            로그 저장
│   └── Resources/
│       └── app.manifest            관리자 권한 UAC 설정
```

## 화면 구성

- **상단**: 프로그램 타이틀 + 관리자 권한 상태 표시
- **좌측**: 기능 선택 메뉴 (5개 버튼 세로 나열)
- **우측**: 선택한 기능의 실행 패널 (옵션 + 실행 버튼)
- **하단**: 로그 출력 창 (실시간 텍스트 출력)
- **하단 우측**: 로그 저장 / 로그 지우기 버튼

## 주의사항

- 모든 작업은 관리자 권한으로 실행되어야 합니다.
- 레지스트리 정리 전 반드시 백업을 수행하세요.
- 디스크 검사 시 시스템 드라이브는 재부팅 후 검사가 예약됩니다.
- 작업 중 UI 프리징 방지를 위해 모든 명령은 비동기로 실행됩니다.
