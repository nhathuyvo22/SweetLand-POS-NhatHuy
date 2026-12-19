using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private int? _selectedUserId = null;

        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            this.BackColor = SweetLandTheme.MilkCream;
            SweetLandTheme.StyleDataGridView(dgvUsers);
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
                ConfigureUserGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureUserGridColumns()
        {
            if (dgvUsers.Columns.Count == 0) return;

            SetColumn("Id", "Mã NV", 10, DataGridViewContentAlignment.MiddleCenter);
            SetColumn("Username", "Tên đăng nhập", 22);
            SetColumn("FullName", "Họ và tên", 30);
            SetColumn("Role", "Vai trò", 20, DataGridViewContentAlignment.MiddleCenter);
            SetColumn("IsActive", "Đang hoạt động", 18, DataGridViewContentAlignment.MiddleCenter);
        }

        private void SetColumn(string name, string header, float fillWeight, DataGridViewContentAlignment? alignment = null)
        {
            var col = dgvUsers.Columns[name];
            if (col == null) return;

            col.HeaderText = header;
            col.FillWeight = fillWeight;
            if (alignment.HasValue)
            {
                col.DefaultCellStyle.Alignment = alignment.Value;
                col.HeaderCell.Style.Alignment = alignment.Value;
            }
        }

        private void dgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvUsers.Rows.Count) return;
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is not UserDto user) return;

            if (!user.IsActive)
            {
                e.CellStyle!.BackColor = ColorTranslator.FromHtml("#F3F4F6");
                e.CellStyle.ForeColor = SweetLandTheme.DangerRed;
            }

            if (dgvUsers.Columns[e.ColumnIndex].Name == "Role")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = user.Role switch
                {
                    "Admin" => ColorTranslator.FromHtml("#7F1D1D"),
                    "Cashier" => ColorTranslator.FromHtml("#0F766E"),
                    "Warehouse" => SweetLandTheme.WarningAmber,
                    _ => SweetLandTheme.CacaoDark
                };
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvUsers.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;

            string role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
            cboRole.SelectedItem = role;
            if (cboRole.SelectedIndex == -1) cboRole.SelectedIndex = 1;

            txtUsername.ReadOnly = true;
            txtUsername.BackColor = ColorTranslator.FromHtml("#F3F4F6");
            txtPassword.Clear();
            txtPassword.Enabled = false;
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            ResetToCreateMode();
            await LoadUsersAsync();
        }

        private void ResetToCreateMode()
        {
            _selectedUserId = null;
            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtUsername.BackColor = Color.White;
            txtFullName.Clear();
            txtPassword.Clear();
            txtPassword.Enabled = true;
            cboRole.SelectedIndex = 1;
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId.HasValue)
            {
                MessageBox.Show("Đang chọn tài khoản có sẵn. Vui lòng bấm 'Làm mới' trước khi tạo tài khoản mới!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetToCreateMode();
                await LoadUsersAsync();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại hoặc dữ liệu không hợp lệ!", "Thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnUpdateInfo_Click(object? sender, EventArgs e)
        {
            if (!_selectedUserId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng để cập nhật!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Họ tên nhân viên không được để trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateDto = new
            {
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId.Value}", updateDto);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thông tin tài khoản thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                string err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Cập nhật thất bại: " + err, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            string username = dgvUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? string.Empty;

            if (MessageBox.Show($"Bạn có chắc chắn muốn đặt lại mật khẩu của '{username}' về '123456'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"users/{id}/reset-password", new { NewPassword = "123456" });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Đã đặt lại mật khẩu cho '{username}' về '123456'!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không thể đặt lại mật khẩu!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            string username = dgvUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? string.Empty;
            bool isActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"].Value ?? true);

            if (string.Equals(username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể tự khóa tài khoản của chính bạn đang đăng nhập!", "Cảnh báo an toàn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string actionText = isActive ? "khóa" : "mở khóa";
            if (MessageBox.Show($"Bạn có chắc chắn muốn {actionText} tài khoản '{username}'?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var res = await ApiClientService.Client.PutAsync($"users/{id}/toggle-lock", null);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show($"Đã {actionText} tài khoản '{username}'!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                string err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Thao tác thất bại: " + err, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public class UserDto
        {
            public int Id { get; set; }
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }
    }
}
