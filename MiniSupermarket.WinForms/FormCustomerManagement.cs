
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Khởi tạo HttpClient kết nối đến Web API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7122/api/")
        };

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.Items.AddRange(new string[]
                {
                    "Chuẩn",
                    "Bạc",
                    "Vàng",
                    "Bạch Kim"
                });

            cboMembershipRank.SelectedIndex = 0;
            // Sự kiện Form
            this.Load += FormCustomerManagement_Load;

            // Sự kiện DataGridView
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // Sự kiện các nút
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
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
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7122/api/")
            };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }


        private async Task LoadCustomersAsync()
        {
            try
            {
                // Gọi API GET lấy danh sách khách hàng
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");

                // Hiển thị dữ liệu lên DataGridView
                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }


        // Sự kiện chọn một dòng trong DataGridView
        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? "";
            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            string rank = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";

            cboMembershipRank.SelectedItem = rank;

            if (cboMembershipRank.SelectedIndex == -1)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        // Sự kiện nút Thêm
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!");
                    return;
                }

                if (!int.TryParse(txtRewardPoints.Text, out int points))
                {
                    MessageBox.Show("Điểm tích lũy phải là số nguyên!");
                    return;
                }

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show("Thêm khách hàng thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Sự kiện nút Cập nhật
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!");
                    return;
                }

                if (!int.TryParse(txtRewardPoints.Text, out int points))
                {
                    MessageBox.Show("Điểm tích lũy phải là số nguyên!");
                    return;
                }

                var updatedCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync(
                    $"customers/{id}", updatedCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Sự kiện nút Xóa
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách hàng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;

                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Sự kiện nút Tìm kiếm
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

                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>(url);

                dgvCustomers.DataSource = customers;

                if (customers == null || customers.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy khách hàng phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {

        }
    }
}
