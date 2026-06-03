namespace WindowsRecoveryTool
{
    partial class AboutForm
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

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.llSource = new System.Windows.Forms.LinkLabel();
            this.btnOk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Windows Recovery Tool";
            //
            // lblVersion
            //
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVersion.ForeColor = System.Drawing.Color.Gray;
            this.lblVersion.Location = new System.Drawing.Point(22, 55);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Text = "버전 1.0.0.0";
            //
            // lblDesc
            //
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDesc.Location = new System.Drawing.Point(22, 85);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(420, 40);
            this.lblDesc.Text = "윈도우 시스템 문제 발생 시 사용자가 쉽게 복구 작업을 수행할 수\n있도록 돕는 GUI 기반 도구입니다.";
            //
            // lblFeatures
            //
            this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFeatures.Location = new System.Drawing.Point(22, 135);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Size = new System.Drawing.Size(420, 200);
            this.lblFeatures.Text = "주요 기능:\r\n  · 시스템 파일 복구 (SFC / DISM)\r\n  · 디스크 오류 검사 (chkdsk)\r\n  · 레지스트리 정리 + 자동 백업\r\n  · 드라이버 백업 / 복원 (pnputil)\r\n  · 시스템 복원 지점 생성\r\n  · 네트워크 초기화 (Winsock/TCP/IP/DNS)\r\n  · 임시 파일 정리\r\n  · Windows Update 구성 요소 재설정\r\n  · 시스템 정보 / 활성화 상태 확인\r\n  · Hosts 파일 관리";
            //
            // llSource
            //
            this.llSource.AutoSize = true;
            this.llSource.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.llSource.Location = new System.Drawing.Point(22, 355);
            this.llSource.Name = "llSource";
            this.llSource.Text = "© 2026 Windows Recovery Tool";
            this.llSource.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llSource_LinkClicked);
            //
            // btnOk
            //
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(370, 350);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(80, 28);
            this.btnOk.Text = "확인";
            this.btnOk.UseVisualStyleBackColor = true;
            //
            // AboutForm
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 395);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.llSource);
            this.Controls.Add(this.lblFeatures);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "정보";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.LinkLabel llSource;
        private System.Windows.Forms.Button btnOk;
    }
}
