namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelTopSearch = null!;
        private Label lblSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCustomers = null!;
        private Panel panelDetails = null!;
        private Label lblDetailTitle = null!;
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private TextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblRewardPoints = null!;
        private NumericUpDown nudRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;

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
            panelTopSearch = new Panel();
            lblSearch = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            panelDetails = new Panel();
            lblDetailTitle = new Label();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblRewardPoints = new Label();
            nudRewardPoints = new NumericUpDown();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRewardPoints).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = SweetLandTheme.IvoryWhite;
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Height = 56;
            panelTopSearch.Controls.Add(btnSearch);
            panelTopSearch.Controls.Add(txtKeyword);
            panelTopSearch.Controls.Add(lblSearch);

            lblSearch.AutoSize = true;
            lblSearch.ForeColor = SweetLandTheme.CacaoDark;
            lblSearch.Location = new Point(16, 19);
            lblSearch.Text = "Tìm tên / SĐT:";

            txtKeyword.Location = new Point(118, 16);
            txtKeyword.PlaceholderText = "Nhập tên khách hàng hoặc số điện thoại...";
            txtKeyword.Size = new Size(300, 23);

            btnSearch.BackColor = SweetLandTheme.CacaoDark;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = SweetLandTheme.IvoryWhite;
            btnSearch.Location = new Point(432, 13);
            btnSearch.Size = new Size(110, 30);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = SweetLandTheme.IvoryWhite;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.CellFormatting += dgvCustomers_CellFormatting;

            // panelDetails (Right 340px)
            panelDetails.AutoScroll = true;
            panelDetails.BackColor = SweetLandTheme.IvoryWhite;
            panelDetails.Dock = DockStyle.Right;
            panelDetails.Padding = new Padding(16);
            panelDetails.Width = 340;
            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnUpdate);
            panelDetails.Controls.Add(btnAdd);
            panelDetails.Controls.Add(btnLoad);
            panelDetails.Controls.Add(cboMembershipRank);
            panelDetails.Controls.Add(lblMembershipRank);
            panelDetails.Controls.Add(nudRewardPoints);
            panelDetails.Controls.Add(lblRewardPoints);
            panelDetails.Controls.Add(txtAddress);
            panelDetails.Controls.Add(lblAddress);
            panelDetails.Controls.Add(txtPhoneNumber);
            panelDetails.Controls.Add(lblPhoneNumber);
            panelDetails.Controls.Add(txtCustomerName);
            panelDetails.Controls.Add(lblCustomerName);
            panelDetails.Controls.Add(txtCustomerId);
            panelDetails.Controls.Add(lblCustomerId);
            panelDetails.Controls.Add(lblDetailTitle);

            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = SweetLandTheme.CacaoDark;
            lblDetailTitle.Location = new Point(16, 14);
            lblDetailTitle.Text = "THÔNG TIN KHÁCH HÀNG";

            lblCustomerId.AutoSize = true;
            lblCustomerId.ForeColor = SweetLandTheme.CacaoDark;
            lblCustomerId.Location = new Point(16, 52);
            lblCustomerId.Text = "Mã khách hàng:";
            txtCustomerId.BackColor = ColorTranslator.FromHtml("#F3F4F6");
            txtCustomerId.Location = new Point(122, 49);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(200, 23);

            lblCustomerName.AutoSize = true;
            lblCustomerName.ForeColor = SweetLandTheme.CacaoDark;
            lblCustomerName.Location = new Point(16, 88);
            lblCustomerName.Text = "Họ và tên:";
            txtCustomerName.Location = new Point(122, 85);
            txtCustomerName.Size = new Size(200, 23);

            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.ForeColor = SweetLandTheme.CacaoDark;
            lblPhoneNumber.Location = new Point(16, 124);
            lblPhoneNumber.Text = "Số điện thoại:";
            txtPhoneNumber.Location = new Point(122, 121);
            txtPhoneNumber.Size = new Size(200, 23);

            lblAddress.AutoSize = true;
            lblAddress.ForeColor = SweetLandTheme.CacaoDark;
            lblAddress.Location = new Point(16, 160);
            lblAddress.Text = "Địa chỉ:";
            txtAddress.Location = new Point(122, 157);
            txtAddress.Size = new Size(200, 23);

            lblRewardPoints.AutoSize = true;
            lblRewardPoints.ForeColor = SweetLandTheme.CacaoDark;
            lblRewardPoints.Location = new Point(16, 196);
            lblRewardPoints.Text = "Điểm tích lũy:";
            nudRewardPoints.Location = new Point(122, 193);
            nudRewardPoints.Maximum = 1000000M;
            nudRewardPoints.Size = new Size(200, 23);
            nudRewardPoints.TextAlign = HorizontalAlignment.Right;
            nudRewardPoints.ThousandsSeparator = true;

            lblMembershipRank.AutoSize = true;
            lblMembershipRank.ForeColor = SweetLandTheme.CacaoDark;
            lblMembershipRank.Location = new Point(16, 232);
            lblMembershipRank.Text = "Hạng thành viên:";
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Location = new Point(122, 229);
            cboMembershipRank.Size = new Size(200, 23);

            btnLoad.BackColor = SweetLandTheme.IvoryWhite;
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderColor = SweetLandTheme.StrawberryPastel;
            btnLoad.FlatAppearance.BorderSize = 1;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = SweetLandTheme.CacaoDark;
            btnLoad.Location = new Point(16, 282);
            btnLoad.Size = new Size(146, 36);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            btnAdd.BackColor = SweetLandTheme.SuccessGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = SweetLandTheme.IvoryWhite;
            btnAdd.Location = new Point(176, 282);
            btnAdd.Size = new Size(146, 36);
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = SweetLandTheme.WarningAmber;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = SweetLandTheme.IvoryWhite;
            btnUpdate.Location = new Point(16, 330);
            btnUpdate.Size = new Size(146, 36);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = SweetLandTheme.DangerRed;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = SweetLandTheme.IvoryWhite;
            btnDelete.Location = new Point(176, 330);
            btnDelete.Size = new Size(146, 36);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SweetLandTheme.MilkCream;
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvCustomers);
            Controls.Add(panelDetails);
            Controls.Add(panelTopSearch);
            Name = "FormCustomerManagement";
            Text = "Quản lý Khách hàng & Tích điểm";
            Load += FormCustomerManagement_Load;

            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRewardPoints).EndInit();
            ResumeLayout(false);
        }
    }
}
