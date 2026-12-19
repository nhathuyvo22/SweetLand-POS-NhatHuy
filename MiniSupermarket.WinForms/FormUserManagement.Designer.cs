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
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelRight
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(16);
            panelRight.Width = 340;
            panelRight.Controls.Add(btnToggleLock);
            panelRight.Controls.Add(btnResetPassword);
            panelRight.Controls.Add(btnAddUser);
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
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 16);
            lblTitle.Text = "TẠO & QUẢN LÝ TÀI KHOẢN";

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(16, 56);
            lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Location = new Point(16, 78);
            txtUsername.Size = new Size(306, 23);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(16, 114);
            lblFullName.Text = "Họ tên nhân viên:";
            txtFullName.Location = new Point(16, 136);
            txtFullName.Size = new Size(306, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 172);
            lblPassword.Text = "Mật khẩu khởi tạo:";
            txtPassword.Location = new Point(16, 194);
            txtPassword.Size = new Size(306, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(16, 230);
            lblRole.Text = "Vai trò (Role):";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(16, 252);
            cboRole.Size = new Size(306, 23);

            btnAddUser.BackColor = Color.FromArgb(22, 163, 74);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(16, 298);
            btnAddUser.Size = new Size(306, 38);
            btnAddUser.Text = "Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(217, 119, 6);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(16, 350);
            btnResetPassword.Size = new Size(306, 38);
            btnResetPassword.Text = "Đặt lại mật khẩu (SweetLand@123)";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(220, 38, 38);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(16, 402);
            btnToggleLock.Size = new Size(306, 38);
            btnToggleLock.Text = "Khóa / Mở khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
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
