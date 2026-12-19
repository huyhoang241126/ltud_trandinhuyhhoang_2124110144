namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            pnlInput = new Panel(); pnlButtons = new FlowLayoutPanel();
            lblUsername = new Label(); lblFullName = new Label(); lblPassword = new Label(); lblRole = new Label();
            txtUsername = new TextBox(); txtFullName = new TextBox(); txtPassword = new TextBox();
            cboRole = new ComboBox();
            btnAddUser = new Button(); btnResetPassword = new Button(); btnToggleLock = new Button(); btnReload = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            lblUsername.AutoSize = true; lblUsername.Location = new Point(14, 18); lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Name = "txtUsername"; txtUsername.Location = new Point(115, 14); txtUsername.Width = 200;
            lblFullName.AutoSize = true; lblFullName.Location = new Point(340, 18); lblFullName.Text = "Họ và tên:";
            txtFullName.Name = "txtFullName"; txtFullName.Location = new Point(415, 14); txtFullName.Width = 240;
            lblPassword.AutoSize = true; lblPassword.Location = new Point(14, 58); lblPassword.Text = "Mật khẩu:";
            txtPassword.Name = "txtPassword"; txtPassword.Location = new Point(115, 54); txtPassword.Width = 200;
            txtPassword.UseSystemPasswordChar = true;
            lblRole.AutoSize = true; lblRole.Location = new Point(340, 58); lblRole.Text = "Vai trò:";
            cboRole.Name = "cboRole"; cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(415, 54); cboRole.Width = 160;
            pnlInput.Dock = DockStyle.Top; pnlInput.Height = 96; pnlInput.BackColor = Color.White;
            pnlInput.Controls.AddRange(new Control[] { lblUsername, txtUsername, lblFullName, txtFullName, lblPassword, txtPassword, lblRole, cboRole });

            btnAddUser.Name = "btnAddUser"; btnAddUser.Text = "Thêm tài khoản"; btnAddUser.Size = new Size(130, 32);
            btnResetPassword.Name = "btnResetPassword"; btnResetPassword.Text = "Đặt lại mật khẩu"; btnResetPassword.Size = new Size(140, 32);
            btnToggleLock.Name = "btnToggleLock"; btnToggleLock.Text = "Khóa / Mở khóa"; btnToggleLock.Size = new Size(130, 32);
            btnReload.Name = "btnReload"; btnReload.Text = "Tải lại"; btnReload.Size = new Size(90, 32);
            pnlButtons.Dock = DockStyle.Top; pnlButtons.Height = 46; pnlButtons.Padding = new Padding(10, 6, 0, 0);
            pnlButtons.BackColor = Color.White;
            pnlButtons.Controls.AddRange(new Control[] { btnAddUser, btnResetPassword, btnToggleLock, btnReload });

            dgvUsers.Name = "dgvUsers"; dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true; dgvUsers.AllowUserToAddRows = false; dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.RowHeadersVisible = false; dgvUsers.BackgroundColor = Color.White;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1000, 600);
            Controls.Add(dgvUsers);
            Controls.Add(pnlButtons);
            Controls.Add(pnlInput);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản & Phân quyền";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvUsers;
        private Panel pnlInput;
        private FlowLayoutPanel pnlButtons;
        private Label lblUsername, lblFullName, lblPassword, lblRole;
        private TextBox txtUsername, txtFullName, txtPassword;
        private ComboBox cboRole;
        private Button btnAddUser, btnResetPassword, btnToggleLock, btnReload;
    }
}
