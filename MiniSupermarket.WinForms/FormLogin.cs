using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>Màn hình đăng nhập - gọi POST /api/auth/login.</summary>
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            lblTitle.ForeColor = UiTheme.Primary;
            AcceptButton = btnLogin;
            CancelButton = btnExit;
            btnLogin.Click += async (_, _) => await LoginAsync();
            btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!");
                return;
            }
            btnLogin.Enabled = false;
            try
            {
                var res = await ApiClient.Http.PostAsJsonAsync("auth/login",
                    new { username = txtUsername.Text.Trim(), password = txtPassword.Text });
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Đăng nhập thất bại");
                    return;
                }
                var result = await res.Content.ReadFromJsonAsync<LoginResult>(ApiClient.Json);
                if (result == null) return;
                Session.Start(result);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
            finally { btnLogin.Enabled = true; }
        }
    }
}
