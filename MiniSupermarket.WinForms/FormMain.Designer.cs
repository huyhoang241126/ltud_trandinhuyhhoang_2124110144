namespace MiniSupermarket.WinForms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label(); lblWelcome = new Label();
            btnCategory = new Button(); btnCustomer = new Button(); btnLogout = new Button();
            SuspendLayout();
            lblTitle.Dock = DockStyle.Top; lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Height = 60; lblTitle.Name = "lblTitle"; lblTitle.Text = "HỆ THỐNG QUẢN LÝ SAFEFOOD";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Location = new Point(20, 65); lblWelcome.Name = "lblWelcome"; lblWelcome.Size = new Size(480, 23);
            btnCategory.Location = new Point(50, 105); btnCategory.Name = "btnCategory";
            btnCategory.Size = new Size(200, 50); btnCategory.Text = "Quản lý Nhóm hàng";
            btnCustomer.Location = new Point(270, 105); btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(200, 50); btnCustomer.Text = "Quản lý Khách hàng";
            btnLogout.Location = new Point(160, 175); btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 40); btnLogout.Text = "Đăng xuất";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(520, 240);
            Controls.Add(btnLogout); Controls.Add(btnCustomer); Controls.Add(btnCategory);
            Controls.Add(lblWelcome); Controls.Add(lblTitle);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SafeFood - Quản lý bán hàng Thịt sạch & Trứng tươi";
            ResumeLayout(false);
        }

        private Label lblTitle, lblWelcome;
        private Button btnCategory, btnCustomer, btnLogout;
    }
}
