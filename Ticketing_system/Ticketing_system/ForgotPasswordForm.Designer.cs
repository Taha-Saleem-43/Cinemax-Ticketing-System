namespace Ticketing_system
{
    partial class ForgotPasswordForm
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
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblHelpCenter = new System.Windows.Forms.Label();
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblReturnLogin = new System.Windows.Forms.Label();
            this.btnSendResetLink = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelIcon = new System.Windows.Forms.Panel();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.panelCard.SuspendLayout();
            this.panelIcon.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblBrand.Location = new System.Drawing.Point(45, 32);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(125, 32);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "CINEPLEX";
            // 
            // lblHelpCenter
            // 
            this.lblHelpCenter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHelpCenter.AutoSize = true;
            this.lblHelpCenter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblHelpCenter.ForeColor = System.Drawing.Color.White;
            this.lblHelpCenter.Location = new System.Drawing.Point(1089, 35);
            this.lblHelpCenter.Name = "lblHelpCenter";
            this.lblHelpCenter.Size = new System.Drawing.Size(130, 30);
            this.lblHelpCenter.TabIndex = 1;
            this.lblHelpCenter.Text = "Help Center";
            // 
            // panelCard
            // 
            this.panelCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelCard.Controls.Add(this.lblReturnLogin);
            this.panelCard.Controls.Add(this.btnSendResetLink);
            this.panelCard.Controls.Add(this.txtEmail);
            this.panelCard.Controls.Add(this.lblEmail);
            this.panelCard.Controls.Add(this.lblDescription);
            this.panelCard.Controls.Add(this.lblTitle);
            this.panelCard.Controls.Add(this.panelIcon);
            this.panelCard.Location = new System.Drawing.Point(374, 90);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(540, 640);
            this.panelCard.TabIndex = 2;
            // 
            // lblReturnLogin
            // 
            this.lblReturnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblReturnLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblReturnLogin.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblReturnLogin.Location = new System.Drawing.Point(30, 555);
            this.lblReturnLogin.Name = "lblReturnLogin";
            this.lblReturnLogin.Size = new System.Drawing.Size(480, 35);
            this.lblReturnLogin.TabIndex = 6;
            this.lblReturnLogin.Text = "←   Return to Login";
            this.lblReturnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSendResetLink
            // 
            this.btnSendResetLink.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.btnSendResetLink.FlatAppearance.BorderSize = 0;
            this.btnSendResetLink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendResetLink.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSendResetLink.ForeColor = System.Drawing.Color.White;
            this.btnSendResetLink.Location = new System.Drawing.Point(60, 470);
            this.btnSendResetLink.Name = "btnSendResetLink";
            this.btnSendResetLink.Size = new System.Drawing.Size(420, 55);
            this.btnSendResetLink.TabIndex = 5;
            this.btnSendResetLink.Text = "SEND RESET LINK";
            this.btnSendResetLink.UseVisualStyleBackColor = false;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.Gray;
            this.txtEmail.Location = new System.Drawing.Point(60, 400);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(420, 37);
            this.txtEmail.TabIndex = 4;
            this.txtEmail.Text = "  ✉   name@example.com";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(60, 365);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(159, 30);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email Address";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDescription.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDescription.Location = new System.Drawing.Point(40, 240);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(460, 110);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Enter the email address associated with your CINEPLEX account to receive a reset " +
    "link.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 165);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 60);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "FORGOT PASSWORD?";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelIcon
            // 
            this.panelIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.panelIcon.Controls.Add(this.lblIcon);
            this.panelIcon.Location = new System.Drawing.Point(235, 60);
            this.panelIcon.Name = "panelIcon";
            this.panelIcon.Size = new System.Drawing.Size(70, 70);
            this.panelIcon.TabIndex = 0;
            // 
            // lblIcon
            // 
            this.lblIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblIcon.ForeColor = System.Drawing.Color.White;
            this.lblIcon.Location = new System.Drawing.Point(0, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(70, 70);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Text = "🔒";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFooter
            // 
            this.lblFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.Gray;
            this.lblFooter.Location = new System.Drawing.Point(0, 790);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(1289, 30);
            this.lblFooter.TabIndex = 3;
            this.lblFooter.Text = "© 2024 CINEPLEX ENTERTAINMENT LP. ALL RIGHTS RESERVED.";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ForgotPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1289, 830);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.panelCard);
            this.Controls.Add(this.lblHelpCenter);
            this.Controls.Add(this.lblBrand);
            this.MinimumSize = new System.Drawing.Size(820, 750);
            this.Name = "ForgotPasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "CINEPLEX - Forgot Password";
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.panelIcon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblHelpCenter;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Panel panelIcon;
        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSendResetLink;
        private System.Windows.Forms.Label lblReturnLogin;
        private System.Windows.Forms.Label lblFooter;
    }
}
