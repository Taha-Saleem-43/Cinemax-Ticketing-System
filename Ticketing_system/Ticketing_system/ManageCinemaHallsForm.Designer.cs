namespace Ticketing_system
{
    partial class ManageCinemaHallsForm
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelSidebarDivider = new System.Windows.Forms.Panel();
            this.panelUserSection = new System.Windows.Forms.Panel();
            this.lblUserDept = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.panelUserAvatar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnMovieManager = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblSidebarBrand = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelStatUtilization = new System.Windows.Forms.Panel();
            this.panelStatUtilInner = new System.Windows.Forms.Panel();
            this.lblStatUtilSub = new System.Windows.Forms.Label();
            this.lblStatUtilValue = new System.Windows.Forms.Label();
            this.lblStatUtilTitle = new System.Windows.Forms.Label();
            this.panelStatVip = new System.Windows.Forms.Panel();
            this.panelStatVipInner = new System.Windows.Forms.Panel();
            this.lblStatVipSub = new System.Windows.Forms.Label();
            this.lblStatVipValue = new System.Windows.Forms.Label();
            this.lblStatVipTitle = new System.Windows.Forms.Label();
            this.panelStatCapacity = new System.Windows.Forms.Panel();
            this.panelStatCapacityInner = new System.Windows.Forms.Panel();
            this.lblStatCapSub = new System.Windows.Forms.Label();
            this.lblStatCapValue = new System.Windows.Forms.Label();
            this.lblStatCapTitle = new System.Windows.Forms.Label();
            this.panelConfig = new System.Windows.Forms.Panel();
            this.panelSeatPreview = new System.Windows.Forms.Panel();
            this.lblLegendBlocked = new System.Windows.Forms.Label();
            this.lblLegendAvailable = new System.Windows.Forms.Label();
            this.lblLegendVip = new System.Windows.Forms.Label();
            this.lblSeatGrid = new System.Windows.Forms.Label();
            this.lblSeatGridVip = new System.Windows.Forms.Label();
            this.lblScreenLine = new System.Windows.Forms.Label();
            this.lblScreenDirection = new System.Windows.Forms.Label();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.btnDeleteHall = new System.Windows.Forms.Button();
            this.btnSaveCinemaHall = new System.Windows.Forms.Button();
            this.lblVipFormat = new System.Windows.Forms.Label();
            this.txtVipRows = new System.Windows.Forms.TextBox();
            this.lblVipRowsDef = new System.Windows.Forms.Label();
            this.txtSeatsPerRow = new System.Windows.Forms.TextBox();
            this.lblSeatsPerRow = new System.Windows.Forms.Label();
            this.txtNumRows = new System.Windows.Forms.TextBox();
            this.lblNumRows = new System.Windows.Forms.Label();
            this.txtHallName = new System.Windows.Forms.TextBox();
            this.lblHallName = new System.Windows.Forms.Label();
            this.panelConfigDivider = new System.Windows.Forms.Panel();
            this.lblConfigTitle = new System.Windows.Forms.Label();
            this.flowHallsList = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNoHalls = new System.Windows.Forms.Label();
            this.lblExistingHalls = new System.Windows.Forms.Label();
            this.btnAddNewMovie = new System.Windows.Forms.Button();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            this.panelUserSection.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelStatUtilization.SuspendLayout();
            this.panelStatUtilInner.SuspendLayout();
            this.panelStatVip.SuspendLayout();
            this.panelStatVipInner.SuspendLayout();
            this.panelStatCapacity.SuspendLayout();
            this.panelStatCapacityInner.SuspendLayout();
            this.panelConfig.SuspendLayout();
            this.panelSeatPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.panelSidebar.Controls.Add(this.panelSidebarDivider);
            this.panelSidebar.Controls.Add(this.panelUserSection);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnSettings);
            this.panelSidebar.Controls.Add(this.btnMovieManager);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.lblSidebarBrand);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 720);
            this.panelSidebar.TabIndex = 0;
            // 
            // panelSidebarDivider
            // 
            this.panelSidebarDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSidebarDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panelSidebarDivider.Location = new System.Drawing.Point(20, 545);
            this.panelSidebarDivider.Name = "panelSidebarDivider";
            this.panelSidebarDivider.Size = new System.Drawing.Size(180, 1);
            this.panelSidebarDivider.TabIndex = 9;
            // 
            // panelUserSection
            // 
            this.panelUserSection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelUserSection.Controls.Add(this.lblUserDept);
            this.panelUserSection.Controls.Add(this.lblUserName);
            this.panelUserSection.Controls.Add(this.panelUserAvatar);
            this.panelUserSection.Location = new System.Drawing.Point(15, 655);
            this.panelUserSection.Name = "panelUserSection";
            this.panelUserSection.Size = new System.Drawing.Size(195, 55);
            this.panelUserSection.TabIndex = 8;
            // 
            // lblUserDept
            // 
            this.lblUserDept.AutoSize = true;
            this.lblUserDept.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUserDept.ForeColor = System.Drawing.Color.Gray;
            this.lblUserDept.Location = new System.Drawing.Point(55, 30);
            this.lblUserDept.Name = "lblUserDept";
            this.lblUserDept.Size = new System.Drawing.Size(179, 21);
            this.lblUserDept.TabIndex = 2;
            this.lblUserDept.Text = "CINEMA MANAGEMENT";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(55, 10);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(136, 25);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Cinema Admin";
            // 
            // panelUserAvatar
            // 
            this.panelUserAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.panelUserAvatar.Location = new System.Drawing.Point(5, 8);
            this.panelUserAvatar.Name = "panelUserAvatar";
            this.panelUserAvatar.Size = new System.Drawing.Size(40, 40);
            this.panelUserAvatar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnLogout.Location = new System.Drawing.Point(15, 610);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(190, 38);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "⎋    Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSettings.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSettings.Location = new System.Drawing.Point(15, 565);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(190, 38);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "⚙    Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = true;
            // 
            // btnMovieManager
            // 
            this.btnMovieManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.btnMovieManager.FlatAppearance.BorderSize = 0;
            this.btnMovieManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMovieManager.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMovieManager.ForeColor = System.Drawing.Color.White;
            this.btnMovieManager.Location = new System.Drawing.Point(15, 158);
            this.btnMovieManager.Name = "btnMovieManager";
            this.btnMovieManager.Size = new System.Drawing.Size(190, 40);
            this.btnMovieManager.TabIndex = 3;
            this.btnMovieManager.Text = "🎬    Movie Manager";
            this.btnMovieManager.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMovieManager.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(15, 111);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(190, 40);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "⬛    Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // lblSidebarBrand
            // 
            this.lblSidebarBrand.AutoSize = true;
            this.lblSidebarBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSidebarBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblSidebarBrand.Location = new System.Drawing.Point(22, 40);
            this.lblSidebarBrand.Name = "lblSidebarBrand";
            this.lblSidebarBrand.Size = new System.Drawing.Size(253, 36);
            this.lblSidebarBrand.TabIndex = 0;
            this.lblSidebarBrand.Text = "🎬 ADMIN PORTAL";
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.panelMain.Controls.Add(this.panelStatUtilization);
            this.panelMain.Controls.Add(this.panelStatVip);
            this.panelMain.Controls.Add(this.panelStatCapacity);
            this.panelMain.Controls.Add(this.panelConfig);
            this.panelMain.Controls.Add(this.flowHallsList);
            this.panelMain.Controls.Add(this.lblNoHalls);
            this.panelMain.Controls.Add(this.lblExistingHalls);
            this.panelMain.Controls.Add(this.btnAddNewMovie);
            this.panelMain.Controls.Add(this.lblPageTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(220, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1192, 720);
            this.panelMain.TabIndex = 1;
            // 
            // panelStatUtilization
            // 
            this.panelStatUtilization.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelStatUtilization.BackColor = System.Drawing.Color.LimeGreen;
            this.panelStatUtilization.Controls.Add(this.panelStatUtilInner);
            this.panelStatUtilization.Location = new System.Drawing.Point(801, 575);
            this.panelStatUtilization.Name = "panelStatUtilization";
            this.panelStatUtilization.Padding = new System.Windows.Forms.Padding(2);
            this.panelStatUtilization.Size = new System.Drawing.Size(234, 128);
            this.panelStatUtilization.TabIndex = 9;
            // 
            // panelStatUtilInner
            // 
            this.panelStatUtilInner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelStatUtilInner.Controls.Add(this.lblStatUtilSub);
            this.panelStatUtilInner.Controls.Add(this.lblStatUtilValue);
            this.panelStatUtilInner.Controls.Add(this.lblStatUtilTitle);
            this.panelStatUtilInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStatUtilInner.Location = new System.Drawing.Point(2, 2);
            this.panelStatUtilInner.Name = "panelStatUtilInner";
            this.panelStatUtilInner.Size = new System.Drawing.Size(230, 124);
            this.panelStatUtilInner.TabIndex = 0;
            // 
            // lblStatUtilSub
            // 
            this.lblStatUtilSub.AutoSize = true;
            this.lblStatUtilSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatUtilSub.ForeColor = System.Drawing.Color.White;
            this.lblStatUtilSub.Location = new System.Drawing.Point(18, 45);
            this.lblStatUtilSub.Name = "lblStatUtilSub";
            this.lblStatUtilSub.Size = new System.Drawing.Size(165, 30);
            this.lblStatUtilSub.TabIndex = 2;
            this.lblStatUtilSub.Text = "82.4% WEEKLY";
            // 
            // lblStatUtilValue
            // 
            this.lblStatUtilValue.AutoSize = true;
            this.lblStatUtilValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatUtilValue.ForeColor = System.Drawing.Color.White;
            this.lblStatUtilValue.Location = new System.Drawing.Point(18, 70);
            this.lblStatUtilValue.Name = "lblStatUtilValue";
            this.lblStatUtilValue.Size = new System.Drawing.Size(58, 30);
            this.lblStatUtilValue.TabIndex = 1;
            this.lblStatUtilValue.Text = "AVG";
            // 
            // lblStatUtilTitle
            // 
            this.lblStatUtilTitle.AutoSize = true;
            this.lblStatUtilTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatUtilTitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStatUtilTitle.Location = new System.Drawing.Point(18, 18);
            this.lblStatUtilTitle.Name = "lblStatUtilTitle";
            this.lblStatUtilTitle.Size = new System.Drawing.Size(90, 25);
            this.lblStatUtilTitle.TabIndex = 0;
            this.lblStatUtilTitle.Text = "Utilization";
            // 
            // panelStatVip
            // 
            this.panelStatVip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelStatVip.BackColor = System.Drawing.Color.Goldenrod;
            this.panelStatVip.Controls.Add(this.panelStatVipInner);
            this.panelStatVip.Location = new System.Drawing.Point(561, 575);
            this.panelStatVip.Name = "panelStatVip";
            this.panelStatVip.Padding = new System.Windows.Forms.Padding(2);
            this.panelStatVip.Size = new System.Drawing.Size(234, 126);
            this.panelStatVip.TabIndex = 8;
            // 
            // panelStatVipInner
            // 
            this.panelStatVipInner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelStatVipInner.Controls.Add(this.lblStatVipSub);
            this.panelStatVipInner.Controls.Add(this.lblStatVipValue);
            this.panelStatVipInner.Controls.Add(this.lblStatVipTitle);
            this.panelStatVipInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStatVipInner.Location = new System.Drawing.Point(2, 2);
            this.panelStatVipInner.Name = "panelStatVipInner";
            this.panelStatVipInner.Size = new System.Drawing.Size(230, 122);
            this.panelStatVipInner.TabIndex = 0;
            // 
            // lblStatVipSub
            // 
            this.lblStatVipSub.AutoSize = true;
            this.lblStatVipSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatVipSub.ForeColor = System.Drawing.Color.White;
            this.lblStatVipSub.Location = new System.Drawing.Point(6, 43);
            this.lblStatVipSub.Name = "lblStatVipSub";
            this.lblStatVipSub.Size = new System.Drawing.Size(217, 30);
            this.lblStatVipSub.TabIndex = 2;
            this.lblStatVipSub.Text = "15% HIGH MARGIN";
            // 
            // lblStatVipValue
            // 
            this.lblStatVipValue.AutoSize = true;
            this.lblStatVipValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatVipValue.ForeColor = System.Drawing.Color.White;
            this.lblStatVipValue.Location = new System.Drawing.Point(18, 70);
            this.lblStatVipValue.Name = "lblStatVipValue";
            this.lblStatVipValue.Size = new System.Drawing.Size(0, 30);
            this.lblStatVipValue.TabIndex = 1;
            // 
            // lblStatVipTitle
            // 
            this.lblStatVipTitle.AutoSize = true;
            this.lblStatVipTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatVipTitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStatVipTitle.Location = new System.Drawing.Point(18, 18);
            this.lblStatVipTitle.Name = "lblStatVipTitle";
            this.lblStatVipTitle.Size = new System.Drawing.Size(84, 25);
            this.lblStatVipTitle.TabIndex = 0;
            this.lblStatVipTitle.Text = "VIP Ratio";
            // 
            // panelStatCapacity
            // 
            this.panelStatCapacity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panelStatCapacity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.panelStatCapacity.Controls.Add(this.panelStatCapacityInner);
            this.panelStatCapacity.Location = new System.Drawing.Point(287, 575);
            this.panelStatCapacity.Name = "panelStatCapacity";
            this.panelStatCapacity.Padding = new System.Windows.Forms.Padding(2);
            this.panelStatCapacity.Size = new System.Drawing.Size(268, 128);
            this.panelStatCapacity.TabIndex = 7;
            // 
            // panelStatCapacityInner
            // 
            this.panelStatCapacityInner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelStatCapacityInner.Controls.Add(this.lblStatCapSub);
            this.panelStatCapacityInner.Controls.Add(this.lblStatCapValue);
            this.panelStatCapacityInner.Controls.Add(this.lblStatCapTitle);
            this.panelStatCapacityInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStatCapacityInner.Location = new System.Drawing.Point(2, 2);
            this.panelStatCapacityInner.Name = "panelStatCapacityInner";
            this.panelStatCapacityInner.Size = new System.Drawing.Size(264, 124);
            this.panelStatCapacityInner.TabIndex = 0;
            // 
            // lblStatCapSub
            // 
            this.lblStatCapSub.AutoSize = true;
            this.lblStatCapSub.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatCapSub.ForeColor = System.Drawing.Color.White;
            this.lblStatCapSub.Location = new System.Drawing.Point(19, 45);
            this.lblStatCapSub.Name = "lblStatCapSub";
            this.lblStatCapSub.Size = new System.Drawing.Size(202, 30);
            this.lblStatCapSub.TabIndex = 2;
            this.lblStatCapSub.Text = "240 ACTIVE SEATS";
            // 
            // lblStatCapValue
            // 
            this.lblStatCapValue.AutoSize = true;
            this.lblStatCapValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatCapValue.ForeColor = System.Drawing.Color.White;
            this.lblStatCapValue.Location = new System.Drawing.Point(18, 70);
            this.lblStatCapValue.Name = "lblStatCapValue";
            this.lblStatCapValue.Size = new System.Drawing.Size(0, 30);
            this.lblStatCapValue.TabIndex = 1;
            // 
            // lblStatCapTitle
            // 
            this.lblStatCapTitle.AutoSize = true;
            this.lblStatCapTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatCapTitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStatCapTitle.Location = new System.Drawing.Point(21, 18);
            this.lblStatCapTitle.Name = "lblStatCapTitle";
            this.lblStatCapTitle.Size = new System.Drawing.Size(121, 25);
            this.lblStatCapTitle.TabIndex = 0;
            this.lblStatCapTitle.Text = "Total Capacity";
            // 
            // panelConfig
            // 
            this.panelConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.panelConfig.Controls.Add(this.panelSeatPreview);
            this.panelConfig.Controls.Add(this.btnCancelEdit);
            this.panelConfig.Controls.Add(this.btnDeleteHall);
            this.panelConfig.Controls.Add(this.btnSaveCinemaHall);
            this.panelConfig.Controls.Add(this.lblVipFormat);
            this.panelConfig.Controls.Add(this.txtVipRows);
            this.panelConfig.Controls.Add(this.lblVipRowsDef);
            this.panelConfig.Controls.Add(this.txtSeatsPerRow);
            this.panelConfig.Controls.Add(this.lblSeatsPerRow);
            this.panelConfig.Controls.Add(this.txtNumRows);
            this.panelConfig.Controls.Add(this.lblNumRows);
            this.panelConfig.Controls.Add(this.txtHallName);
            this.panelConfig.Controls.Add(this.lblHallName);
            this.panelConfig.Controls.Add(this.panelConfigDivider);
            this.panelConfig.Controls.Add(this.lblConfigTitle);
            this.panelConfig.Location = new System.Drawing.Point(330, 95);
            this.panelConfig.Name = "panelConfig";
            this.panelConfig.Size = new System.Drawing.Size(859, 460);
            this.panelConfig.TabIndex = 6;
            // 
            // panelSeatPreview
            // 
            this.panelSeatPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSeatPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
            this.panelSeatPreview.Controls.Add(this.lblLegendBlocked);
            this.panelSeatPreview.Controls.Add(this.lblLegendAvailable);
            this.panelSeatPreview.Controls.Add(this.lblLegendVip);
            this.panelSeatPreview.Controls.Add(this.lblSeatGrid);
            this.panelSeatPreview.Controls.Add(this.lblSeatGridVip);
            this.panelSeatPreview.Controls.Add(this.lblScreenLine);
            this.panelSeatPreview.Controls.Add(this.lblScreenDirection);
            this.panelSeatPreview.Location = new System.Drawing.Point(395, 22);
            this.panelSeatPreview.Name = "panelSeatPreview";
            this.panelSeatPreview.Size = new System.Drawing.Size(477, 435);
            this.panelSeatPreview.TabIndex = 11;
            // 
            // lblLegendBlocked
            // 
            this.lblLegendBlocked.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegendBlocked.AutoSize = true;
            this.lblLegendBlocked.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLegendBlocked.ForeColor = System.Drawing.Color.Gray;
            this.lblLegendBlocked.Location = new System.Drawing.Point(200, 405);
            this.lblLegendBlocked.Name = "lblLegendBlocked";
            this.lblLegendBlocked.Size = new System.Drawing.Size(98, 21);
            this.lblLegendBlocked.TabIndex = 5;
            this.lblLegendBlocked.Text = "■  BLOCKED";
            // 
            // lblLegendAvailable
            // 
            this.lblLegendAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegendAvailable.AutoSize = true;
            this.lblLegendAvailable.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLegendAvailable.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblLegendAvailable.Location = new System.Drawing.Point(95, 405);
            this.lblLegendAvailable.Name = "lblLegendAvailable";
            this.lblLegendAvailable.Size = new System.Drawing.Size(107, 21);
            this.lblLegendAvailable.TabIndex = 4;
            this.lblLegendAvailable.Text = "■  AVAILABLE";
            // 
            // lblLegendVip
            // 
            this.lblLegendVip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegendVip.AutoSize = true;
            this.lblLegendVip.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLegendVip.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblLegendVip.Location = new System.Drawing.Point(25, 405);
            this.lblLegendVip.Name = "lblLegendVip";
            this.lblLegendVip.Size = new System.Drawing.Size(55, 21);
            this.lblLegendVip.TabIndex = 3;
            this.lblLegendVip.Text = "■  VIP";
            // 
            // lblSeatGrid
            // 
            this.lblSeatGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeatGrid.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblSeatGrid.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblSeatGrid.Location = new System.Drawing.Point(17, 154);
            this.lblSeatGrid.Name = "lblSeatGrid";
            this.lblSeatGrid.Size = new System.Drawing.Size(438, 243);
            this.lblSeatGrid.TabIndex = 2;
            this.lblSeatGrid.Text = "▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢\r\n▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢\r\n▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢\r\n▢ ▢ ▢ " +
    "▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢\r\n▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢ ▢";
            this.lblSeatGrid.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblSeatGridVip
            // 
            this.lblSeatGridVip.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSeatGridVip.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblSeatGridVip.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblSeatGridVip.Location = new System.Drawing.Point(10, 80);
            this.lblSeatGridVip.Name = "lblSeatGridVip";
            this.lblSeatGridVip.Size = new System.Drawing.Size(457, 70);
            this.lblSeatGridVip.TabIndex = 6;
            this.lblSeatGridVip.Text = "■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■\r\n■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■";
            this.lblSeatGridVip.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblScreenLine
            // 
            this.lblScreenLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScreenLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblScreenLine.Location = new System.Drawing.Point(45, 62);
            this.lblScreenLine.Name = "lblScreenLine";
            this.lblScreenLine.Size = new System.Drawing.Size(387, 3);
            this.lblScreenLine.TabIndex = 1;
            // 
            // lblScreenDirection
            // 
            this.lblScreenDirection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScreenDirection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScreenDirection.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblScreenDirection.Location = new System.Drawing.Point(10, 30);
            this.lblScreenDirection.Name = "lblScreenDirection";
            this.lblScreenDirection.Size = new System.Drawing.Size(457, 20);
            this.lblScreenDirection.TabIndex = 0;
            this.lblScreenDirection.Text = "SCREEN DIRECTION";
            this.lblScreenDirection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnCancelEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnCancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelEdit.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnCancelEdit.Location = new System.Drawing.Point(205, 400);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(170, 36);
            this.btnCancelEdit.TabIndex = 12;
            this.btnCancelEdit.Text = "CANCEL";
            this.btnCancelEdit.UseVisualStyleBackColor = false;
            this.btnCancelEdit.Visible = false;
            // 
            // btnDeleteHall
            // 
            this.btnDeleteHall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(18)))), ((int)(((byte)(20)))));
            this.btnDeleteHall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.btnDeleteHall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteHall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteHall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(100)))), ((int)(((byte)(110)))));
            this.btnDeleteHall.Location = new System.Drawing.Point(20, 400);
            this.btnDeleteHall.Name = "btnDeleteHall";
            this.btnDeleteHall.Size = new System.Drawing.Size(170, 36);
            this.btnDeleteHall.TabIndex = 11;
            this.btnDeleteHall.Text = "🗑  DELETE HALL";
            this.btnDeleteHall.UseVisualStyleBackColor = false;
            this.btnDeleteHall.Visible = false;
            // 
            // btnSaveCinemaHall
            // 
            this.btnSaveCinemaHall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.btnSaveCinemaHall.FlatAppearance.BorderSize = 0;
            this.btnSaveCinemaHall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCinemaHall.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSaveCinemaHall.ForeColor = System.Drawing.Color.White;
            this.btnSaveCinemaHall.Location = new System.Drawing.Point(20, 338);
            this.btnSaveCinemaHall.Name = "btnSaveCinemaHall";
            this.btnSaveCinemaHall.Size = new System.Drawing.Size(355, 55);
            this.btnSaveCinemaHall.TabIndex = 10;
            this.btnSaveCinemaHall.Text = "SAVE CINEMA HALL";
            this.btnSaveCinemaHall.UseVisualStyleBackColor = false;
            // 
            // lblVipFormat
            // 
            this.lblVipFormat.AutoSize = true;
            this.lblVipFormat.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblVipFormat.ForeColor = System.Drawing.Color.Gray;
            this.lblVipFormat.Location = new System.Drawing.Point(20, 298);
            this.lblVipFormat.Name = "lblVipFormat";
            this.lblVipFormat.Size = new System.Drawing.Size(348, 21);
            this.lblVipFormat.TabIndex = 9;
            this.lblVipFormat.Text = "Format: \'First N rows\', \'Last N rows\', or \'Row A-D\'";
            // 
            // txtVipRows
            // 
            this.txtVipRows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtVipRows.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVipRows.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtVipRows.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtVipRows.Location = new System.Drawing.Point(20, 263);
            this.txtVipRows.Name = "txtVipRows";
            this.txtVipRows.Size = new System.Drawing.Size(355, 34);
            this.txtVipRows.TabIndex = 8;
            // 
            // lblVipRowsDef
            // 
            this.lblVipRowsDef.AutoSize = true;
            this.lblVipRowsDef.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVipRowsDef.ForeColor = System.Drawing.Color.White;
            this.lblVipRowsDef.Location = new System.Drawing.Point(20, 240);
            this.lblVipRowsDef.Name = "lblVipRowsDef";
            this.lblVipRowsDef.Size = new System.Drawing.Size(181, 25);
            this.lblVipRowsDef.TabIndex = 7;
            this.lblVipRowsDef.Text = "VIP Rows Definition";
            // 
            // txtSeatsPerRow
            // 
            this.txtSeatsPerRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtSeatsPerRow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSeatsPerRow.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSeatsPerRow.ForeColor = System.Drawing.Color.White;
            this.txtSeatsPerRow.Location = new System.Drawing.Point(210, 183);
            this.txtSeatsPerRow.Name = "txtSeatsPerRow";
            this.txtSeatsPerRow.Size = new System.Drawing.Size(165, 34);
            this.txtSeatsPerRow.TabIndex = 6;
            this.txtSeatsPerRow.Text = "12";
            // 
            // lblSeatsPerRow
            // 
            this.lblSeatsPerRow.AutoSize = true;
            this.lblSeatsPerRow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSeatsPerRow.ForeColor = System.Drawing.Color.White;
            this.lblSeatsPerRow.Location = new System.Drawing.Point(210, 160);
            this.lblSeatsPerRow.Name = "lblSeatsPerRow";
            this.lblSeatsPerRow.Size = new System.Drawing.Size(132, 25);
            this.lblSeatsPerRow.TabIndex = 5;
            this.lblSeatsPerRow.Text = "Seats per Row";
            // 
            // txtNumRows
            // 
            this.txtNumRows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtNumRows.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumRows.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumRows.ForeColor = System.Drawing.Color.White;
            this.txtNumRows.Location = new System.Drawing.Point(20, 183);
            this.txtNumRows.Name = "txtNumRows";
            this.txtNumRows.Size = new System.Drawing.Size(165, 34);
            this.txtNumRows.TabIndex = 4;
            this.txtNumRows.Text = "10";
            // 
            // lblNumRows
            // 
            this.lblNumRows.AutoSize = true;
            this.lblNumRows.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNumRows.ForeColor = System.Drawing.Color.White;
            this.lblNumRows.Location = new System.Drawing.Point(20, 160);
            this.lblNumRows.Name = "lblNumRows";
            this.lblNumRows.Size = new System.Drawing.Size(154, 25);
            this.lblNumRows.TabIndex = 3;
            this.lblNumRows.Text = "Number of Rows";
            // 
            // txtHallName
            // 
            this.txtHallName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.txtHallName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHallName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHallName.ForeColor = System.Drawing.Color.Gray;
            this.txtHallName.Location = new System.Drawing.Point(20, 100);
            this.txtHallName.Name = "txtHallName";
            this.txtHallName.Size = new System.Drawing.Size(355, 34);
            this.txtHallName.TabIndex = 2;
            // 
            // lblHallName
            // 
            this.lblHallName.AutoSize = true;
            this.lblHallName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHallName.ForeColor = System.Drawing.Color.White;
            this.lblHallName.Location = new System.Drawing.Point(20, 78);
            this.lblHallName.Name = "lblHallName";
            this.lblHallName.Size = new System.Drawing.Size(101, 25);
            this.lblHallName.TabIndex = 1;
            this.lblHallName.Text = "Hall Name";
            // 
            // panelConfigDivider
            // 
            this.panelConfigDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.panelConfigDivider.Location = new System.Drawing.Point(22, 52);
            this.panelConfigDivider.Name = "panelConfigDivider";
            this.panelConfigDivider.Size = new System.Drawing.Size(340, 1);
            this.panelConfigDivider.TabIndex = 13;
            // 
            // lblConfigTitle
            // 
            this.lblConfigTitle.AutoSize = true;
            this.lblConfigTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblConfigTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblConfigTitle.Location = new System.Drawing.Point(22, 22);
            this.lblConfigTitle.Name = "lblConfigTitle";
            this.lblConfigTitle.Size = new System.Drawing.Size(244, 32);
            this.lblConfigTitle.TabIndex = 0;
            this.lblConfigTitle.Text = "⊞  CONFIGURATION";
            // 
            // flowHallsList
            // 
            this.flowHallsList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.flowHallsList.AutoScroll = true;
            this.flowHallsList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.flowHallsList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowHallsList.Location = new System.Drawing.Point(20, 100);
            this.flowHallsList.Name = "flowHallsList";
            this.flowHallsList.Padding = new System.Windows.Forms.Padding(10);
            this.flowHallsList.Size = new System.Drawing.Size(305, 460);
            this.flowHallsList.TabIndex = 3;
            this.flowHallsList.WrapContents = false;
            // 
            // lblNoHalls
            // 
            this.lblNoHalls.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblNoHalls.ForeColor = System.Drawing.Color.Gray;
            this.lblNoHalls.Location = new System.Drawing.Point(35, 115);
            this.lblNoHalls.Name = "lblNoHalls";
            this.lblNoHalls.Size = new System.Drawing.Size(280, 50);
            this.lblNoHalls.TabIndex = 4;
            this.lblNoHalls.Text = "No halls yet. Use the form on the right to add the first one.";
            this.lblNoHalls.Visible = false;
            // 
            // lblExistingHalls
            // 
            this.lblExistingHalls.AutoSize = true;
            this.lblExistingHalls.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblExistingHalls.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblExistingHalls.Location = new System.Drawing.Point(35, 70);
            this.lblExistingHalls.Name = "lblExistingHalls";
            this.lblExistingHalls.Size = new System.Drawing.Size(183, 30);
            this.lblExistingHalls.TabIndex = 2;
            this.lblExistingHalls.Text = "EXISTING HALLS";
            // 
            // btnAddNewMovie
            // 
            this.btnAddNewMovie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddNewMovie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.btnAddNewMovie.FlatAppearance.BorderSize = 0;
            this.btnAddNewMovie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewMovie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddNewMovie.ForeColor = System.Drawing.Color.White;
            this.btnAddNewMovie.Location = new System.Drawing.Point(1007, 22);
            this.btnAddNewMovie.Name = "btnAddNewMovie";
            this.btnAddNewMovie.Size = new System.Drawing.Size(160, 42);
            this.btnAddNewMovie.TabIndex = 1;
            this.btnAddNewMovie.Text = "+    Add New Movie";
            this.btnAddNewMovie.UseVisualStyleBackColor = false;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(25, 25);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(445, 48);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "MANAGE CINEMA HALLS";
            // 
            // ManageCinemaHallsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(10)))));
            this.ClientSize = new System.Drawing.Size(1412, 720);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1120, 700);
            this.Name = "ManageCinemaHallsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CINEPLEX - Manage Cinema Halls";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelUserSection.ResumeLayout(false);
            this.panelUserSection.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelStatUtilization.ResumeLayout(false);
            this.panelStatUtilInner.ResumeLayout(false);
            this.panelStatUtilInner.PerformLayout();
            this.panelStatVip.ResumeLayout(false);
            this.panelStatVipInner.ResumeLayout(false);
            this.panelStatVipInner.PerformLayout();
            this.panelStatCapacity.ResumeLayout(false);
            this.panelStatCapacityInner.ResumeLayout(false);
            this.panelStatCapacityInner.PerformLayout();
            this.panelConfig.ResumeLayout(false);
            this.panelConfig.PerformLayout();
            this.panelSeatPreview.ResumeLayout(false);
            this.panelSeatPreview.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelSidebarDivider;
        private System.Windows.Forms.Label lblSidebarBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnMovieManager;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelUserSection;
        private System.Windows.Forms.Panel panelUserAvatar;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserDept;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Button btnAddNewMovie;
        private System.Windows.Forms.Label lblExistingHalls;
        private System.Windows.Forms.FlowLayoutPanel flowHallsList;
        private System.Windows.Forms.Label lblNoHalls;
        private System.Windows.Forms.Button btnDeleteHall;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.Panel panelConfig;
        private System.Windows.Forms.Panel panelConfigDivider;
        private System.Windows.Forms.Label lblConfigTitle;
        private System.Windows.Forms.Label lblHallName;
        private System.Windows.Forms.TextBox txtHallName;
        private System.Windows.Forms.Label lblNumRows;
        private System.Windows.Forms.TextBox txtNumRows;
        private System.Windows.Forms.Label lblSeatsPerRow;
        private System.Windows.Forms.TextBox txtSeatsPerRow;
        private System.Windows.Forms.Label lblVipRowsDef;
        private System.Windows.Forms.TextBox txtVipRows;
        private System.Windows.Forms.Label lblVipFormat;
        private System.Windows.Forms.Button btnSaveCinemaHall;
        private System.Windows.Forms.Panel panelSeatPreview;
        private System.Windows.Forms.Label lblScreenDirection;
        private System.Windows.Forms.Label lblScreenLine;
        private System.Windows.Forms.Label lblSeatGrid;
        private System.Windows.Forms.Label lblSeatGridVip;
        private System.Windows.Forms.Label lblLegendVip;
        private System.Windows.Forms.Label lblLegendAvailable;
        private System.Windows.Forms.Label lblLegendBlocked;
        private System.Windows.Forms.Panel panelStatCapacity;
        private System.Windows.Forms.Panel panelStatCapacityInner;
        private System.Windows.Forms.Label lblStatCapTitle;
        private System.Windows.Forms.Label lblStatCapValue;
        private System.Windows.Forms.Label lblStatCapSub;
        private System.Windows.Forms.Panel panelStatVip;
        private System.Windows.Forms.Panel panelStatVipInner;
        private System.Windows.Forms.Label lblStatVipTitle;
        private System.Windows.Forms.Label lblStatVipValue;
        private System.Windows.Forms.Label lblStatVipSub;
        private System.Windows.Forms.Panel panelStatUtilization;
        private System.Windows.Forms.Panel panelStatUtilInner;
        private System.Windows.Forms.Label lblStatUtilTitle;
        private System.Windows.Forms.Label lblStatUtilValue;
        private System.Windows.Forms.Label lblStatUtilSub;
    }
}
