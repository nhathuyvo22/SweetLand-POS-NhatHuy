namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelFilter = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private TableLayoutPanel tlpKpis = null!;
        private Panel panelOrders = null!;
        private Label lblOrdersTitle = null!;
        private Label lblTotalOrders = null!;
        private Panel panelRevenue = null!;
        private Label lblRevenueTitle = null!;
        private Label lblTotalRevenue = null!;
        private Panel panelBestSeller = null!;
        private Label lblBestSellerTitle = null!;
        private Label lblBestSeller = null!;
        private DataGridView dgvDailyOrders = null!;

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
            panelFilter = new Panel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            tlpKpis = new TableLayoutPanel();
            panelOrders = new Panel();
            lblOrdersTitle = new Label();
            lblTotalOrders = new Label();
            panelRevenue = new Panel();
            lblRevenueTitle = new Label();
            lblTotalRevenue = new Label();
            panelBestSeller = new Panel();
            lblBestSellerTitle = new Label();
            lblBestSeller = new Label();
            dgvDailyOrders = new DataGridView();

            panelFilter.SuspendLayout();
            tlpKpis.SuspendLayout();
            panelOrders.SuspendLayout();
            panelRevenue.SuspendLayout();
            panelBestSeller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDailyOrders).BeginInit();
            SuspendLayout();

            // panelFilter
            panelFilter.BackColor = SweetLandTheme.IvoryWhite;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 64;
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(lblDate);

            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDate.Location = new Point(20, 21);
            lblDate.Text = "Chọn ngày báo cáo:";

            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(180, 17);
            dtpReportDate.Size = new Size(160, 26);

            btnRunReport.BackColor = SweetLandTheme.CacaoDark;
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRunReport.ForeColor = SweetLandTheme.IvoryWhite;
            btnRunReport.Location = new Point(360, 14);
            btnRunReport.Size = new Size(150, 34);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            // tlpKpis
            tlpKpis.ColumnCount = 3;
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpKpis.Controls.Add(panelOrders, 0, 0);
            tlpKpis.Controls.Add(panelRevenue, 1, 0);
            tlpKpis.Controls.Add(panelBestSeller, 2, 0);
            tlpKpis.Dock = DockStyle.Top;
            tlpKpis.Height = 180;
            tlpKpis.Padding = new Padding(16);
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // KPI 1: Orders
            ConfigureKpiCard(panelOrders, lblOrdersTitle, lblTotalOrders,
                SweetLandTheme.CacaoDark, "TỔNG SỐ HÓA ĐƠN", "0");

            // KPI 2: Revenue
            ConfigureKpiCard(panelRevenue, lblRevenueTitle, lblTotalRevenue,
                SweetLandTheme.SuccessGreen, "TỔNG DOANH THU", "0 đ");

            // KPI 3: BestSeller
            ConfigureKpiCard(panelBestSeller, lblBestSellerTitle, lblBestSeller,
                SweetLandTheme.StrawberryPastel, "MẶT HÀNG BÁN CHẠY NHẤT", "Chưa có dữ liệu");
            lblBestSellerTitle.ForeColor = SweetLandTheme.CacaoDark;
            lblBestSeller.ForeColor = SweetLandTheme.CacaoDark;
            lblBestSeller.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            // dgvDailyOrders
            dgvDailyOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDailyOrders.Dock = DockStyle.Fill;

            // FormQuickReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SweetLandTheme.MilkCream;
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvDailyOrders);
            Controls.Add(tlpKpis);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tlpKpis.ResumeLayout(false);
            panelOrders.ResumeLayout(false);
            panelRevenue.ResumeLayout(false);
            panelBestSeller.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDailyOrders).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureKpiCard(Panel card, Label titleLabel, Label valueLabel, Color bgColor, string title, string initialValue)
        {
            card.BackColor = bgColor;
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(8);
            card.Padding = new Padding(16);

            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Height = 32;
            titleLabel.Text = title;

            valueLabel.Dock = DockStyle.Fill;
            valueLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            valueLabel.ForeColor = Color.White;
            valueLabel.Text = initialValue;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
        }
    }
}
