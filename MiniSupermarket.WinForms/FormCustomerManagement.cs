using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn",
                "Bạc",
                "Vàng",
                "Kim Cương"
            });
            cboMembershipRank.SelectedIndex = 0;
        }

        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            this.BackColor = SweetLandTheme.MilkCream;
            SweetLandTheme.StyleDataGridView(dgvCustomers);

            bool isAdmin = SessionManager.CurrentRole == "Admin";
            bool isCashier = SessionManager.CurrentRole == "Cashier";

            if (isAdmin)
            {
                btnAdd.Visible = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                nudRewardPoints.Enabled = true;
                cboMembershipRank.Enabled = true;
            }
            else if (isCashier)
            {
                btnAdd.Visible = true;
                btnUpdate.Visible = true;
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Visible = false;
                nudRewardPoints.Enabled = false;
                cboMembershipRank.Enabled = false;
            }
            else
            {
                btnAdd.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                nudRewardPoints.Enabled = false;
                cboMembershipRank.Enabled = false;
            }

            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
                ConfigureCustomerGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureCustomerGridColumns()
        {
            if (dgvCustomers.Columns.Count == 0) return;

            SetColumn("CustomerId", "Mã KH", 10);
            SetColumn("CustomerName", "Họ và tên", 22);
            SetColumn("PhoneNumber", "Số điện thoại", 16);
            SetColumn("Address", "Địa chỉ", 26);
            SetColumn("RewardPoints", "Điểm tích lũy", 13, format: "N0", alignment: DataGridViewContentAlignment.MiddleRight);
            SetColumn("MembershipRank", "Hạng thẻ", 13, alignment: DataGridViewContentAlignment.MiddleCenter);
        }

        private void SetColumn(string name, string header, float fillWeight, string? format = null, DataGridViewContentAlignment? alignment = null)
        {
            var col = dgvCustomers.Columns[name];
            if (col == null) return;

            col.HeaderText = header;
            col.FillWeight = fillWeight;
            if (!string.IsNullOrEmpty(format))
            {
                col.DefaultCellStyle.Format = format;
            }
            if (alignment.HasValue)
            {
                col.DefaultCellStyle.Alignment = alignment.Value;
                col.HeaderCell.Style.Alignment = alignment.Value;
            }
        }

        private void dgvCustomers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCustomers.Columns[e.ColumnIndex].Name != "MembershipRank") return;

            string rank = e.Value?.ToString() ?? string.Empty;
            e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            e.CellStyle.ForeColor = rank switch
            {
                "Vàng" => SweetLandTheme.WarningAmber,
                "Bạc" => ColorTranslator.FromHtml("#475569"),
                "Kim Cương" => ColorTranslator.FromHtml("#2563EB"),
                _ => SweetLandTheme.CacaoDark
            };
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();
            await LoadCustomersAsync();
        }

        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
            nudRewardPoints.Value = Convert.ToDecimal(row.Cells["RewardPoints"].Value ?? 0);

            string rank = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            cboMembershipRank.SelectedItem = rank;
            if (cboMembershipRank.SelectedIndex == -1)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm khách hàng thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var updatedCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                var response = await ApiClientService.Client.PutAsJsonAsync($"customers/{id}", updatedCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách hàng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No) return;

                var response = await ApiClientService.Client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                string keyword = txtKeyword.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    await LoadCustomersAsync();
                    return;
                }

                string url = $"customers/search?keyword={Uri.EscapeDataString(keyword)}";
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(url);
                dgvCustomers.DataSource = customers;
                ConfigureCustomerGridColumns();

                if (customers == null || customers.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            nudRewardPoints.Value = 0;
            cboMembershipRank.SelectedIndex = 0;
        }

        public class CustomerDto
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string? Address { get; set; }
            public int RewardPoints { get; set; }
            public string MembershipRank { get; set; } = "Chuẩn";
        }
    }
}
