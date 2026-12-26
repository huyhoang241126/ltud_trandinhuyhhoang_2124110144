namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label(); lblUser = new Label(); lblPass = new Label();
            txtUsername = new TextBox(); txtPassword = new TextBox();
            btnLogin = new Button(); btnExit = new Button();
            SuspendLayout();
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 22); lblTitle.Size = new Size(440, 40);
            lblTitle.Text = "ĐĂNG NHẬP SAFEFOOD"; lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblUser.AutoSize = true; lblUser.Location = new Point(36, 90); lblUser.Text = "Tên đăng nhập:";
            lblPass.AutoSize = true; lblPass.Location = new Point(36, 136); lblPass.Text = "Mật khẩu:";
            txtUsername.Location = new Point(170, 87); txtUsername.Name = "txtUsername"; txtUsername.Size = new Size(230, 27);
            txtPassword.Location = new Point(170, 133); txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(230, 27); txtPassword.UseSystemPasswordChar = true;
            btnLogin.Location = new Point(170, 190); btnLogin.Name = "btnLogin"; btnLogin.Size = new Size(115, 40); btnLogin.Text = "Đăng nhập";
            btnExit.Location = new Point(290, 190); btnExit.Name = "btnExit"; btnExit.Size = new Size(110, 40); btnExit.Text = "Thoát";
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(440, 270);
            Font = new Font("Segoe UI", 10F);
            Controls.Add(lblTitle); Controls.Add(lblUser); Controls.Add(lblPass);
            Controls.Add(txtUsername); Controls.Add(txtPassword); Controls.Add(btnLogin); Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            ResumeLayout(false); PerformLayout();
        }

        private Label lblTitle, lblUser, lblPass;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnExit;
    }
}
