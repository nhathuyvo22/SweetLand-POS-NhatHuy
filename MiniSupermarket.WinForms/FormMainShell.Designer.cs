namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelSidebar = null!;
        private Label lblLogo = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Panel panelMainContent = null!;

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
            panelSidebar = new Panel();
            lblLogo = new Label();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // panelSidebar - Hồng phấn nhạt #FDF2F5
            panelSidebar.BackColor = Color.FromArgb(253, 242, 245);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 681);
            panelSidebar.TabIndex = 0;

            // lblLogo
            lblLogo.BackColor = Color.FromArgb(244, 166, 184);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(74, 44, 42);
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "🍬 Sweet Land";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Helper setup for sidebar buttons
            ConfigureSidebarButton(btnPOS, "btnPOS", "🛒  Bán hàng (POS)", 1, btnPOS_Click);
            ConfigureSidebarButton(btnCategory, "btnCategory", "📂  Quản lý Danh mục", 2, btnCategory_Click);
            ConfigureSidebarButton(btnProduct, "btnProduct", "📦  Quản lý Sản phẩm", 3, btnProduct_Click);
            ConfigureSidebarButton(btnCustomer, "btnCustomer", "👥  Quản lý Khách hàng", 4, btnCustomer_Click);
            ConfigureSidebarButton(btnReports, "btnReports", "📊  Báo cáo Doanh thu", 5, btnReports_Click);
            ConfigureSidebarButton(btnUserManage, "btnUserManage", "🛡  Quản trị Tài khoản", 6, btnUserManage_Click);

            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(253, 242, 245);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Location = new Point(0, 621);
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 8, 12, 12);
            panelUserFooter.Size = new Size(230, 60);
            panelUserFooter.TabIndex = 7;

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 8);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(206, 40);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "🚪  Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // Add controls to panelSidebar (Dock=Top stacks from bottom up in Controls collection)
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);

            // panelTopHeader - Trắng ngà #FFFDF9
            panelTopHeader.BackColor = Color.FromArgb(255, 253, 249);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Location = new Point(230, 0);
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1034, 60);
            panelTopHeader.TabIndex = 1;

            // lblTitle
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(74, 44, 42);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(16, 0, 0, 0);
            lblTitle.Size = new Size(650, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            // lblUserInfo
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.FromArgb(124, 93, 90);
            lblUserInfo.Location = new Point(634, 0);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 16, 0);
            lblUserInfo.Size = new Size(400, 60);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // panelMainContent - Kem sữa #FAF4EE
            panelMainContent.BackColor = Color.FromArgb(250, 244, 238);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(230, 60);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Size = new Size(1034, 621);
            panelMainContent.TabIndex = 2;

            // FormMainShell
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(1024, 600);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sweet Land POS - Quản lý Bán hàng & Kho Bánh kẹo Nhập khẩu";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text, int tabIndex, EventHandler onClick)
        {
            btn.BackColor = Color.FromArgb(253, 242, 245);
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 214, 224);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.FromArgb(74, 44, 42);
            btn.Name = name;
            btn.Padding = new Padding(16, 0, 0, 0);
            btn.Size = new Size(230, 46);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
            btn.Click += onClick;
        }
    }
}
