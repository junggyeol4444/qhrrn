namespace WindowsRecoveryTool
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing && _currentCts != null)
            {
                try { _currentCts.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSaveLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClearLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenLogFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAutoSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAdminStatus = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlFeatureContainer = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.pnlLogTop = new System.Windows.Forms.Panel();
            this.lblLog = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.splitter = new System.Windows.Forms.Splitter();
            this.menuStrip.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlLogTop.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuFile, this.menuTools, this.menuHelp });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1100, 24);
            //
            // menuFile
            //
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSaveLog, this.menuClearLog, this.menuOpenLogFolder, this.menuExit });
            this.menuFile.Name = "menuFile";
            this.menuFile.Text = "파일(&F)";
            //
            // menuSaveLog
            //
            this.menuSaveLog.Name = "menuSaveLog";
            this.menuSaveLog.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.menuSaveLog.Text = "로그 저장";
            this.menuSaveLog.Click += new System.EventHandler(this.menuSaveLog_Click);
            //
            // menuClearLog
            //
            this.menuClearLog.Name = "menuClearLog";
            this.menuClearLog.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L;
            this.menuClearLog.Text = "로그 지우기";
            this.menuClearLog.Click += new System.EventHandler(this.menuClearLog_Click);
            //
            // menuOpenLogFolder
            //
            this.menuOpenLogFolder.Name = "menuOpenLogFolder";
            this.menuOpenLogFolder.Text = "로그 폴더 열기";
            this.menuOpenLogFolder.Click += new System.EventHandler(this.menuOpenLogFolder_Click);
            //
            // menuExit
            //
            this.menuExit.Name = "menuExit";
            this.menuExit.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
            this.menuExit.Text = "종료";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            //
            // menuTools
            //
            this.menuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuAutoSave, this.menuOpenSettings });
            this.menuTools.Name = "menuTools";
            this.menuTools.Text = "도구(&T)";
            //
            // menuAutoSave
            //
            this.menuAutoSave.CheckOnClick = true;
            this.menuAutoSave.Name = "menuAutoSave";
            this.menuAutoSave.Text = "로그 자동 저장";
            this.menuAutoSave.Click += new System.EventHandler(this.menuAutoSave_Click);
            //
            // menuOpenSettings
            //
            this.menuOpenSettings.Name = "menuOpenSettings";
            this.menuOpenSettings.Text = "설정 폴더 열기";
            this.menuOpenSettings.Click += new System.EventHandler(this.menuOpenSettings_Click);
            //
            // menuHelp
            //
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuAbout });
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Text = "도움말(&H)";
            //
            // menuAbout
            //
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuAbout.Text = "정보";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(60, 60, 63);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblAdminStatus);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 24);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1100, 45);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Windows Recovery Tool";
            //
            // lblAdminStatus
            //
            this.lblAdminStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblAdminStatus.AutoSize = true;
            this.lblAdminStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdminStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblAdminStatus.Location = new System.Drawing.Point(900, 14);
            this.lblAdminStatus.Name = "lblAdminStatus";
            this.lblAdminStatus.Text = "관리자 권한: 확인 중...";
            //
            // pnlLeft
            //
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(50, 50, 53);
            this.pnlLeft.Controls.Add(this.flpMenu);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 69);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(220, 421);
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 0);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(5);
            this.flpMenu.Size = new System.Drawing.Size(220, 421);
            this.flpMenu.WrapContents = false;
            //
            // pnlRight
            //
            this.pnlRight.AutoScroll = true;
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlFeatureContainer);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(220, 69);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(880, 211);
            //
            // pnlFeatureContainer
            //
            this.pnlFeatureContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFeatureContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlFeatureContainer.Name = "pnlFeatureContainer";
            this.pnlFeatureContainer.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFeatureContainer.Size = new System.Drawing.Size(880, 211);
            //
            // splitter
            //
            this.splitter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter.Location = new System.Drawing.Point(220, 280);
            this.splitter.Name = "splitter";
            this.splitter.Size = new System.Drawing.Size(880, 5);
            //
            // pnlBottom
            //
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.pnlBottom.Controls.Add(this.rtbLog);
            this.pnlBottom.Controls.Add(this.pnlLogTop);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 285);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1100, 285);
            //
            // pnlLogTop
            //
            this.pnlLogTop.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.pnlLogTop.Controls.Add(this.lblLog);
            this.pnlLogTop.Controls.Add(this.progressBar);
            this.pnlLogTop.Controls.Add(this.lblStatus);
            this.pnlLogTop.Controls.Add(this.btnCancel);
            this.pnlLogTop.Controls.Add(this.btnClearLog);
            this.pnlLogTop.Controls.Add(this.btnSaveLog);
            this.pnlLogTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLogTop.Name = "pnlLogTop";
            this.pnlLogTop.Size = new System.Drawing.Size(1100, 35);
            //
            // lblLog
            //
            this.lblLog.AutoSize = true;
            this.lblLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLog.ForeColor = System.Drawing.Color.White;
            this.lblLog.Location = new System.Drawing.Point(10, 10);
            this.lblLog.Name = "lblLog";
            this.lblLog.Text = "실행 로그";
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(80, 8);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(200, 20);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.LightGray;
            this.lblStatus.Location = new System.Drawing.Point(290, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "대기 중";
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(140, 50, 50);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(820, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 25);
            this.btnCancel.Text = "작업 취소";
            this.btnCancel.Enabled = false;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnClearLog
            //
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClearLog.Location = new System.Drawing.Point(910, 5);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(80, 25);
            this.btnClearLog.Text = "로그 지우기";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.menuClearLog_Click);
            //
            // btnSaveLog
            //
            this.btnSaveLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnSaveLog.Location = new System.Drawing.Point(1000, 5);
            this.btnSaveLog.Name = "btnSaveLog";
            this.btnSaveLog.Size = new System.Drawing.Size(80, 25);
            this.btnSaveLog.Text = "로그 저장";
            this.btnSaveLog.UseVisualStyleBackColor = true;
            this.btnSaveLog.Click += new System.EventHandler(this.menuSaveLog_Click);
            //
            // rtbLog
            //
            this.rtbLog.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.rtbLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbLog.ForeColor = System.Drawing.Color.FromArgb(220, 220, 220);
            this.rtbLog.Location = new System.Drawing.Point(0, 35);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(1100, 250);
            this.rtbLog.WordWrap = false;
            this.rtbLog.DetectUrls = false;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Windows Recovery Tool";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlLogTop.ResumeLayout(false);
            this.pnlLogTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuSaveLog;
        private System.Windows.Forms.ToolStripMenuItem menuClearLog;
        private System.Windows.Forms.ToolStripMenuItem menuOpenLogFolder;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuAutoSave;
        private System.Windows.Forms.ToolStripMenuItem menuOpenSettings;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAdminStatus;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlFeatureContainer;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Panel pnlLogTop;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Button btnSaveLog;
        private System.Windows.Forms.Splitter splitter;
    }
}
