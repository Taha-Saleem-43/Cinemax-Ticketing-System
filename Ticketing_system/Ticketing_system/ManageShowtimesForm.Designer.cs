namespace Ticketing_system
{
    partial class ManageShowtimesForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelBrandStripe = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelForm = new System.Windows.Forms.Panel();
            this.panelFormTitleBar = new System.Windows.Forms.Panel();
            this.panelFormAccent = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.panelListHeader = new System.Windows.Forms.Panel();
            this.lblListCount = new System.Windows.Forms.Label();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.panelList = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.panelFooterDivider = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.panelFormTitleBar.SuspendLayout();
            this.panelListHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.panelHeader.Controls.Add(this.panelBrandStripe);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 88);
            this.panelHeader.TabIndex = 0;
            //
            // panelBrandStripe
            //
            this.panelBrandStripe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.panelBrandStripe.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelBrandStripe.Location = new System.Drawing.Point(0, 0);
            this.panelBrandStripe.Name = "panelBrandStripe";
            this.panelBrandStripe.Size = new System.Drawing.Size(6, 88);
            this.panelBrandStripe.TabIndex = 2;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Showtimes";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 53);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(220, 21);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Assign halls and timings to this movie.";
            //
            // panelForm
            //
            this.panelForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.panelForm.Controls.Add(this.panelFormTitleBar);
            this.panelForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelForm.Location = new System.Drawing.Point(0, 88);
            this.panelForm.Name = "panelForm";
            this.panelForm.Padding = new System.Windows.Forms.Padding(0);
            this.panelForm.Size = new System.Drawing.Size(1000, 260);
            this.panelForm.TabIndex = 1;
            //
            // panelFormTitleBar
            //
            this.panelFormTitleBar.Controls.Add(this.panelFormAccent);
            this.panelFormTitleBar.Controls.Add(this.lblFormTitle);
            this.panelFormTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFormTitleBar.Location = new System.Drawing.Point(0, 0);
            this.panelFormTitleBar.Name = "panelFormTitleBar";
            this.panelFormTitleBar.Size = new System.Drawing.Size(1000, 52);
            this.panelFormTitleBar.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(28, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(230, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "ADD A NEW SHOWTIME";
            //
            // panelFormAccent
            //
            this.panelFormAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panelFormAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFormAccent.Location = new System.Drawing.Point(0, 51);
            this.panelFormAccent.Name = "panelFormAccent";
            this.panelFormAccent.Size = new System.Drawing.Size(1000, 1);
            this.panelFormAccent.TabIndex = 1;
            //
            // panelListHeader
            //
            this.panelListHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.panelListHeader.Controls.Add(this.lblListCount);
            this.panelListHeader.Controls.Add(this.lblListTitle);
            this.panelListHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelListHeader.Location = new System.Drawing.Point(0, 348);
            this.panelListHeader.Name = "panelListHeader";
            this.panelListHeader.Size = new System.Drawing.Size(1000, 52);
            this.panelListHeader.TabIndex = 2;
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.White;
            this.lblListTitle.Location = new System.Drawing.Point(28, 14);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(215, 25);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "EXISTING SHOWTIMES";
            //
            // lblListCount
            //
            this.lblListCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblListCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblListCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.lblListCount.Location = new System.Drawing.Point(820, 18);
            this.lblListCount.Name = "lblListCount";
            this.lblListCount.Size = new System.Drawing.Size(150, 22);
            this.lblListCount.TabIndex = 1;
            this.lblListCount.Text = "0 showtimes";
            this.lblListCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // panelList
            //
            this.panelList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.panelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelList.Location = new System.Drawing.Point(0, 400);
            this.panelList.Name = "panelList";
            this.panelList.Padding = new System.Windows.Forms.Padding(28, 0, 28, 0);
            this.panelList.Size = new System.Drawing.Size(1000, 250);
            this.panelList.TabIndex = 3;
            //
            // panelFooter
            //
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.panelFooter.Controls.Add(this.panelFooterDivider);
            this.panelFooter.Controls.Add(this.btnClose);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 650);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1000, 70);
            this.panelFooter.TabIndex = 4;
            //
            // panelFooterDivider
            //
            this.panelFooterDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelFooterDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFooterDivider.Location = new System.Drawing.Point(0, 0);
            this.panelFooterDivider.Name = "panelFooterDivider";
            this.panelFooterDivider.Size = new System.Drawing.Size(1000, 1);
            this.panelFooterDivider.TabIndex = 1;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(836, 17);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(136, 38);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            //
            // ManageShowtimesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.panelList);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelListHeader);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 720);
            this.Name = "ManageShowtimesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "CINEPLEX - Manage Showtimes";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelFormTitleBar.ResumeLayout(false);
            this.panelFormTitleBar.PerformLayout();
            this.panelListHeader.ResumeLayout(false);
            this.panelListHeader.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelBrandStripe;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelFormTitleBar;
        private System.Windows.Forms.Panel panelFormAccent;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Panel panelListHeader;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.Label lblListCount;
        private System.Windows.Forms.Panel panelList;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel panelFooterDivider;
        private System.Windows.Forms.Button btnClose;
    }
}
