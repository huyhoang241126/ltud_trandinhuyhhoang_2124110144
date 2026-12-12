namespace MiniSupermarket.WinForms
{
    // Form menu chính: mở 2 phân hệ Nhóm hàng và Khách hàng
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Text = $"SafeFood - Mini SuperMarket - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new FormCategoryManagement().Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new FormCustomerManagement().Show();
        }

        // Đăng xuất: xóa Token + Role trong SessionManager, đóng các form con rồi quay về FormLogin
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentRole = string.Empty;

            // Đóng các form quản lý đang mở (Nhóm hàng, Khách hàng)
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
            {
                if (f is FormCategoryManagement || f is FormCustomerManagement) f.Close();
            }

            // Retry = báo cho FormLogin biết đây là đăng xuất (hiện lại màn hình đăng nhập) chứ không phải thoát ứng dụng
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
