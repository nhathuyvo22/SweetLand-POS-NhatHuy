namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelBrand = null!;
        private Label lblBrandIcon = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Label lblBrandFooter = null!;
        private Panel panelForm = null!;
        private Label lblHeading = null!;
        private Label lblSubHeading = null!;
        private Label lblUser = null!;
        private TextBox txtUser = null!;
        private Label lblPass = null!;
        private TextBox txtPass = null!;
        private CheckBox chkShowPassword = null!;
        private Label lblError = null!;
        private Button btgLogin = null!;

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
            panelBrand = new Panel();
            lblBrandIcon = new Label();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            lblBrandFooter = new Label();
            panelForm = new Panel();
            lblHeading = new Label();
            lblSubHeading = new Label();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            chkShowPassword = new CheckBox();
            lblError = new Label();
            btgLogin = new Button();

            panelBrand.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();

            // panelBrand (Left 330px) - Hồng phấn & Hồng dâu Sweet Land
            panelBrand.BackColor = Color.FromArgb(253, 242, 245);
            panelBrand.Controls.Add(lblBrandFooter);
            panelBrand.Controls.Add(lblBrandSubtitle);
            panelBrand.Controls.Add(lblBrandTitle);
            panelBrand.Controls.Add(lblBrandIcon);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Location = new Point(0, 0);
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(330, 421);
            panelBrand.TabIndex = 0;

            lblBrandIcon.AutoSize = false;
            lblBrandIcon.Font = new Font("Segoe UI", 42F);
            lblBrandIcon.ForeColor = Color.FromArgb(74, 44, 42);
            lblBrandIcon.Location = new Point(20, 86);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(290, 78);
            lblBrandIcon.Text = "🍬";
            lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandTitle.AutoSize = false;
            lblBrandTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(74, 44, 42);
            lblBrandTitle.Location = new Point(20, 174);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(290, 38);
            lblBrandTitle.Text = "SWEET LAND POS";
            lblBrandTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblBrandSubtitle.AutoSize = false;
            lblBrandSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblBrandSubtitle.ForeColor = Color.FromArgb(124, 93, 90);
            lblBrandSubtitle.Location = new Point(25, 218);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(280, 48);
            lblBrandSubtitle.Text = "Bánh kẹo nhập khẩu cao cấp\nBán hàng & Quản lý Kho";
            lblBrandSubtitle.TextAlign = ContentAlignment.TopCenter;

            lblBrandFooter.AutoSize = false;
            lblBrandFooter.BackColor = Color.FromArgb(244, 166, 184);
            lblBrandFooter.Dock = DockStyle.Bottom;
            lblBrandFooter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBrandFooter.ForeColor = Color.FromArgb(74, 44, 42);
            lblBrandFooter.Height = 38;
            lblBrandFooter.Name = "lblBrandFooter";
            lblBrandFooter.Text = "Sweet Land • .NET 9.0 • MySQL EF Core";
            lblBrandFooter.TextAlign = ContentAlignment.MiddleCenter;

            // panelForm (Right)
            panelForm.BackColor = Color.FromArgb(255, 253, 249);
            panelForm.Controls.Add(btgLogin);
            panelForm.Controls.Add(lblError);
            panelForm.Controls.Add(chkShowPassword);
            panelForm.Controls.Add(txtPass);
            panelForm.Controls.Add(lblPass);
            panelForm.Controls.Add(txtUser);
            panelForm.Controls.Add(lblUser);
            panelForm.Controls.Add(lblSubHeading);
            panelForm.Controls.Add(lblHeading);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Location = new Point(330, 0);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(474, 421);
            panelForm.TabIndex = 1;

            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(74, 44, 42);
            lblHeading.Location = new Point(48, 42);
            lblHeading.Name = "lblHeading";
            lblHeading.Text = "ĐĂNG NHẬP";

            lblSubHeading.AutoSize = true;
            lblSubHeading.Font = new Font("Segoe UI", 9.5F);
            lblSubHeading.ForeColor = Color.FromArgb(124, 93, 90);
            lblSubHeading.Location = new Point(50, 78);
            lblSubHeading.Name = "lblSubHeading";
            lblSubHeading.Text = "Vui lòng nhập tài khoản nhân viên để làm việc";

            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(55, 65, 81);
            lblUser.Location = new Point(50, 122);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tên đăng nhập";

            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(50, 145);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Ví dụ: admin, cashier01, warehouse01";
            txtUser.Size = new Size(374, 27);
            txtUser.TabIndex = 1;
            txtUser.TextChanged += Input_TextChanged;

            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(55, 65, 81);
            lblPass.Location = new Point(50, 190);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu";

            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(50, 213);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Nhập mật khẩu...";
            txtPass.Size = new Size(374, 27);
            txtPass.TabIndex = 2;
            txtPass.UseSystemPasswordChar = true;
            txtPass.TextChanged += Input_TextChanged;

            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(75, 85, 99);
            chkShowPassword.Location = new Point(50, 250);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(106, 19);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            lblError.AutoSize = false;
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(50, 278);
            lblError.Name = "lblError";
            lblError.Size = new Size(374, 34);
            lblError.Text = string.Empty;
            lblError.Visible = false;

            btgLogin.BackColor = Color.FromArgb(74, 44, 42);
            btgLogin.Cursor = Cursors.Hand;
            btgLogin.FlatAppearance.BorderSize = 0;
            btgLogin.FlatStyle = FlatStyle.Flat;
            btgLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btgLogin.ForeColor = Color.FromArgb(255, 253, 249);
            btgLogin.Location = new Point(50, 322);
            btgLogin.Name = "btgLogin";
            btgLogin.Size = new Size(374, 42);
            btgLogin.TabIndex = 4;
            btgLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            btgLogin.UseVisualStyleBackColor = false;
            btgLogin.Click += btnLogin_Click;

            // FormLogin
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 421);
            Controls.Add(panelForm);
            Controls.Add(panelBrand);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Sweet Land POS";
            Load += FormLogin_Load;

            panelBrand.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }
    }
}
