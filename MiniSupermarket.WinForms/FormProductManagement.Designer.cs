namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelTopSearch = null!;
        private Label lblSearchBarcode = null!;
        private TextBox txtSearchBarcode = null!;
        private Label lblFilterCategory = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private DataGridView dgvProducts = null!;
        private Panel panelDetails = null!;
        private Label lblDetailTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblCostPrice = null!;
        private NumericUpDown nudCostPrice = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Label lblUnit = null!;
        private TextBox txtUnit = null!;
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
            lblSearchBarcode = new Label();
            txtSearchBarcode = new TextBox();
            lblFilterCategory = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            dgvProducts = new DataGridView();
            panelDetails = new Panel();
            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblCostPrice = new Label();
            nudCostPrice = new NumericUpDown();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblUnit = new Label();
            txtUnit = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCostPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = Color.White;
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Height = 56;
            panelTopSearch.Controls.Add(btnSearch);
            panelTopSearch.Controls.Add(cboFilterCategory);
            panelTopSearch.Controls.Add(lblFilterCategory);
            panelTopSearch.Controls.Add(txtSearchBarcode);
            panelTopSearch.Controls.Add(lblSearchBarcode);

            lblSearchBarcode.AutoSize = true;
            lblSearchBarcode.Location = new Point(16, 19);
            lblSearchBarcode.Text = "Tìm Mã vạch / Tên:";

            txtSearchBarcode.Location = new Point(140, 16);
            txtSearchBarcode.Size = new Size(210, 23);

            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(370, 19);
            lblFilterCategory.Text = "Lọc danh mục:";

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(465, 16);
            cboFilterCategory.Size = new Size(210, 23);

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(690, 13);
            btnSearch.Size = new Size(100, 30);
            btnSearch.Text = "Tìm / Lọc";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // panelDetails (Right 330px ~ 32%)
            panelDetails.BackColor = Color.White;
            panelDetails.Dock = DockStyle.Right;
            panelDetails.Padding = new Padding(14);
            panelDetails.Width = 330;
            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnUpdate);
            panelDetails.Controls.Add(btnAdd);
            panelDetails.Controls.Add(btnLoad);
            panelDetails.Controls.Add(txtUnit);
            panelDetails.Controls.Add(lblUnit);
            panelDetails.Controls.Add(nudStock);
            panelDetails.Controls.Add(lblStock);
            panelDetails.Controls.Add(nudPrice);
            panelDetails.Controls.Add(lblPrice);
            panelDetails.Controls.Add(nudCostPrice);
            panelDetails.Controls.Add(lblCostPrice);
            panelDetails.Controls.Add(cboCategory);
            panelDetails.Controls.Add(lblCategory);
            panelDetails.Controls.Add(txtProductName);
            panelDetails.Controls.Add(lblProductName);
            panelDetails.Controls.Add(txtBarcode);
            panelDetails.Controls.Add(lblBarcode);
            panelDetails.Controls.Add(txtId);
            panelDetails.Controls.Add(lblId);
            panelDetails.Controls.Add(lblDetailTitle);

            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.Location = new Point(14, 12);
            lblDetailTitle.Text = "THÔNG TIN SẢN PHẨM";

            lblId.AutoSize = true;
            lblId.Location = new Point(14, 46);
            lblId.Text = "Mã SP:";
            txtId.Location = new Point(110, 43);
            txtId.ReadOnly = true;
            txtId.Size = new Size(200, 23);

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(14, 80);
            lblBarcode.Text = "Mã vạch:";
            txtBarcode.Location = new Point(110, 77);
            txtBarcode.Size = new Size(200, 23);

            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(14, 114);
            lblProductName.Text = "Tên SP:";
            txtProductName.Location = new Point(110, 111);
            txtProductName.Size = new Size(200, 23);

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(14, 148);
            lblCategory.Text = "Danh mục:";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(110, 145);
            cboCategory.Size = new Size(200, 23);

            lblCostPrice.AutoSize = true;
            lblCostPrice.Location = new Point(14, 182);
            lblCostPrice.Text = "Giá nhập:";
            nudCostPrice.Location = new Point(110, 179);
            nudCostPrice.Maximum = 100000000M;
            nudCostPrice.Increment = 1000M;
            nudCostPrice.Size = new Size(200, 23);

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(14, 216);
            lblPrice.Text = "Giá bán:";
            nudPrice.Location = new Point(110, 213);
            nudPrice.Maximum = 100000000M;
            nudPrice.Increment = 1000M;
            nudPrice.Size = new Size(200, 23);

            lblStock.AutoSize = true;
            lblStock.Location = new Point(14, 250);
            lblStock.Text = "Tồn kho:";
            nudStock.Location = new Point(110, 247);
            nudStock.Maximum = 1000000M;
            nudStock.Size = new Size(200, 23);

            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(14, 284);
            lblUnit.Text = "Đơn vị tính:";
            txtUnit.Location = new Point(110, 281);
            txtUnit.Size = new Size(200, 23);
            txtUnit.Text = "Gói";

            btnLoad.Location = new Point(14, 330);
            btnLoad.Size = new Size(140, 34);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(170, 330);
            btnAdd.Size = new Size(140, 34);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(217, 119, 6);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(14, 376);
            btnUpdate.Size = new Size(140, 34);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(170, 376);
            btnDelete.Size = new Size(140, 34);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvProducts);
            Controls.Add(panelDetails);
            Controls.Add(panelTopSearch);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            Load += FormProductManagement_Load;

            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCostPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }
    }
}
