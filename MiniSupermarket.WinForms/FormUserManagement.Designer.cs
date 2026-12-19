namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private DataGridView dgvUsers = null!;
        private Panel panelRight = null!;
        private Label lblTitle = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Button btnRefresh = null!;
        private Button btnUpdateInfo = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;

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
            dgvUsers = new DataGridView();
            panelRight = new Panel();
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnRefresh = new Button();
            btnUpdateInfo = new Button();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = SweetLandTheme.IvoryWhite;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.CellClick += dgvUsers_CellClick;
            dgvUsers.CellFormatting += dgvUsers_CellFormatting;

            // panelRight
            panelRight.AutoScroll = true;
            panelRight.BackColor = SweetLandTheme.IvoryWhite;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(16);
            panelRight.Width = 350;
            panelRight.Controls.Add(btnToggleLock);
            panelRight.Controls.Add(btnResetPassword);
            panelRight.Controls.Add(btnAddUser);
            panelRight.Controls.Add(btnUpdateInfo);
            panelRight.Controls.Add(btnRefresh);
            panelRight.Controls.Add(cboRole);
            panelRight.Controls.Add(lblRole);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtFullName);
            panelRight.Controls.Add(lblFullName);
            panelRight.Controls.Add(txtUsername);
            panelRight.Controls.Add(lblUsername);
            panelRight.Controls.Add(lblTitle);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTitle.ForeColor = SweetLandTheme.CacaoDark;
            lblTitle.Location = new Point(16, 16);
            lblTitle.Text = "THÔNG TIN & CẤP QUYỀN TÀI KHOẢN";

            lblUsername.AutoSize = true;
            lblUsername.ForeColor = SweetLandTheme.CacaoDark;
            lblUsername.Location = new Point(16, 54);
            lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Location = new Point(16, 76);
            txtUsername.Size = new Size(316, 23);

            lblFullName.AutoSize = true;
            lblFullName.ForeColor = SweetLandTheme.CacaoDark;
            lblFullName.Location = new Point(16, 112);
            lblFullName.Text = "Họ tên nhân viên:";
            txtFullName.Location = new Point(16, 134);
            txtFullName.Size = new Size(316, 23);

            lblPassword.AutoSize = true;
            lblPassword.ForeColor = SweetLandTheme.CacaoDark;
            lblPassword.Location = new Point(16, 170);
            lblPassword.Text = "Mật khẩu khởi tạo:";
            txtPassword.Location = new Point(16, 192);
            txtPassword.Size = new Size(316, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.ForeColor = SweetLandTheme.CacaoDark;
            lblRole.Location = new Point(16, 228);
            lblRole.Text = "Vai trò (Role):";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(16, 250);
            cboRole.Size = new Size(316, 23);

            btnRefresh.BackColor = SweetLandTheme.IvoryWhite;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = SweetLandTheme.StrawberryPastel;
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = SweetLandTheme.CacaoDark;
            btnRefresh.Location = new Point(16, 294);
            btnRefresh.Size = new Size(150, 36);
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            btnUpdateInfo.BackColor = ColorTranslator.FromHtml("#0F766E");
            btnUpdateInfo.Cursor = Cursors.Hand;
            btnUpdateInfo.FlatAppearance.BorderSize = 0;
            btnUpdateInfo.FlatStyle = FlatStyle.Flat;
            btnUpdateInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateInfo.ForeColor = SweetLandTheme.IvoryWhite;
            btnUpdateInfo.Location = new Point(182, 294);
            btnUpdateInfo.Size = new Size(150, 36);
            btnUpdateInfo.Text = "Cập nhật thông tin";
            btnUpdateInfo.UseVisualStyleBackColor = false;
            btnUpdateInfo.Click += btnUpdateInfo_Click;

            btnAddUser.BackColor = SweetLandTheme.SuccessGreen;
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = SweetLandTheme.IvoryWhite;
            btnAddUser.Location = new Point(16, 342);
            btnAddUser.Size = new Size(316, 36);
            btnAddUser.Text = "Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = SweetLandTheme.WarningAmber;
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.ForeColor = SweetLandTheme.IvoryWhite;
            btnResetPassword.Location = new Point(16, 390);
            btnResetPassword.Size = new Size(316, 36);
            btnResetPassword.Text = "Đặt lại mật khẩu (123456)";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = SweetLandTheme.DangerRed;
            btnToggleLock.Cursor = Cursors.Hand;
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleLock.ForeColor = SweetLandTheme.IvoryWhite;
            btnToggleLock.Location = new Point(16, 438);
            btnToggleLock.Size = new Size(316, 36);
            btnToggleLock.Text = "Khóa / Mở khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SweetLandTheme.MilkCream;
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvUsers);
            Controls.Add(panelRight);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản";
            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}
