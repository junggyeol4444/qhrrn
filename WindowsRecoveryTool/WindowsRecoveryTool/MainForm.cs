using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsRecoveryTool.Features;
using WindowsRecoveryTool.Helpers;

namespace WindowsRecoveryTool
{
    public partial class MainForm : Form
    {
        private readonly SystemFileRepair _systemFileRepair;
        private readonly DiskCheck _diskCheck;
        private readonly RegistryCleaner _registryCleaner;
        private readonly DriverBackup _driverBackup;
        private readonly RestorePoint _restorePoint;
        private bool _isBusy;

        public MainForm()
        {
            InitializeComponent();

            _systemFileRepair = new SystemFileRepair(AppendLog);
            _diskCheck = new DiskCheck(AppendLog);
            _registryCleaner = new RegistryCleaner(AppendLog);
            _driverBackup = new DriverBackup(AppendLog);
            _restorePoint = new RestorePoint(AppendLog);

            UpdateAdminStatus();
            ShowSystemFileRepairPanel();
            AppendLog("Windows Recovery Tool 시작됨");
            AppendLog("좌측 메뉴에서 실행할 기능을 선택하세요.");
        }

        private void UpdateAdminStatus()
        {
            bool isAdmin = Program.IsRunAsAdministrator();
            if (isAdmin)
            {
                lblAdminStatus.Text = "관리자 권한: ✓ 활성화";
                lblAdminStatus.ForeColor = Color.LightGreen;
            }
            else
            {
                lblAdminStatus.Text = "관리자 권한: ✗ 비활성화 (제한된 기능)";
                lblAdminStatus.ForeColor = Color.OrangeRed;
            }
        }

        public void AppendLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.BeginInvoke(new Action<string>(AppendLog), message);
                return;
            }

            string formatted = LogWriter.FormatTimestamp(message);
            txtLog.AppendText(formatted + Environment.NewLine);
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void SetBusy(bool busy, string statusText = "")
        {
            _isBusy = busy;
            if (lblStatus.InvokeRequired)
            {
                lblStatus.BeginInvoke(new Action(() => SetBusy(busy, statusText)));
                return;
            }

            progressBar.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            progressBar.MarqueeAnimationSpeed = busy ? 30 : 0;
            lblStatus.Text = busy ? statusText : "대기 중";

            btnFeatureSysFile.Enabled = !busy;
            btnFeatureDisk.Enabled = !busy;
            btnFeatureRegistry.Enabled = !busy;
            btnFeatureDriver.Enabled = !busy;
            btnFeatureRestore.Enabled = !busy;
        }

        private void ClearFeaturePanel()
        {
            pnlFeatureContainer.Controls.Clear();
        }

        #region 시스템 파일 복구 패널

        private void btnFeatureSysFile_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ShowSystemFileRepairPanel();
        }

        private void ShowSystemFileRepairPanel()
        {
            ClearFeaturePanel();

            var lblTitle = new Label
            {
                Text = "시스템 파일 복구 (SFC / DISM)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "Windows 시스템 파일의 손상을 검사하고 복구합니다.\n" +
                       "1. SFC: 시스템 파일 무결성 검사 (몇 분 소요)\n" +
                       "2. DISM: Windows 이미지 복구 (네트워크 필요, 수십 분 소요 가능)",
                Location = new Point(15, 40),
                Size = new Size(700, 60),
                Font = new Font("Segoe UI", 9F)
            };

            var btnRunSfc = new Button
            {
                Text = "SFC /SCANNOW 실행",
                Location = new Point(15, 110),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 9F)
            };
            btnRunSfc.Click += async (s, e) =>
            {
                SetBusy(true, "SFC 검사 실행 중...");
                try { await _systemFileRepair.RunSfcAsync(); }
                finally { SetBusy(false); }
            };

            var btnRunDism = new Button
            {
                Text = "DISM RestoreHealth 실행",
                Location = new Point(205, 110),
                Size = new Size(200, 35),
                Font = new Font("Segoe UI", 9F)
            };
            btnRunDism.Click += async (s, e) =>
            {
                SetBusy(true, "DISM 복구 실행 중...");
                try { await _systemFileRepair.RunDismAsync(); }
                finally { SetBusy(false); }
            };

            var btnRunBoth = new Button
            {
                Text = "SFC 후 DISM 자동 실행",
                Location = new Point(415, 110),
                Size = new Size(200, 35),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRunBoth.Click += async (s, e) =>
            {
                SetBusy(true, "SFC + DISM 실행 중...");
                try
                {
                    await _systemFileRepair.RunSfcAsync();
                    await _systemFileRepair.RunDismAsync();
                }
                finally { SetBusy(false); }
            };

            pnlFeatureContainer.Controls.Add(lblTitle);
            pnlFeatureContainer.Controls.Add(lblDesc);
            pnlFeatureContainer.Controls.Add(btnRunSfc);
            pnlFeatureContainer.Controls.Add(btnRunDism);
            pnlFeatureContainer.Controls.Add(btnRunBoth);
        }

        #endregion

        #region 디스크 오류 검사 패널

        private void btnFeatureDisk_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ShowDiskCheckPanel();
        }

        private void ShowDiskCheckPanel()
        {
            ClearFeaturePanel();

            var lblTitle = new Label
            {
                Text = "디스크 오류 검사 (chkdsk)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "선택한 드라이브의 파일 시스템 오류 및 불량 섹터를 검사합니다.\n" +
                       "시스템 드라이브(C:)는 재부팅 후 검사가 예약됩니다.",
                Location = new Point(15, 40),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 9F)
            };

            var lblDrive = new Label
            {
                Text = "드라이브:",
                Location = new Point(15, 95),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            var cmbDrive = new ComboBox
            {
                Location = new Point(80, 92),
                Size = new Size(80, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            foreach (var drv in DiskCheck.GetAvailableDrives())
            {
                cmbDrive.Items.Add(drv);
            }
            if (cmbDrive.Items.Count > 0) cmbDrive.SelectedIndex = 0;

            var chkFix = new CheckBox
            {
                Text = "오류 자동 수정 (/f)",
                Location = new Point(180, 93),
                AutoSize = true,
                Checked = true,
                Font = new Font("Segoe UI", 9F)
            };

            var chkRecover = new CheckBox
            {
                Text = "불량 섹터 복구 (/r)",
                Location = new Point(330, 93),
                AutoSize = true,
                Checked = false,
                Font = new Font("Segoe UI", 9F)
            };

            var btnRun = new Button
            {
                Text = "디스크 검사 실행",
                Location = new Point(15, 130),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRun.Click += async (s, e) =>
            {
                if (cmbDrive.SelectedItem == null)
                {
                    MessageBox.Show("드라이브를 선택하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string drive = cmbDrive.SelectedItem.ToString();
                if (drive.StartsWith("C", StringComparison.OrdinalIgnoreCase) && (chkFix.Checked || chkRecover.Checked))
                {
                    var result = MessageBox.Show(
                        "시스템 드라이브(C:)는 재부팅 후 검사됩니다.\n계속하시겠습니까?",
                        "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes) return;
                }

                SetBusy(true, "디스크 검사 실행 중...");
                try { await _diskCheck.RunChkdskAsync(drive, chkFix.Checked, chkRecover.Checked); }
                finally { SetBusy(false); }
            };

            pnlFeatureContainer.Controls.Add(lblTitle);
            pnlFeatureContainer.Controls.Add(lblDesc);
            pnlFeatureContainer.Controls.Add(lblDrive);
            pnlFeatureContainer.Controls.Add(cmbDrive);
            pnlFeatureContainer.Controls.Add(chkFix);
            pnlFeatureContainer.Controls.Add(chkRecover);
            pnlFeatureContainer.Controls.Add(btnRun);
        }

        #endregion

        #region 레지스트리 정리 패널

        private void btnFeatureRegistry_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ShowRegistryCleanerPanel();
        }

        private void ShowRegistryCleanerPanel()
        {
            ClearFeaturePanel();

            var lblTitle = new Label
            {
                Text = "레지스트리 정리",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "고아 키, 잘못된 경로 등 불필요한 레지스트리 항목을 검색합니다.\n" +
                       "[중요] 삭제 전 반드시 백업하세요!",
                Location = new Point(15, 40),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DarkRed
            };

            var lvEntries = new ListView
            {
                Location = new Point(15, 95),
                Size = new Size(720, 60),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                CheckBoxes = true,
                Font = new Font("Segoe UI", 8F)
            };
            lvEntries.Columns.Add("경로", 280);
            lvEntries.Columns.Add("값/이름", 150);
            lvEntries.Columns.Add("사유", 200);
            lvEntries.Columns.Add("Hive", 60);

            var btnScan = new Button
            {
                Text = "스캔",
                Location = new Point(15, 165),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 9F)
            };

            var btnBackup = new Button
            {
                Text = "레지스트리 백업",
                Location = new Point(125, 165),
                Size = new Size(140, 30),
                Font = new Font("Segoe UI", 9F)
            };

            var btnDelete = new Button
            {
                Text = "선택 항목 삭제",
                Location = new Point(275, 165),
                Size = new Size(140, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            btnScan.Click += async (s, e) =>
            {
                SetBusy(true, "레지스트리 스캔 중...");
                try
                {
                    var entries = await _registryCleaner.ScanAsync();
                    lvEntries.Items.Clear();
                    foreach (var entry in entries)
                    {
                        var item = new ListViewItem(entry.Path);
                        item.SubItems.Add(entry.ValueName + " = " + entry.ValueData);
                        item.SubItems.Add(entry.Reason);
                        item.SubItems.Add(entry.Hive);
                        item.Tag = entry;
                        lvEntries.Items.Add(item);
                    }
                    btnDelete.Enabled = entries.Count > 0;
                }
                finally { SetBusy(false); }
            };

            btnBackup.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "백업 파일을 저장할 폴더를 선택하세요.";
                    if (fbd.ShowDialog() != DialogResult.OK) return;

                    SetBusy(true, "레지스트리 백업 중...");
                    try
                    {
                        string backupFile = await _registryCleaner.BackupAsync(fbd.SelectedPath);
                        if (!string.IsNullOrEmpty(backupFile))
                        {
                            MessageBox.Show("백업 완료:\n" + backupFile, "백업 성공",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    finally { SetBusy(false); }
                }
            };

            btnDelete.Click += async (s, e) =>
            {
                var toDelete = new System.Collections.Generic.List<RegistryEntry>();
                foreach (ListViewItem item in lvEntries.CheckedItems)
                {
                    toDelete.Add((RegistryEntry)item.Tag);
                }

                if (toDelete.Count == 0)
                {
                    MessageBox.Show("삭제할 항목을 체크박스로 선택하세요.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var confirm = MessageBox.Show(
                    string.Format("선택된 {0}개 항목을 삭제합니다.\n계속하시겠습니까?\n\n(백업을 먼저 수행하는 것을 권장합니다)", toDelete.Count),
                    "삭제 확인",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                SetBusy(true, "레지스트리 항목 삭제 중...");
                try
                {
                    int deleted = await _registryCleaner.DeleteEntriesAsync(toDelete);
                    MessageBox.Show(string.Format("{0}개 항목이 삭제되었습니다.", deleted),
                        "삭제 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    foreach (ListViewItem item in lvEntries.CheckedItems)
                    {
                        lvEntries.Items.Remove(item);
                    }
                }
                finally { SetBusy(false); }
            };

            pnlFeatureContainer.Controls.Add(lblTitle);
            pnlFeatureContainer.Controls.Add(lblDesc);
            pnlFeatureContainer.Controls.Add(lvEntries);
            pnlFeatureContainer.Controls.Add(btnScan);
            pnlFeatureContainer.Controls.Add(btnBackup);
            pnlFeatureContainer.Controls.Add(btnDelete);
        }

        #endregion

        #region 드라이버 백업/복원 패널

        private void btnFeatureDriver_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ShowDriverPanel();
        }

        private void ShowDriverPanel()
        {
            ClearFeaturePanel();

            var lblTitle = new Label
            {
                Text = "드라이버 백업 / 복원",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "현재 시스템에 설치된 드라이버를 백업하거나, 백업된 드라이버를 복원합니다.",
                Location = new Point(15, 40),
                Size = new Size(700, 30),
                Font = new Font("Segoe UI", 9F)
            };

            var lvDrivers = new ListView
            {
                Location = new Point(15, 80),
                Size = new Size(720, 70),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 8F)
            };
            lvDrivers.Columns.Add("장치 이름", 250);
            lvDrivers.Columns.Add("버전", 100);
            lvDrivers.Columns.Add("제조사", 150);
            lvDrivers.Columns.Add("INF", 100);

            var btnList = new Button
            {
                Text = "드라이버 목록 새로고침",
                Location = new Point(15, 160),
                Size = new Size(180, 30),
                Font = new Font("Segoe UI", 9F)
            };

            var btnBackup = new Button
            {
                Text = "드라이버 백업",
                Location = new Point(205, 160),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var btnRestore = new Button
            {
                Text = "드라이버 복원",
                Location = new Point(365, 160),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnList.Click += async (s, e) =>
            {
                SetBusy(true, "드라이버 목록 조회 중...");
                try
                {
                    var drivers = await _driverBackup.GetInstalledDriversAsync();
                    lvDrivers.Items.Clear();
                    foreach (var d in drivers)
                    {
                        var item = new ListViewItem(d.DeviceName);
                        item.SubItems.Add(d.DriverVersion);
                        item.SubItems.Add(d.Manufacturer);
                        item.SubItems.Add(d.InfName);
                        lvDrivers.Items.Add(item);
                    }
                }
                finally { SetBusy(false); }
            };

            btnBackup.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "드라이버를 백업할 폴더를 선택하세요.";
                    if (fbd.ShowDialog() != DialogResult.OK) return;

                    SetBusy(true, "드라이버 백업 중...");
                    try
                    {
                        bool ok = await _driverBackup.BackupDriversAsync(fbd.SelectedPath);
                        if (ok)
                        {
                            MessageBox.Show("드라이버 백업이 완료되었습니다.\n폴더: " + fbd.SelectedPath,
                                "백업 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    finally { SetBusy(false); }
                }
            };

            btnRestore.Click += async (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "복원할 드라이버 백업 폴더를 선택하세요.";
                    if (fbd.ShowDialog() != DialogResult.OK) return;

                    var confirm = MessageBox.Show(
                        "선택한 폴더의 모든 드라이버를 복원합니다.\n계속하시겠습니까?",
                        "복원 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm != DialogResult.Yes) return;

                    SetBusy(true, "드라이버 복원 중...");
                    try
                    {
                        bool ok = await _driverBackup.RestoreDriversAsync(fbd.SelectedPath);
                        if (ok)
                        {
                            MessageBox.Show("드라이버 복원이 완료되었습니다.",
                                "복원 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    finally { SetBusy(false); }
                }
            };

            pnlFeatureContainer.Controls.Add(lblTitle);
            pnlFeatureContainer.Controls.Add(lblDesc);
            pnlFeatureContainer.Controls.Add(lvDrivers);
            pnlFeatureContainer.Controls.Add(btnList);
            pnlFeatureContainer.Controls.Add(btnBackup);
            pnlFeatureContainer.Controls.Add(btnRestore);
        }

        #endregion

        #region 복원 지점 생성 패널

        private void btnFeatureRestore_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ShowRestorePointPanel();
        }

        private void ShowRestorePointPanel()
        {
            ClearFeaturePanel();

            var lblTitle = new Label
            {
                Text = "시스템 복원 지점 생성",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(15, 10),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "현재 시스템 상태를 복원 지점으로 저장합니다.\n" +
                       "문제 발생 시 이 시점으로 시스템을 되돌릴 수 있습니다.",
                Location = new Point(15, 40),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 9F)
            };

            var lblName = new Label
            {
                Text = "복원 지점 이름:",
                Location = new Point(15, 95),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            var txtName = new TextBox
            {
                Location = new Point(125, 92),
                Size = new Size(400, 25),
                Text = "복원 지점 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Font = new Font("Segoe UI", 9F)
            };

            var btnCreate = new Button
            {
                Text = "복원 지점 생성",
                Location = new Point(15, 130),
                Size = new Size(180, 35),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCreate.Click += async (s, e) =>
            {
                SetBusy(true, "복원 지점 생성 중...");
                try
                {
                    bool ok = await _restorePoint.CreateRestorePointAsync(txtName.Text);
                    if (ok)
                    {
                        MessageBox.Show("복원 지점이 생성되었습니다.\n이름: " + txtName.Text,
                            "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "복원 지점 생성에 실패했습니다.\n\n다음을 확인하세요:\n" +
                            "- 시스템 보호가 활성화되어 있는지 확인\n" +
                            "- 24시간 내 다른 복원 지점이 생성되지 않았는지 확인",
                            "실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                finally { SetBusy(false); }
            };

            pnlFeatureContainer.Controls.Add(lblTitle);
            pnlFeatureContainer.Controls.Add(lblDesc);
            pnlFeatureContainer.Controls.Add(lblName);
            pnlFeatureContainer.Controls.Add(txtName);
            pnlFeatureContainer.Controls.Add(btnCreate);
        }

        #endregion

        #region 로그 버튼

        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLog.Text))
            {
                MessageBox.Show("저장할 로그가 없습니다.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string path = LogWriter.SaveLog(txtLog.Text);
                MessageBox.Show("로그가 저장되었습니다.\n\n" + path,
                    "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("로그 저장 실패: " + ex.Message, "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }

        #endregion
    }
}
