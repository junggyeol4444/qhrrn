using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsRecoveryTool.Features;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool
{
    public partial class MainForm : Form
    {
        private readonly Logger _logger;
        private readonly SystemFileRepair _systemFileRepair;
        private readonly DiskCheck _diskCheck;
        private readonly RegistryCleaner _registryCleaner;
        private readonly DriverBackup _driverBackup;
        private readonly RestorePoint _restorePoint;
        private readonly NetworkReset _networkReset;
        private readonly TempCleaner _tempCleaner;
        private readonly WindowsUpdateReset _wuReset;
        private readonly SystemInfo _systemInfo;
        private readonly HostsManager _hostsManager;

        private CancellationTokenSource _currentCts;
        private bool _isBusy;
        private string _activeFeatureKey;

        public MainForm()
        {
            InitializeComponent();

            _logger = new Logger(AppendLog);
            _systemFileRepair = new SystemFileRepair(_logger);
            _diskCheck = new DiskCheck(_logger);
            _registryCleaner = new RegistryCleaner(_logger);
            _driverBackup = new DriverBackup(_logger);
            _restorePoint = new RestorePoint(_logger);
            _networkReset = new NetworkReset(_logger);
            _tempCleaner = new TempCleaner(_logger);
            _wuReset = new WindowsUpdateReset(_logger);
            _systemInfo = new SystemInfo(_logger);
            _hostsManager = new HostsManager(_logger);

            BuildLeftMenu();
            UpdateAdminStatus();
            LoadInitialSettings();

            // 마지막 선택했던 기능으로 복원, 없으면 첫 번째 기능 표시
            string last = Settings.LastFeature;
            if (string.IsNullOrEmpty(last) || !TryShowFeature(last))
            {
                ShowSystemFileRepairPanel();
                _activeFeatureKey = "sysfile";
            }

            _logger.Header("Windows Recovery Tool 시작됨 (" + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ")");
            _logger.Info("좌측 메뉴에서 실행할 기능을 선택하세요. 작업 중 [작업 취소] 버튼으로 중단할 수 있습니다.");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                var r = MessageBox.Show(
                    "작업이 진행 중입니다. 그래도 종료하시겠습니까?",
                    "종료 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (r != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                if (_currentCts != null)
                {
                    try { _currentCts.Cancel(); } catch { }
                }
            }

            if (!string.IsNullOrEmpty(_activeFeatureKey))
            {
                Settings.LastFeature = _activeFeatureKey;
            }

            base.OnFormClosing(e);
        }

        #region 초기화 / 메뉴 구성

        private void LoadInitialSettings()
        {
            menuAutoSave.Checked = Settings.AutoSaveLog;
            LogWriter.AutoSaveEnabled = Settings.AutoSaveLog;
        }

        private void UpdateAdminStatus()
        {
            bool isAdmin = Program.IsRunAsAdministrator();
            if (isAdmin)
            {
                lblAdminStatus.Text = "관리자 권한: 활성화됨";
                lblAdminStatus.ForeColor = Color.LightGreen;
            }
            else
            {
                lblAdminStatus.Text = "관리자 권한: 비활성화 (제한된 기능)";
                lblAdminStatus.ForeColor = Color.OrangeRed;
            }
        }

        private void BuildLeftMenu()
        {
            flpMenu.Controls.Clear();

            AddMenuButton("sysfile", "1. 시스템 파일 복구", "SFC / DISM",
                (s, e) => SwitchFeature("sysfile", ShowSystemFileRepairPanel));
            AddMenuButton("disk", "2. 디스크 오류 검사", "chkdsk",
                (s, e) => SwitchFeature("disk", ShowDiskCheckPanel));
            AddMenuButton("registry", "3. 레지스트리 정리", "스캔 / 백업 / 삭제",
                (s, e) => SwitchFeature("registry", ShowRegistryCleanerPanel));
            AddMenuButton("driver", "4. 드라이버 백업/복원", "pnputil",
                (s, e) => SwitchFeature("driver", ShowDriverPanel));
            AddMenuButton("restore", "5. 복원 지점 생성", "Checkpoint-Computer",
                (s, e) => SwitchFeature("restore", ShowRestorePointPanel));
            AddMenuButton("network", "6. 네트워크 초기화", "Winsock / DNS / TCP",
                (s, e) => SwitchFeature("network", ShowNetworkResetPanel));
            AddMenuButton("tempclean", "7. 임시 파일 정리", "Temp / Prefetch",
                (s, e) => SwitchFeature("tempclean", ShowTempCleanerPanel));
            AddMenuButton("wureset", "8. Windows Update 재설정", "캐시 초기화",
                (s, e) => SwitchFeature("wureset", ShowWindowsUpdateResetPanel));
            AddMenuButton("sysinfo", "9. 시스템 정보", "OS / CPU / RAM / 활성화",
                (s, e) => SwitchFeature("sysinfo", ShowSystemInfoPanel));
            AddMenuButton("hosts", "10. Hosts 파일 관리", "보기 / 백업 / 복원",
                (s, e) => SwitchFeature("hosts", ShowHostsManagerPanel));
        }

        private void AddMenuButton(string key, string title, string sub, EventHandler onClick)
        {
            var btn = new Button
            {
                Tag = key,
                Width = flpMenu.ClientSize.Width - 18,
                Height = 56,
                Margin = new Padding(0, 0, 0, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 60, 63),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Text = title + "\n      " + sub,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 84);
            btn.FlatAppearance.BorderSize = 1;
            btn.Click += onClick;
            flpMenu.Controls.Add(btn);
        }

        private void SwitchFeature(string key, Action showAction)
        {
            if (_isBusy)
            {
                _logger.Warning("작업 진행 중에는 다른 기능으로 전환할 수 없습니다.");
                return;
            }
            _activeFeatureKey = key;
            HighlightActiveMenu(key);
            showAction();
        }

        private bool TryShowFeature(string key)
        {
            switch (key)
            {
                case "sysfile":   ShowSystemFileRepairPanel(); break;
                case "disk":      ShowDiskCheckPanel(); break;
                case "registry":  ShowRegistryCleanerPanel(); break;
                case "driver":    ShowDriverPanel(); break;
                case "restore":   ShowRestorePointPanel(); break;
                case "network":   ShowNetworkResetPanel(); break;
                case "tempclean": ShowTempCleanerPanel(); break;
                case "wureset":   ShowWindowsUpdateResetPanel(); break;
                case "sysinfo":   ShowSystemInfoPanel(); break;
                case "hosts":     ShowHostsManagerPanel(); break;
                default: return false;
            }
            _activeFeatureKey = key;
            HighlightActiveMenu(key);
            return true;
        }

        private void HighlightActiveMenu(string activeKey)
        {
            foreach (Control c in flpMenu.Controls)
            {
                var btn = c as Button;
                if (btn == null) continue;
                bool active = string.Equals(btn.Tag as string, activeKey, StringComparison.Ordinal);
                btn.BackColor = active ? Color.FromArgb(0, 122, 204) : Color.FromArgb(60, 60, 63);
            }
        }

        #endregion

        #region 로그 / 상태 / 취소

        public void AppendLog(string message, LogLevel level)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.BeginInvoke(new Action<string, LogLevel>(AppendLog), message, level);
                return;
            }

            string line = LogWriter.FormatLine(message ?? "", level);
            Color color = LogWriter.GetColor(level);

            int start = rtbLog.TextLength;
            rtbLog.AppendText(line + Environment.NewLine);
            int end = rtbLog.TextLength;

            rtbLog.SelectionStart = start;
            rtbLog.SelectionLength = end - start;
            rtbLog.SelectionColor = color;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.ScrollToCaret();

            // 로그가 너무 길어지면 잘라내기 (메모리 보호)
            if (rtbLog.TextLength > 1_000_000)
            {
                int trimTo = 200_000;
                rtbLog.Select(0, rtbLog.TextLength - trimTo);
                rtbLog.SelectedText = "[... 이전 로그가 잘렸습니다 ...]\n";
            }

            LogWriter.AutoAppend(line);
        }

        private CancellationToken BeginOperation(string statusText)
        {
            if (_currentCts != null)
            {
                try { _currentCts.Dispose(); } catch { }
            }
            _currentCts = new CancellationTokenSource();
            SetBusy(true, statusText);
            return _currentCts.Token;
        }

        private void EndOperation()
        {
            SetBusy(false);
            if (_currentCts != null)
            {
                try { _currentCts.Dispose(); } catch { }
                _currentCts = null;
            }
        }

        private void SetBusy(bool busy, string statusText = "")
        {
            _isBusy = busy;
            if (InvokeRequired) { BeginInvoke(new Action(() => SetBusy(busy, statusText))); return; }

            progressBar.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            progressBar.MarqueeAnimationSpeed = busy ? 30 : 0;
            lblStatus.Text = busy ? statusText : "대기 중";

            btnCancel.Enabled = busy;

            foreach (Control c in flpMenu.Controls)
            {
                c.Enabled = !busy;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_currentCts != null && !_currentCts.IsCancellationRequested)
            {
                _logger.Warning("[취소 요청] 사용자에 의해 작업 중단을 요청했습니다...");
                try { _currentCts.Cancel(); } catch { }
            }
        }

        #endregion

        #region 메뉴 핸들러

        private void menuSaveLog_Click(object sender, EventArgs e)
        {
            string text = rtbLog.Text;
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("저장할 로그가 없습니다.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string path = LogWriter.SaveLog(text);
                MessageBox.Show("로그가 저장되었습니다.\n\n" + path,
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("로그 저장 실패: " + ex.Message, "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuClearLog_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();
        }

        private void menuOpenLogFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = LogWriter.GetLogFolder();
                Directory.CreateDirectory(folder);
                Process.Start("explorer.exe", "\"" + folder + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show("폴더를 열 수 없습니다: " + ex.Message, "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuAutoSave_Click(object sender, EventArgs e)
        {
            Settings.AutoSaveLog = menuAutoSave.Checked;
            LogWriter.AutoSaveEnabled = menuAutoSave.Checked;
            _logger.Info("로그 자동 저장: " + (menuAutoSave.Checked ? "ON" : "OFF"));
            if (menuAutoSave.Checked && !string.IsNullOrEmpty(LogWriter.AutoSavePath))
            {
                _logger.Info("자동 저장 경로: " + LogWriter.AutoSavePath);
            }
        }

        private void menuOpenSettings_Click(object sender, EventArgs e)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "WindowsRecoveryTool");
                Directory.CreateDirectory(folder);
                Process.Start("explorer.exe", "\"" + folder + "\"");
            }
            catch (Exception ex)
            {
                MessageBox.Show("폴더를 열 수 없습니다: " + ex.Message, "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            using (var f = new AboutForm())
            {
                f.ShowDialog(this);
            }
        }

        #endregion

        #region 공통 UI 헬퍼

        private void ClearFeaturePanel()
        {
            pnlFeatureContainer.Controls.Clear();
        }

        private Label MakeTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };
        }

        private Label MakeDesc(string text, int y = 40, int height = 50)
        {
            return new Label
            {
                Text = text,
                Location = new Point(15, y),
                Size = new Size(820, height),
                Font = new Font("Segoe UI", 9F)
            };
        }

        private Button MakeAccentButton(string text, int x, int y, int w)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 35),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private Button MakeSecondaryButton(string text, int x, int y, int w)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 35),
                Font = new Font("Segoe UI", 9F)
            };
        }

        private async Task RunSafe(string statusText, Func<CancellationToken, Task> work)
        {
            if (_isBusy) return;
            var token = BeginOperation(statusText);
            try { await work(token); }
            catch (OperationCanceledException) { _logger.Warning("작업이 취소되었습니다."); }
            catch (Exception ex) { _logger.Error("예상치 못한 오류: " + ex.Message); }
            finally { EndOperation(); }
        }

        #endregion

        #region 1) 시스템 파일 복구

        private void ShowSystemFileRepairPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("1. 시스템 파일 복구 (SFC / DISM)"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "Windows 시스템 파일 손상을 검사하고 복구합니다.\n" +
                "권장 순서: ① SFC 실행 → 결과에 손상이 남으면 ② DISM 실행 → ③ SFC 재실행"));

            var btnSfc = MakeSecondaryButton("SFC /SCANNOW", 15, 105, 180);
            btnSfc.Click += async (s, e) => await RunSafe("SFC 검사 중...",
                t => _systemFileRepair.RunSfcAsync(t));

            var btnScanHealth = MakeSecondaryButton("DISM ScanHealth", 205, 105, 180);
            btnScanHealth.Click += async (s, e) => await RunSafe("DISM ScanHealth 중...",
                t => _systemFileRepair.RunDismCheckHealthAsync(t));

            var btnDism = MakeSecondaryButton("DISM RestoreHealth", 395, 105, 180);
            btnDism.Click += async (s, e) => await RunSafe("DISM 복구 중...",
                t => _systemFileRepair.RunDismAsync(t));

            var btnAll = MakeAccentButton("자동 (SFC → DISM → SFC)", 585, 105, 240);
            btnAll.Click += async (s, e) => await RunSafe("자동 복구 시퀀스 실행 중...", async t =>
            {
                await _systemFileRepair.RunSfcAsync(t);
                if (t.IsCancellationRequested) return;
                await _systemFileRepair.RunDismAsync(t);
                if (t.IsCancellationRequested) return;
                await _systemFileRepair.RunSfcAsync(t);
            });

            pnlFeatureContainer.Controls.Add(btnSfc);
            pnlFeatureContainer.Controls.Add(btnScanHealth);
            pnlFeatureContainer.Controls.Add(btnDism);
            pnlFeatureContainer.Controls.Add(btnAll);
        }

        #endregion

        #region 2) 디스크 오류 검사

        private void ShowDiskCheckPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("2. 디스크 오류 검사 (chkdsk)"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "선택한 드라이브의 파일 시스템 오류 및 불량 섹터를 검사합니다.\n" +
                "시스템 드라이브(C:)에서 /f 또는 /r 옵션은 재부팅 시 검사가 예약됩니다."));

            var lblDrive = new Label { Text = "드라이브:", Location = new Point(15, 100), AutoSize = true };

            var cmbDrive = new ComboBox
            {
                Location = new Point(85, 97),
                Size = new Size(80, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var drv in DiskCheck.GetAvailableDrives()) cmbDrive.Items.Add(drv);
            if (cmbDrive.Items.Count > 0) cmbDrive.SelectedIndex = 0;

            var chkFix = new CheckBox
            {
                Text = "오류 자동 수정 (/f)",
                Location = new Point(185, 98), AutoSize = true, Checked = true
            };

            var chkRecover = new CheckBox
            {
                Text = "불량 섹터 복구 (/r)",
                Location = new Point(335, 98), AutoSize = true
            };

            var btnRun = MakeAccentButton("디스크 검사 실행", 15, 140, 180);
            btnRun.Click += async (s, e) =>
            {
                if (cmbDrive.SelectedItem == null)
                {
                    MessageBox.Show("드라이브를 선택하세요.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string drive = cmbDrive.SelectedItem.ToString();
                if (drive.StartsWith("C", StringComparison.OrdinalIgnoreCase) &&
                    (chkFix.Checked || chkRecover.Checked))
                {
                    var r = MessageBox.Show(
                        "시스템 드라이브(C:) 검사는 재부팅 후 실행됩니다.\n계속하시겠습니까?",
                        "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes) return;
                }
                await RunSafe("디스크 검사 중...", t =>
                    _diskCheck.RunChkdskAsync(drive, chkFix.Checked, chkRecover.Checked, t));
            };

            var btnSchedule = MakeSecondaryButton("재부팅 시 검사 예약", 205, 140, 180);
            btnSchedule.Click += async (s, e) =>
            {
                if (cmbDrive.SelectedItem == null) return;
                string drive = cmbDrive.SelectedItem.ToString();
                var r = MessageBox.Show(
                    drive + " 드라이브에 대해 다음 부팅 시 자동 검사를 예약합니다.\n계속하시겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
                await RunSafe("부팅 검사 예약 중...", t => _diskCheck.ScheduleAtBootAsync(drive, t));
            };

            pnlFeatureContainer.Controls.Add(lblDrive);
            pnlFeatureContainer.Controls.Add(cmbDrive);
            pnlFeatureContainer.Controls.Add(chkFix);
            pnlFeatureContainer.Controls.Add(chkRecover);
            pnlFeatureContainer.Controls.Add(btnRun);
            pnlFeatureContainer.Controls.Add(btnSchedule);
        }

        #endregion

        #region 3) 레지스트리 정리

        private void ShowRegistryCleanerPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("3. 레지스트리 정리"));
            var lblDesc = MakeDesc(
                "고아 App Paths / SharedDLLs / Uninstall / Run / MUI Cache 항목을 검색합니다.\n" +
                "[중요] 삭제 전 반드시 백업을 수행하세요. 잘못된 삭제는 시스템 동작에 영향을 줄 수 있습니다.");
            lblDesc.ForeColor = Color.FromArgb(140, 30, 30);
            pnlFeatureContainer.Controls.Add(lblDesc);

            var lv = new ListView
            {
                Location = new Point(15, 100),
                Size = new Size(820, 80),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                CheckBoxes = true,
                Font = new Font("Segoe UI", 8F)
            };
            lv.Columns.Add("경로", 320);
            lv.Columns.Add("값/이름", 180);
            lv.Columns.Add("사유", 220);
            lv.Columns.Add("Hive", 60);

            var btnScan = MakeSecondaryButton("스캔", 15, 190, 100);
            var btnBackup = MakeSecondaryButton("레지스트리 백업", 125, 190, 140);
            var btnDelete = MakeAccentButton("선택 항목 삭제", 275, 190, 140);
            btnDelete.BackColor = Color.FromArgb(140, 30, 30);
            btnDelete.Enabled = false;

            btnScan.Click += async (s, e) => await RunSafe("레지스트리 스캔 중...", async t =>
            {
                var entries = await _registryCleaner.ScanAsync(t);
                Invoke(new Action(() =>
                {
                    lv.Items.Clear();
                    foreach (var entry in entries)
                    {
                        var it = new ListViewItem(entry.Path);
                        it.SubItems.Add(entry.ValueName + " = " + entry.ValueData);
                        it.SubItems.Add(entry.Reason);
                        it.SubItems.Add(entry.Hive);
                        it.Tag = entry;
                        lv.Items.Add(it);
                    }
                    btnDelete.Enabled = entries.Count > 0;
                }));
            });

            btnBackup.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "레지스트리 백업 파일을 저장할 폴더를 선택하세요.";
                    if (!string.IsNullOrEmpty(Settings.RegistryBackupFolder) &&
                        Directory.Exists(Settings.RegistryBackupFolder))
                    {
                        fbd.SelectedPath = Settings.RegistryBackupFolder;
                    }
                    if (fbd.ShowDialog(this) != DialogResult.OK) return;

                    await RunSafe("레지스트리 백업 중...", async t =>
                    {
                        string path = await _registryCleaner.BackupAsync(fbd.SelectedPath, t);
                        if (!string.IsNullOrEmpty(path))
                        {
                            Invoke(new Action(() =>
                                MessageBox.Show(this, "백업 완료:\n" + path, "백업 성공",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)));
                        }
                    });
                }
            };

            btnDelete.Click += async (s, e) =>
            {
                var toDelete = new List<RegistryEntry>();
                foreach (ListViewItem it in lv.CheckedItems)
                    toDelete.Add((RegistryEntry)it.Tag);

                if (toDelete.Count == 0)
                {
                    MessageBox.Show("삭제할 항목을 체크박스로 선택하세요.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var r = MessageBox.Show(
                    string.Format("선택된 {0}개 항목을 삭제합니다.\n반드시 백업이 선행되었는지 확인하세요.\n\n계속하시겠습니까?",
                        toDelete.Count),
                    "삭제 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;

                await RunSafe("레지스트리 항목 삭제 중...", async t =>
                {
                    int deleted = await _registryCleaner.DeleteEntriesAsync(toDelete, t);
                    Invoke(new Action(() =>
                    {
                        var remove = new List<ListViewItem>();
                        foreach (ListViewItem it in lv.CheckedItems) remove.Add(it);
                        foreach (var it in remove) lv.Items.Remove(it);
                        MessageBox.Show(this, string.Format("{0}개 항목이 삭제되었습니다.", deleted),
                            "삭제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                });
            };

            pnlFeatureContainer.Controls.Add(lv);
            pnlFeatureContainer.Controls.Add(btnScan);
            pnlFeatureContainer.Controls.Add(btnBackup);
            pnlFeatureContainer.Controls.Add(btnDelete);
        }

        #endregion

        #region 4) 드라이버 백업/복원

        private void ShowDriverPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("4. 드라이버 백업 / 복원"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "pnputil을 사용해 현재 설치된 드라이버를 백업하거나 백업된 드라이버를 복원합니다."));

            var lv = new ListView
            {
                Location = new Point(15, 80),
                Size = new Size(820, 90),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 8F)
            };
            lv.Columns.Add("장치 이름", 280);
            lv.Columns.Add("버전", 100);
            lv.Columns.Add("제조사", 200);
            lv.Columns.Add("INF", 130);

            var btnList = MakeSecondaryButton("드라이버 목록", 15, 180, 150);
            var btnBackup = MakeAccentButton("드라이버 백업", 175, 180, 150);
            var btnRestore = MakeSecondaryButton("드라이버 복원", 335, 180, 150);
            btnRestore.BackColor = Color.FromArgb(70, 130, 180);
            btnRestore.ForeColor = Color.White;
            btnRestore.FlatStyle = FlatStyle.Flat;

            btnList.Click += async (s, e) => await RunSafe("드라이버 목록 조회 중...", async t =>
            {
                var drivers = await _driverBackup.GetInstalledDriversAsync(t);
                Invoke(new Action(() =>
                {
                    lv.Items.Clear();
                    foreach (var d in drivers)
                    {
                        var it = new ListViewItem(d.DeviceName);
                        it.SubItems.Add(d.DriverVersion);
                        it.SubItems.Add(d.Manufacturer);
                        it.SubItems.Add(d.InfName);
                        lv.Items.Add(it);
                    }
                }));
            });

            btnBackup.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "드라이버를 백업할 폴더를 선택하세요.";
                    if (!string.IsNullOrEmpty(Settings.DriverBackupFolder) &&
                        Directory.Exists(Settings.DriverBackupFolder))
                    {
                        fbd.SelectedPath = Settings.DriverBackupFolder;
                    }
                    if (fbd.ShowDialog(this) != DialogResult.OK) return;

                    await RunSafe("드라이버 백업 중...", async t =>
                    {
                        bool ok = await _driverBackup.BackupDriversAsync(fbd.SelectedPath, t);
                        if (ok)
                        {
                            Invoke(new Action(() =>
                                MessageBox.Show(this, "드라이버 백업이 완료되었습니다.\n" + fbd.SelectedPath,
                                    "백업 완료", MessageBoxButtons.OK, MessageBoxIcon.Information)));
                        }
                    });
                }
            };

            btnRestore.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "복원할 드라이버 백업 폴더를 선택하세요.";
                    if (!string.IsNullOrEmpty(Settings.DriverBackupFolder) &&
                        Directory.Exists(Settings.DriverBackupFolder))
                    {
                        fbd.SelectedPath = Settings.DriverBackupFolder;
                    }
                    if (fbd.ShowDialog(this) != DialogResult.OK) return;

                    var r = MessageBox.Show(
                        "선택한 폴더의 모든 드라이버를 복원합니다.\n계속하시겠습니까?",
                        "복원 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes) return;

                    await RunSafe("드라이버 복원 중...",
                        t => _driverBackup.RestoreDriversAsync(fbd.SelectedPath, t));
                }
            };

            pnlFeatureContainer.Controls.Add(lv);
            pnlFeatureContainer.Controls.Add(btnList);
            pnlFeatureContainer.Controls.Add(btnBackup);
            pnlFeatureContainer.Controls.Add(btnRestore);
        }

        #endregion

        #region 5) 복원 지점

        private void ShowRestorePointPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("5. 시스템 복원 지점 생성"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "현재 시스템 상태를 복원 지점으로 저장합니다.\n" +
                "문제 발생 시 이 시점으로 시스템을 되돌릴 수 있습니다."));

            var lblName = new Label { Text = "복원 지점 이름:", Location = new Point(15, 100), AutoSize = true };
            var txtName = new TextBox
            {
                Location = new Point(125, 97),
                Size = new Size(400, 25),
                Text = "복원 지점 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                MaxLength = 64
            };

            var btnCreate = MakeAccentButton("복원 지점 생성", 15, 140, 180);
            btnCreate.Click += async (s, e) =>
            {
                string err;
                if (!SecurityHelper.IsValidRestorePointName(txtName.Text, out err))
                {
                    MessageBox.Show(err, "이름 검증 실패",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await RunSafe("복원 지점 생성 중...", async t =>
                {
                    bool ok = await _restorePoint.CreateRestorePointAsync(txtName.Text, t);
                    Invoke(new Action(() =>
                    {
                        if (ok)
                            MessageBox.Show(this, "복원 지점이 생성되었습니다.\n이름: " + txtName.Text,
                                "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show(this,
                                "복원 지점 생성에 실패했습니다.\n로그를 확인하세요.",
                                "실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                });
            };

            var btnEnable = MakeSecondaryButton("시스템 보호 활성화", 205, 140, 180);
            btnEnable.Click += async (s, e) =>
            {
                await RunSafe("시스템 보호 활성화 중...",
                    t => _restorePoint.EnableSystemProtectionAsync(t));
            };

            pnlFeatureContainer.Controls.Add(lblName);
            pnlFeatureContainer.Controls.Add(txtName);
            pnlFeatureContainer.Controls.Add(btnCreate);
            pnlFeatureContainer.Controls.Add(btnEnable);
        }

        #endregion

        #region 6) 네트워크 초기화

        private void ShowNetworkResetPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("6. 네트워크 초기화"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "네트워크 관련 설정을 초기화합니다. 인터넷/Wi-Fi 문제 해결에 도움이 됩니다.\n" +
                "Winsock/TCP 초기화 후에는 시스템 재부팅이 필요합니다."));

            var chkDns = new CheckBox { Text = "DNS 캐시 정리 (ipconfig /flushdns)", Location = new Point(15, 95), AutoSize = true, Checked = true };
            var chkRelease = new CheckBox { Text = "IP 해제/갱신 (release/renew)", Location = new Point(15, 118), AutoSize = true, Checked = true };
            var chkWinsock = new CheckBox { Text = "Winsock 재설정 (netsh winsock reset)", Location = new Point(320, 95), AutoSize = true, Checked = true };
            var chkTcp = new CheckBox { Text = "TCP/IP 재설정 (netsh int ip reset)", Location = new Point(320, 118), AutoSize = true, Checked = true };
            var chkFw = new CheckBox { Text = "방화벽 초기화 (advfirewall reset)", Location = new Point(15, 141), AutoSize = true };
            var chkProxy = new CheckBox { Text = "프록시 설정 초기화 (winhttp reset)", Location = new Point(320, 141), AutoSize = true };

            var btnRun = MakeAccentButton("네트워크 초기화 실행", 15, 170, 200);
            btnRun.Click += async (s, e) =>
            {
                NetworkResetOptions opts = NetworkResetOptions.None;
                if (chkDns.Checked) opts |= NetworkResetOptions.FlushDns;
                if (chkRelease.Checked) opts |= NetworkResetOptions.ReleaseRenew;
                if (chkWinsock.Checked) opts |= NetworkResetOptions.WinsockReset;
                if (chkTcp.Checked) opts |= NetworkResetOptions.TcpIpReset;
                if (chkFw.Checked) opts |= NetworkResetOptions.FirewallReset;
                if (chkProxy.Checked) opts |= NetworkResetOptions.ProxyReset;

                if (opts == NetworkResetOptions.None)
                {
                    MessageBox.Show("실행할 작업을 하나 이상 선택하세요.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if ((opts & (NetworkResetOptions.WinsockReset | NetworkResetOptions.TcpIpReset | NetworkResetOptions.FirewallReset)) != 0)
                {
                    var r = MessageBox.Show(
                        "선택한 작업은 시스템 재부팅이 필요할 수 있습니다.\n계속하시겠습니까?",
                        "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (r != DialogResult.Yes) return;
                }

                await RunSafe("네트워크 초기화 중...", t => _networkReset.RunAsync(opts, t));
            };

            pnlFeatureContainer.Controls.Add(chkDns);
            pnlFeatureContainer.Controls.Add(chkRelease);
            pnlFeatureContainer.Controls.Add(chkWinsock);
            pnlFeatureContainer.Controls.Add(chkTcp);
            pnlFeatureContainer.Controls.Add(chkFw);
            pnlFeatureContainer.Controls.Add(chkProxy);
            pnlFeatureContainer.Controls.Add(btnRun);
        }

        #endregion

        #region 7) 임시 파일 정리

        private List<CleanTarget> _tempTargets;
        private CheckedListBox _tempList;
        private Label _tempSizeLabel;

        private void ShowTempCleanerPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("7. 임시 파일 정리"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "임시 파일, 캐시, Prefetch 등을 안전하게 정리합니다.\n" +
                "사용 중인 파일은 자동으로 건너뜁니다."));

            _tempTargets = _tempCleaner.GetDefaultTargets();
            _tempList = new CheckedListBox
            {
                Location = new Point(15, 95),
                Size = new Size(560, 110),
                Font = new Font("Segoe UI", 9F),
                CheckOnClick = true
            };
            for (int i = 0; i < _tempTargets.Count; i++)
            {
                _tempList.Items.Add(_tempTargets[i].Name + "   [" + _tempTargets[i].Path + "]",
                    _tempTargets[i].Enabled);
            }

            _tempSizeLabel = new Label
            {
                Location = new Point(585, 95),
                Size = new Size(250, 50),
                Font = new Font("Segoe UI", 9F),
                Text = "[크기 계산] 버튼을 눌러\n선택한 항목 크기 확인"
            };

            var btnSize = MakeSecondaryButton("크기 계산", 585, 150, 120);
            btnSize.Click += async (s, e) =>
            {
                ApplyTempSelection();
                await RunSafe("크기 계산 중...", async t =>
                {
                    long total = 0;
                    foreach (var tg in _tempTargets)
                    {
                        if (!tg.Enabled) continue;
                        if (t.IsCancellationRequested) break;
                        var r = await _tempCleaner.ScanSizeAsync(tg, t);
                        total += r.BytesFreed;
                    }
                    long totalCopy = total;
                    Invoke(new Action(() =>
                    {
                        _tempSizeLabel.Text = "선택 항목 합계:\n" + TempCleaner.FormatSize(totalCopy);
                    }));
                });
            };

            var btnClean = MakeAccentButton("정리 실행", 15, 215, 180);
            btnClean.Click += async (s, e) =>
            {
                ApplyTempSelection();
                if (!_tempTargets.Exists(x => x.Enabled))
                {
                    MessageBox.Show("정리할 대상을 선택하세요.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var r = MessageBox.Show(
                    "선택한 임시 파일을 삭제합니다.\n계속하시겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                await RunSafe("임시 파일 정리 중...", async t =>
                {
                    var result = await _tempCleaner.CleanAsync(_tempTargets, t);
                    Invoke(new Action(() =>
                        MessageBox.Show(this,
                            string.Format("총 {0} 정리 완료\n파일 {1}개 삭제, {2}개 실패",
                                TempCleaner.FormatSize(result.BytesFreed),
                                result.FilesDeleted, result.FilesFailed),
                            "정리 완료", MessageBoxButtons.OK, MessageBoxIcon.Information)));
                });
            };

            pnlFeatureContainer.Controls.Add(_tempList);
            pnlFeatureContainer.Controls.Add(_tempSizeLabel);
            pnlFeatureContainer.Controls.Add(btnSize);
            pnlFeatureContainer.Controls.Add(btnClean);
        }

        private void ApplyTempSelection()
        {
            if (_tempList == null || _tempTargets == null) return;
            for (int i = 0; i < _tempTargets.Count && i < _tempList.Items.Count; i++)
            {
                _tempTargets[i].Enabled = _tempList.GetItemChecked(i);
            }
        }

        #endregion

        #region 8) Windows Update 재설정

        private void ShowWindowsUpdateResetPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("8. Windows Update 구성 요소 재설정"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "Windows Update 관련 서비스 중지 → 캐시 폴더 백업(이름 변경) → BITS 큐 정리 → 서비스 재시작.\n" +
                "Windows Update 오류(에러 코드 표시 등) 해결에 사용됩니다. 기존 캐시는 .old 폴더로 보존됩니다.",
                40, 60));

            var btnRun = MakeAccentButton("Windows Update 재설정 실행", 15, 130, 240);
            btnRun.Click += async (s, e) =>
            {
                var r = MessageBox.Show(
                    "Windows Update 서비스가 일시 중지되고 캐시 폴더가 재생성됩니다.\n진행 중인 업데이트가 있다면 중단됩니다.\n\n계속하시겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;

                await RunSafe("Windows Update 구성 요소 재설정 중...",
                    t => _wuReset.RunAsync(t));
            };

            pnlFeatureContainer.Controls.Add(btnRun);
        }

        #endregion

        #region 9) 시스템 정보

        private void ShowSystemInfoPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("9. 시스템 정보"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "OS / CPU / RAM / 디스크 / 네트워크 / 활성화 상태를 한 번에 조회합니다."));

            var txt = new TextBox
            {
                Location = new Point(15, 95),
                Size = new Size(820, 100),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            var btnRun = MakeAccentButton("시스템 정보 수집", 15, 205, 200);
            btnRun.Click += async (s, e) => await RunSafe("시스템 정보 수집 중...", async t =>
            {
                var report = await _systemInfo.CollectAsync(t);
                Invoke(new Action(() => { txt.Text = report.ToString(); }));
            });

            var btnCopy = MakeSecondaryButton("클립보드에 복사", 225, 205, 150);
            btnCopy.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txt.Text))
                {
                    try
                    {
                        Clipboard.SetText(txt.Text);
                        _logger.Success("시스템 정보를 클립보드에 복사했습니다.");
                    }
                    catch (Exception ex) { _logger.Error("복사 실패: " + ex.Message); }
                }
            };

            pnlFeatureContainer.Controls.Add(txt);
            pnlFeatureContainer.Controls.Add(btnRun);
            pnlFeatureContainer.Controls.Add(btnCopy);
        }

        #endregion

        #region 10) Hosts 파일 관리

        private TextBox _hostsBox;

        private void ShowHostsManagerPanel()
        {
            ClearFeaturePanel();

            pnlFeatureContainer.Controls.Add(MakeTitle("10. Hosts 파일 관리"));
            pnlFeatureContainer.Controls.Add(MakeDesc(
                "hosts 파일을 편집/백업/복원합니다. 저장 시 자동으로 백업 파일이 생성됩니다.\n" +
                "경로: " + _hostsManager.GetHostsPath()));

            _hostsBox = new TextBox
            {
                Location = new Point(15, 100),
                Size = new Size(820, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F),
                AcceptsReturn = true,
                AcceptsTab = true,
                WordWrap = false
            };

            var btnLoad = MakeSecondaryButton("불러오기", 15, 210, 110);
            var btnSave = MakeAccentButton("저장 (자동 백업)", 135, 210, 160);
            var btnBackup = MakeSecondaryButton("백업만 만들기", 305, 210, 130);
            var btnRestore = MakeSecondaryButton("백업 파일에서 복원", 445, 210, 160);
            var btnReset = MakeSecondaryButton("기본값으로 초기화", 615, 210, 160);
            btnReset.BackColor = Color.FromArgb(140, 30, 30);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;

            btnLoad.Click += async (s, e) => await RunSafe("hosts 읽는 중...", async t =>
            {
                string content = await _hostsManager.ReadAsync(t);
                if (content != null)
                    Invoke(new Action(() => _hostsBox.Text = content));
            });

            btnSave.Click += async (s, e) =>
            {
                var r = MessageBox.Show(
                    "현재 편집한 내용을 hosts 파일에 저장합니다.\n저장 전 자동으로 백업이 생성됩니다.\n\n계속하시겠습니까?",
                    "저장 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                await RunSafe("hosts 저장 중...",
                    t => _hostsManager.WriteAsync(_hostsBox.Text, t));
            };

            btnBackup.Click += async (s, e) => await RunSafe("hosts 백업 중...",
                t => _hostsManager.BackupAsync(t));

            btnRestore.Click += async (s, e) =>
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "hosts 백업 파일 (*.bak)|*.bak|모든 파일 (*.*)|*.*";
                    ofd.InitialDirectory = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "WindowsRecoveryTool", "HostsBackup");
                    if (ofd.ShowDialog(this) != DialogResult.OK) return;

                    var r = MessageBox.Show(
                        "선택한 백업으로 hosts 파일을 덮어씁니다.\n계속하시겠습니까?",
                        "복원 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (r != DialogResult.Yes) return;

                    string filePath = ofd.FileName;
                    await RunSafe("hosts 복원 중...",
                        t => _hostsManager.RestoreFromFileAsync(filePath, t));
                }
            };

            btnReset.Click += async (s, e) =>
            {
                var r = MessageBox.Show(
                    "hosts 파일을 Windows 기본값으로 되돌립니다.\n현재 내용은 자동 백업됩니다.\n\n계속하시겠습니까?",
                    "초기화 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;

                await RunSafe("hosts 초기화 중...", t => _hostsManager.ResetToDefaultAsync(t));
            };

            pnlFeatureContainer.Controls.Add(_hostsBox);
            pnlFeatureContainer.Controls.Add(btnLoad);
            pnlFeatureContainer.Controls.Add(btnSave);
            pnlFeatureContainer.Controls.Add(btnBackup);
            pnlFeatureContainer.Controls.Add(btnRestore);
            pnlFeatureContainer.Controls.Add(btnReset);
        }

        #endregion
    }
}
