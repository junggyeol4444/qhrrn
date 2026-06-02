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
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAdminStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.btnFeatureSysFile = new System.Windows.Forms.Button();
            this.btnFeatureDisk = new System.Windows.Forms.Button();
            this.btnFeatureRegistry = new System.Windows.Forms.Button();
            this.btnFeatureDriver = new System.Windows.Forms.Button();
            this.btnFeatureRestore = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlFeatureContainer = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.pnlLogTop = new System.Windows.Forms.Panel();
            this.lblLog = new System.Windows.Forms.Label();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.splitter = new System.Windows.Forms.Splitter();
            this.pnlTop.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlLogTop.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblAdminStatus);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1000, 50);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Windows Recovery Tool";
            //
            // lblAdminStatus
            //
            this.lblAdminStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblAdminStatus.AutoSize = true;
            this.lblAdminStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdminStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblAdminStatus.Location = new System.Drawing.Point(800, 18);
            this.lblAdminStatus.Name = "lblAdminStatus";
            this.lblAdminStatus.Text = "관리자 권한: 확인 중...";
            //
            // pnlLeft
            //
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(60, 60, 63);
            this.pnlLeft.Controls.Add(this.btnFeatureSysFile);
            this.pnlLeft.Controls.Add(this.btnFeatureDisk);
            this.pnlLeft.Controls.Add(this.btnFeatureRegistry);
            this.pnlLeft.Controls.Add(this.btnFeatureDriver);
            this.pnlLeft.Controls.Add(this.btnFeatureRestore);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 50);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(220, 400);
            //
            // btnFeatureSysFile
            //
            this.btnFeatureSysFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFeatureSysFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeatureSysFile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeatureSysFile.ForeColor = System.Drawing.Color.White;
            this.btnFeatureSysFile.Height = 60;
            this.btnFeatureSysFile.Name = "btnFeatureSysFile";
            this.btnFeatureSysFile.Text = "1. 시스템 파일 복구";
            this.btnFeatureSysFile.UseVisualStyleBackColor = true;
            this.btnFeatureSysFile.Click += new System.EventHandler(this.btnFeatureSysFile_Click);
            //
            // btnFeatureDisk
            //
            this.btnFeatureDisk.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFeatureDisk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeatureDisk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeatureDisk.ForeColor = System.Drawing.Color.White;
            this.btnFeatureDisk.Height = 60;
            this.btnFeatureDisk.Name = "btnFeatureDisk";
            this.btnFeatureDisk.Text = "2. 디스크 오류 검사";
            this.btnFeatureDisk.UseVisualStyleBackColor = true;
            this.btnFeatureDisk.Click += new System.EventHandler(this.btnFeatureDisk_Click);
            //
            // btnFeatureRegistry
            //
            this.btnFeatureRegistry.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFeatureRegistry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeatureRegistry.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeatureRegistry.ForeColor = System.Drawing.Color.White;
            this.btnFeatureRegistry.Height = 60;
            this.btnFeatureRegistry.Name = "btnFeatureRegistry";
            this.btnFeatureRegistry.Text = "3. 레지스트리 정리";
            this.btnFeatureRegistry.UseVisualStyleBackColor = true;
            this.btnFeatureRegistry.Click += new System.EventHandler(this.btnFeatureRegistry_Click);
            //
            // btnFeatureDriver
            //
            this.btnFeatureDriver.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFeatureDriver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeatureDriver.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeatureDriver.ForeColor = System.Drawing.Color.White;
            this.btnFeatureDriver.Height = 60;
            this.btnFeatureDriver.Name = "btnFeatureDriver";
            this.btnFeatureDriver.Text = "4. 드라이버 백업/복원";
            this.btnFeatureDriver.UseVisualStyleBackColor = true;
            this.btnFeatureDriver.Click += new System.EventHandler(this.btnFeatureDriver_Click);
            //
            // btnFeatureRestore
            //
            this.btnFeatureRestore.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFeatureRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeatureRestore.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFeatureRestore.ForeColor = System.Drawing.Color.White;
            this.btnFeatureRestore.Height = 60;
            this.btnFeatureRestore.Name = "btnFeatureRestore";
            this.btnFeatureRestore.Text = "5. 복원 지점 생성";
            this.btnFeatureRestore.UseVisualStyleBackColor = true;
            this.btnFeatureRestore.Click += new System.EventHandler(this.btnFeatureRestore_Click);
            //
            // pnlRight
            //
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlFeatureContainer);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(220, 50);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(780, 200);
            //
            // pnlFeatureContainer
            //
            this.pnlFeatureContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFeatureContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlFeatureContainer.Name = "pnlFeatureContainer";
            this.pnlFeatureContainer.Size = new System.Drawing.Size(780, 200);
            this.pnlFeatureContainer.Padding = new System.Windows.Forms.Padding(10);
            //
            // splitter
            //
            this.splitter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter.Location = new System.Drawing.Point(220, 250);
            this.splitter.Name = "splitter";
            this.splitter.Size = new System.Drawing.Size(780, 5);
            //
            // pnlBottom
            //
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.pnlBottom.Controls.Add(this.txtLog);
            this.pnlBottom.Controls.Add(this.pnlLogTop);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 450);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1000, 250);
            //
            // pnlLogTop
            //
            this.pnlLogTop.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.pnlLogTop.Controls.Add(this.lblLog);
            this.pnlLogTop.Controls.Add(this.btnSaveLog);
            this.pnlLogTop.Controls.Add(this.btnClearLog);
            this.pnlLogTop.Controls.Add(this.lblStatus);
            this.pnlLogTop.Controls.Add(this.progressBar);
            this.pnlLogTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogTop.Location = new System.Drawing.Point(0, 0);
            this.pnlLogTop.Name = "pnlLogTop";
            this.pnlLogTop.Size = new System.Drawing.Size(1000, 35);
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
            // btnClearLog
            //
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClearLog.Location = new System.Drawing.Point(820, 6);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(80, 25);
            this.btnClearLog.Text = "로그 지우기";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            //
            // btnSaveLog
            //
            this.btnSaveLog.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnSaveLog.Location = new System.Drawing.Point(906, 6);
            this.btnSaveLog.Name = "btnSaveLog";
            this.btnSaveLog.Size = new System.Drawing.Size(80, 25);
            this.btnSaveLog.Text = "로그 저장";
            this.btnSaveLog.UseVisualStyleBackColor = true;
            this.btnSaveLog.Click += new System.EventHandler(this.btnSaveLog_Click);
            //
            // txtLog
            //
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.ForeColor = System.Drawing.Color.LightGreen;
            this.txtLog.Location = new System.Drawing.Point(0, 35);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1000, 215);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Windows Recovery Tool";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlLogTop.ResumeLayout(false);
            this.pnlLogTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAdminStatus;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Button btnFeatureSysFile;
        private System.Windows.Forms.Button btnFeatureDisk;
        private System.Windows.Forms.Button btnFeatureRegistry;
        private System.Windows.Forms.Button btnFeatureDriver;
        private System.Windows.Forms.Button btnFeatureRestore;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlFeatureContainer;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Panel pnlLogTop;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.Button btnSaveLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Splitter splitter;
    }
}
