using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            SweetLandTheme.StyleDataGridView(dgvDailyOrders);
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client
                    .GetFromJsonAsync<QuickReportDto>($"orders/quick-report?date={dateParam}");

                if (report != null)
                {
                    lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvDailyOrders.DataSource = report.Orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class QuickReportDto
        {
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public string BestSeller { get; set; } = string.Empty;
            public List<DailyOrderItemDto> Orders { get; set; } = new();
        }

        private class DailyOrderItemDto
        {
            public string OrderCode { get; set; } = string.Empty;
            public string CreatedTime { get; set; } = string.Empty;
            public string CashierUsername { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string PaymentMethod { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal FinalAmount { get; set; }
        }
    }
}
