using System;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7122/api/")
        };

        public FormLogin()
        {
            InitializeComponent();
            this.AcceptButton = btgLogin;
        }

        private void FormLogin_Load(object? sender, EventArgs e)
        {
            txtUser.Focus();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void Input_TextChanged(object? sender, EventArgs e)
        {
            if (lblError.Visible)
            {
                lblError.Visible = false;
                lblError.Text = string.Empty;
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            btgLogin.Enabled = false;
            btgLogin.Text = "Đang xác thực...";

            try
            {
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = doc.RootElement.TryGetProperty("username", out var un)
                        ? (un.GetString() ?? username)
                        : username;
                    SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fn)
                        ? (fn.GetString() ?? string.Empty)
                        : string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    ApiClientService.SetToken(SessionManager.JwtToken);

                    FormMainShell mainForm = new FormMainShell();
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    ShowError("Sai tài khoản hoặc mật khẩu!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi kết nối đến Server: " + ex.Message);
            }
            finally
            {
                btgLogin.Enabled = true;
                btgLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            }
        }
    }
}
