namespace MiniSupermarket.WinForms
{
    /// <summary>Màn hình chính: hiển thị người dùng, phân quyền menu theo vai trò, đăng xuất.</summary>
    public partial class FormMain : Form
    {
        /// <summary>true nếu người dùng bấm Đăng xuất (để Program quay lại màn hình đăng nhập).</summary>
        public bool LoggedOut { get; private set; }

        public FormMain()
        {
            InitializeComponent();

            lblWelcome.Text = $"Xin chào, {Session.FullName}  |  Vai trò: {Session.Role}";

            // Phân cấp: chỉ bật phân hệ mà vai trò được phép dùng
            btnCategory.Enabled = Session.CanManageCategories;
            btnCustomer.Enabled = Session.CanManageCustomers;

            btnCategory.Click += (_, _) => new FormCategoryManagement().ShowDialog(this);
            btnCustomer.Click += (_, _) => new FormCustomerManagement().ShowDialog(this);
            btnLogout.Click += (_, _) => Logout();
        }

        private async void Logout()
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { await ApiClient.Http.PostAsync("auth/logout", null); } catch { /* bỏ qua lỗi mạng */ }
            Session.Clear();
            LoggedOut = true;
            Close();
        }
    }
}
