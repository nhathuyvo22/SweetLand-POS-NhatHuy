namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelLeft = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private DataGridView dgvCart = null!;
        private Panel panelRight = null!;
        private Label lblCustomerPhoneTitle = null!;
        private TextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashTitle = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeTitle = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;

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
            panelLeft = new Panel();
            panelBarcodeBar = new Panel();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            panelRight = new Panel();
            lblCustomerPhoneTitle = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalTitle = new Label();
            lblTotalAmount = new Label();
            lblCashTitle = new Label();
            txtCashReceived = new TextBox();
            lblChangeTitle = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            panelLeft.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelRight.SuspendLayout();
            SuspendLayout();

            // panelLeft (65%)
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(12);
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelBarcodeBar);

            // panelBarcodeBar
            panelBarcodeBar.BackColor = Color.White;
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Height = 62;
            panelBarcodeBar.Padding = new Padding(10);
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(lblBarcode);

            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblBarcode.Location = new Point(12, 19);
            lblBarcode.Text = "Quét mã vạch (Enter):";

            txtBarcode.Font = new Font("Segoe UI", 12F);
            txtBarcode.Location = new Point(195, 14);
            txtBarcode.Size = new Size(340, 29);
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.PlaceholderText = "Ví dụ: SL000001";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelRight (35% ~ 360px)
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(16);
            panelRight.Width = 360;
            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeTitle);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashTitle);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalTitle);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblCustomerPhoneTitle);

            lblCustomerPhoneTitle.AutoSize = true;
            lblCustomerPhoneTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerPhoneTitle.Location = new Point(16, 16);
            lblCustomerPhoneTitle.Text = "SĐT Khách hàng (tích điểm):";

            txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            txtCustomerPhone.Location = new Point(16, 42);
            txtCustomerPhone.Size = new Size(326, 27);
            txtCustomerPhone.PlaceholderText = "Nhập SĐT (Enter để tra cứu)...";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
            lblCustomerName.Location = new Point(16, 76);
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(16, 120);
            lblTotalTitle.Text = "TỔNG TIỀN THANH TOÁN:";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(192, 57, 43);
            lblTotalAmount.Location = new Point(16, 146);
            lblTotalAmount.Size = new Size(326, 44);
            lblTotalAmount.Text = "0 đ";

            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashTitle.Location = new Point(16, 206);
            lblCashTitle.Text = "Tiền khách đưa:";

            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Location = new Point(16, 232);
            txtCashReceived.Size = new Size(326, 29);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeTitle.Location = new Point(16, 276);
            lblChangeTitle.Text = "Tiền thừa trả khách:";

            lblChange.AutoSize = false;
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.Location = new Point(16, 302);
            lblChange.Size = new Size(326, 32);
            lblChange.Text = "0 đ";

            btnCheckout.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(16, 360);
            btnCheckout.Size = new Size(326, 48);
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(16, 420);
            btnClearCart.Size = new Size(326, 40);
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1034, 621);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng POS";
            KeyDown += FormPOS_KeyDown;

            panelLeft.ResumeLayout(false);
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}
