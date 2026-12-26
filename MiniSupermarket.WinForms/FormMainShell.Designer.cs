namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel(); panelTopHeader = new Panel(); panelMainContent = new Panel();
            panelUserFooter = new Panel();
            lblLogo = new Label(); lblTitle = new Label(); lblUserInfo = new Label();
            btnPOS = new Button(); btnCategory = new Button(); btnProduct = new Button();
            btnCustomer = new Button(); btnReports = new Button(); btnUserManage = new Button();
            btnLogout = new Button();
            btnInvoices = new Button();
            SuspendLayout();

            var sidebarColor = UiTheme.PrimaryDark;

            // ---- Các nút điều hướng trên Sidebar ----
            btnInvoices.Name = "btnInvoices"; btnInvoices.Text = "🧾  Quản lý Hóa đơn";
            btnPOS.Name = "btnPOS"; btnPOS.Text = "🛒  Bán hàng (POS)";
            btnCategory.Name = "btnCategory"; btnCategory.Text = "📁  Quản lý Danh mục";
            btnProduct.Name = "btnProduct"; btnProduct.Text = "📦  Quản lý Sản phẩm";
            btnCustomer.Name = "btnCustomer"; btnCustomer.Text = "👥  Quản lý Khách hàng";
            btnReports.Name = "btnReports"; btnReports.Text = "📊  Báo cáo Doanh thu";
            btnUserManage.Name = "btnUserManage"; btnUserManage.Text = "🛡  Quản trị Tài khoản";
            btnLogout.Name = "btnLogout"; btnLogout.Text = "🚪  Đăng xuất";
            foreach (var b in new[] { btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage, btnLogout, btnInvoices })
            {
                b.Dock = DockStyle.Top;
                b.Height = 45;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = UiTheme.PrimaryHover;
                b.BackColor = sidebarColor;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 10.5F);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(18, 0, 0, 0);
                b.Cursor = Cursors.Hand;
                b.UseVisualStyleBackColor = false;
            }
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 45, 45);

            // ---- Logo + footer ----
            lblLogo.Name = "lblLogo"; lblLogo.Text = "🛒 SafeFood POS";
            lblLogo.Dock = DockStyle.Top; lblLogo.Height = 70;
            lblLogo.ForeColor = Color.White; lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Dock = DockStyle.Bottom; panelUserFooter.Height = 60;
            panelUserFooter.Padding = new Padding(0, 8, 0, 8);
            panelUserFooter.BackColor = sidebarColor;
            panelUserFooter.Controls.Add(btnLogout);

            // ---- panelSidebar (thứ tự Add ngược với thứ tự hiển thị vì Dock = Top) ----
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Dock = DockStyle.Left; panelSidebar.Width = 230;
            panelSidebar.BackColor = sidebarColor;
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnInvoices);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);

            // ---- panelTopHeader ----
            lblTitle.Name = "lblTitle"; lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG"; lblTitle.UseMnemonic = false;
            lblTitle.Dock = DockStyle.Fill; lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft; lblTitle.Padding = new Padding(16, 0, 0, 0);
            lblUserInfo.Name = "lblUserInfo"; lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.Dock = DockStyle.Right; lblUserInfo.AutoSize = false; lblUserInfo.Width = 440;
            lblUserInfo.Font = new Font("Segoe UI", 10F); lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.Padding = new Padding(0, 0, 16, 0);

            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Dock = DockStyle.Top; panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);

            // ---- panelMainContent: vùng nhúng động các Form con ----
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);

            // ---- Form: Fill add trước, Top, rồi Left sau cùng (Left được dock đầu tiên => cao hết chiều đứng) ----
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1000, 600);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị SafeFood";
            ResumeLayout(false);
        }

        private Panel panelSidebar, panelTopHeader, panelMainContent, panelUserFooter;
        private Label lblLogo, lblTitle, lblUserInfo;
        private Button btnInvoices, btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage, btnLogout;
    }
}
