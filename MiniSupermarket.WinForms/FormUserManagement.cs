using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Quản trị tài khoản & phân quyền - CHỈ Admin (API /api/users cũng chỉ cho Admin).</summary>
    public partial class FormUserManagement : Form
    {
        private const string DefaultPassword = "123456";

        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            Load += async (_, _) => await LoadUsersAsync();
            btnReload.Click += async (_, _) => await LoadUsersAsync();
            btnAddUser.Click += async (_, _) => await AddUserAsync();
            btnResetPassword.Click += async (_, _) => await ResetPasswordAsync();
            btnToggleLock.Click += async (_, _) => await ToggleLockAsync();
            // Tô xám tài khoản đang bị khóa
            dgvUsers.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewRow row in dgvUsers.Rows)
                    if (row.DataBoundItem is UserDto { IsActive: false })
                        row.DefaultCellStyle.ForeColor = Color.Gray;
            };
        }

        private UserDto? Selected => dgvUsers.CurrentRow?.DataBoundItem as UserDto;

        private async Task LoadUsersAsync()
        {
            try
            {
                dgvUsers.DataSource = await ApiClient.Http.GetFromJsonAsync<List<UserDto>>("users", ApiClient.Json);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private async Task AddUserAsync()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };
            var res = await ApiClient.Http.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear(); txtPassword.Clear(); txtFullName.Clear();
            }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Đặt lại mật khẩu: dùng mật khẩu đang gõ ở ô "Mật khẩu", để trống thì về mặc định 123456
        private async Task ResetPasswordAsync()
        {
            if (Selected is not { } user) { MessageBox.Show("Hãy chọn một tài khoản trong danh sách!"); return; }
            var newPass = string.IsNullOrWhiteSpace(txtPassword.Text) ? DefaultPassword : txtPassword.Text.Trim();
            if (MessageBox.Show($"Đặt lại mật khẩu của '{user.Username}' thành \"{newPass}\"?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var res = await ApiClient.Http.PutAsJsonAsync($"users/{user.UserId}/reset-password", new { NewPassword = newPass });
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã đặt lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Clear();
            }
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task ToggleLockAsync()
        {
            if (Selected is not { } user) { MessageBox.Show("Hãy chọn một tài khoản trong danh sách!"); return; }
            var action = user.IsActive ? "KHÓA" : "MỞ KHÓA";
            if (MessageBox.Show($"Bạn muốn {action} tài khoản '{user.Username}'?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var res = await ApiClient.Http.PutAsync($"users/{user.UserId}/toggle-lock", null);
            if (res.IsSuccessStatusCode) await LoadUsersAsync();
            else MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
