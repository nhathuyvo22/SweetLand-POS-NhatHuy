namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelTopSearch = null!;
        private Label lblSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCategories = null!;
        private Panel panelDetails = null!;
        private Label lblDetailTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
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
            dgvCategories = new DataGridView();
            panelDetails = new Panel();
            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            panelDetails.SuspendLayout();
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
            lblSearch.Text = "Tìm danh mục:";

            txtKeyword.Location = new Point(118, 16);
            txtKeyword.PlaceholderText = "Nhập tên danh mục...";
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

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = SweetLandTheme.IvoryWhite;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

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
            panelDetails.Controls.Add(txtDescription);
            panelDetails.Controls.Add(lblDescription);
            panelDetails.Controls.Add(txtCategoryName);
            panelDetails.Controls.Add(lblCategoryName);
            panelDetails.Controls.Add(txtId);
            panelDetails.Controls.Add(lblId);
            panelDetails.Controls.Add(lblDetailTitle);

            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.ForeColor = SweetLandTheme.CacaoDark;
            lblDetailTitle.Location = new Point(16, 14);
            lblDetailTitle.Text = "THÔNG TIN DANH MỤC";

            lblId.AutoSize = true;
            lblId.ForeColor = SweetLandTheme.CacaoDark;
            lblId.Location = new Point(16, 52);
            lblId.Text = "Mã danh mục:";
            txtId.BackColor = ColorTranslator.FromHtml("#F3F4F6");
            txtId.Location = new Point(116, 49);
            txtId.ReadOnly = true;
            txtId.Size = new Size(206, 23);

            lblCategoryName.AutoSize = true;
            lblCategoryName.ForeColor = SweetLandTheme.CacaoDark;
            lblCategoryName.Location = new Point(16, 88);
            lblCategoryName.Text = "Tên danh mục:";
            txtCategoryName.Location = new Point(116, 85);
            txtCategoryName.Size = new Size(206, 23);

            lblDescription.AutoSize = true;
            lblDescription.ForeColor = SweetLandTheme.CacaoDark;
            lblDescription.Location = new Point(16, 124);
            lblDescription.Text = "Mô tả:";
            txtDescription.Location = new Point(116, 121);
            txtDescription.Multiline = true;
            txtDescription.Size = new Size(206, 80);

            btnLoad.BackColor = SweetLandTheme.IvoryWhite;
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderColor = SweetLandTheme.StrawberryPastel;
            btnLoad.FlatAppearance.BorderSize = 1;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = SweetLandTheme.CacaoDark;
            btnLoad.Location = new Point(16, 224);
            btnLoad.Size = new Size(146, 36);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;

            btnAdd.BackColor = SweetLandTheme.SuccessGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = SweetLandTheme.IvoryWhite;
            btnAdd.Location = new Point(176, 224);
            btnAdd.Size = new Size(146, 36);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;

            btnUpdate.BackColor = SweetLandTheme.WarningAmber;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = SweetLandTheme.IvoryWhite;
            btnUpdate.Location = new Point(16, 272);
            btnUpdate.Size = new Size(146, 36);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;

            btnDelete.BackColor = SweetLandTheme.DangerRed;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = SweetLandTheme.IvoryWhite;
            btnDelete.Location = new Point(176, 272);
            btnDelete.Size = new Size(146, 36);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SweetLandTheme.MilkCream;
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvCategories);
            Controls.Add(panelDetails);
            Controls.Add(panelTopSearch);
            Name = "FormCategoryManagement";
            Text = "Quản lý Danh mục Nhóm hàng";

            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ResumeLayout(false);
        }
    }
}
