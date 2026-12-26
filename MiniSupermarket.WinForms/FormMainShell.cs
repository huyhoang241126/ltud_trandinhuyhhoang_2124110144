namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Buổi 4 - Khung giao diện đơn (Single-Form Shell): Sidebar trái + Header + vùng nhúng Form con,
    /// phân quyền Admin / Cashier / Warehouse. Thay thế FormMain của Buổi 3.
    /// </summary>
    public partial class FormMainShell : Form
    {
        private static readonly Color SidebarColor = UiTheme.PrimaryDark;
        private static readonly Color ActiveColor = UiTheme.Primary;

        // Form con đang được hiển thị trong panelMainContent
        private Form? _activeForm = null;

        /// <summary>true nếu người dùng bấm Đăng xuất (để Program quay lại màn hình đăng nhập).</summary>
        public bool LoggedOut { get; private set; }

        public FormMainShell()
        {
            InitializeComponent();

            btnPOS.Click += btnPOS_Click;
            btnCategory.Click += btnCategory_Click;
            btnProduct.Click += btnProduct_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnReports.Click += btnReports_Click;
            btnInvoices.Click += (_, _) => OpenChildForm(new FormInvoices(), "QUẢN LÝ HÓA ĐƠN BÁN HÀNG", btnInvoices);
            btnUserManage.Click += btnUserManage_Click;
            btnLogout.Click += btnLogout_Click;
            Load += FormMainShell_Load;
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Thông tin phiên đăng nhập
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentFullName} ({SessionManager.CurrentUsername}) | Vai trò: [{SessionManager.CurrentRole}]";

            // 2. Phân quyền giao diện theo vai trò (lớp bảo vệ thứ nhất: ẩn nút)
            ApplyRolePermissions(SessionManager.CurrentRole);

            // 3. Mở màn hình mặc định của vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        // ================= NHÚNG FORM CON ĐỘNG =================

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng form con cũ để giải phóng bộ nhớ
            _activeForm?.Close();

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;                        // không còn là cửa sổ độc lập
            childForm.FormBorderStyle = FormBorderStyle.None;  // bỏ viền + thanh tiêu đề
            childForm.Dock = DockStyle.Fill;                   // tràn vùng panelMainContent
            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            UiTheme.Apply(childForm);
            childForm.Show();
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
                if (ctrl is Button btn) btn.BackColor = SidebarColor;
            activeButton.BackColor = ActiveColor;
        }

        // ================= PHÂN QUYỀN =================

        /// <summary>Lớp 1: ẩn / hiện nút theo vai trò.</summary>
        private void ApplyRolePermissions(string role)
        {
            var (pos, category, product, customer, reports, users) = role.ToUpperInvariant() switch
            {
                "ADMIN"     => (true,  true,  true,  true,  true,  true),   // toàn quyền
                "CASHIER"   => (true,  true,  true,  true,  false, false),  // POS + Danh mục + Sản phẩm + Khách hàng
                "WAREHOUSE" => (true,  true,  true,  false, false, false),  // POS + Danh mục + Sản phẩm
                _           => (false, false, false, false, false, false)   // vai trò lạ: không cấp quyền gì
            };
            btnPOS.Visible = pos;
            btnInvoices.Visible = pos;   // ai bán hàng thì xem được hóa đơn
            btnCategory.Visible = category;
            btnProduct.Visible = product;
            btnCustomer.Visible = customer;
            btnReports.Visible = reports;
            btnUserManage.Visible = users;
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN": btnCategory_Click(btnCategory, EventArgs.Empty); break;
                case "CASHIER": btnPOS_Click(btnPOS, EventArgs.Empty); break;
                case "WAREHOUSE": btnProduct_Click(btnProduct, EventArgs.Empty); break;
                default:
                    MessageBox.Show("Tài khoản chưa được cấp vai trò hợp lệ!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Session.Clear();
                    LoggedOut = true;
                    BeginInvoke(new Action(Close));
                    break;
            }
        }

        /// <summary>Lớp 2: kiểm tra lại quyền ngay trong sự kiện bấm nút (phòng khi nút bị bật nhầm).</summary>
        private static bool Allow(bool allowed, string message)
        {
            if (allowed) return true;
            MessageBox.Show(message, "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        // ================= SỰ KIỆN CÁC NÚT SIDEBAR =================

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanManageCategories, "Bạn không có quyền quản lý nhóm hàng!")) return;
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanUsePOS, "Bạn không có quyền sử dụng quầy bán hàng!")) return;
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanManageProducts, "Bạn không có quyền quản lý sản phẩm & kho hàng!")) return;
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanManageCustomers, "Bạn không có quyền quản lý khách hàng!")) return;
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanViewReports, "Bạn không có quyền xem dữ liệu tài chính của siêu thị!")) return;
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!Allow(Session.CanManageUsers, "Bạn không có quyền quản trị tài khoản!")) return;
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private async void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try { await ApiClient.Http.PostAsync("auth/logout", null); } catch { /* bỏ qua lỗi mạng */ }
            Session.Clear();   // xóa token + vai trò => SessionManager cũng trống theo
            LoggedOut = true;
            Close();
        }
    }
}
