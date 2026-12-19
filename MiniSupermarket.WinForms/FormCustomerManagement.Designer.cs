namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCustomers = new DataGridView();
            pnlInput = new TableLayoutPanel();
            pnlButtons = new FlowLayoutPanel();
            lblId = new Label(); lblName = new Label(); lblPhone = new Label(); lblAddress = new Label();
            lblPoints = new Label(); lblRank = new Label(); lblSearch = new Label();
            txtCustomerId = new TextBox(); txtCustomerName = new TextBox(); txtPhoneNumber = new TextBox();
            txtAddress = new TextBox(); txtRewardPoints = new TextBox(); txtSearch = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button(); btnAdd = new Button(); btnUpdate = new Button();
            btnDelete = new Button(); btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            lblId.AutoSize = true; lblId.Text = "Mã KH:";
            lblSearch.AutoSize = true; lblSearch.Text = "Từ khóa (tên/SĐT):";
            lblName.AutoSize = true; lblName.Text = "Họ tên:";
            lblPhone.AutoSize = true; lblPhone.Text = "Số điện thoại:";
            lblAddress.AutoSize = true; lblAddress.Text = "Địa chỉ:";
            lblPoints.AutoSize = true; lblPoints.Text = "Điểm thưởng:";
            lblRank.AutoSize = true; lblRank.Text = "Hạng thẻ:";

            txtCustomerId.Name = "txtCustomerId"; txtCustomerId.ReadOnly = true; txtCustomerId.Width = 80;
            txtCustomerName.Name = "txtCustomerName"; txtCustomerName.Width = 220;
            txtPhoneNumber.Name = "txtPhoneNumber"; txtPhoneNumber.Width = 160;
            txtAddress.Name = "txtAddress"; txtAddress.Width = 300;
            txtRewardPoints.Name = "txtRewardPoints"; txtRewardPoints.Width = 80; txtRewardPoints.Text = "0";
            txtSearch.Name = "txtSearch"; txtSearch.Width = 180;
            cboMembershipRank.Name = "cboMembershipRank"; cboMembershipRank.Width = 120;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;

            pnlInput.ColumnCount = 4;
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Height = 150;
            pnlInput.Padding = new Padding(8);
            pnlInput.Controls.Add(lblId, 0, 0);
            pnlInput.Controls.Add(txtCustomerId, 1, 0);
            pnlInput.Controls.Add(lblSearch, 2, 0);
            pnlInput.Controls.Add(txtSearch, 3, 0);
            pnlInput.Controls.Add(lblName, 0, 1);
            pnlInput.Controls.Add(txtCustomerName, 1, 1);
            pnlInput.Controls.Add(lblPhone, 2, 1);
            pnlInput.Controls.Add(txtPhoneNumber, 3, 1);
            pnlInput.Controls.Add(lblAddress, 0, 2);
            pnlInput.Controls.Add(txtAddress, 1, 2);
            pnlInput.Controls.Add(lblPoints, 2, 2);
            pnlInput.Controls.Add(txtRewardPoints, 3, 2);
            pnlInput.Controls.Add(lblRank, 0, 3);
            pnlInput.Controls.Add(cboMembershipRank, 1, 3);

            btnLoad.Name = "btnLoad"; btnLoad.Text = "Tải lại"; btnLoad.Width = 80;
            btnAdd.Name = "btnAdd"; btnAdd.Text = "Thêm mới"; btnAdd.Width = 80;
            btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Cập nhật"; btnUpdate.Width = 80;
            btnDelete.Name = "btnDelete"; btnDelete.Text = "Xóa"; btnDelete.Width = 80;
            btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Width = 80;
            pnlButtons.Dock = DockStyle.Top;
            pnlButtons.Height = 44;
            pnlButtons.Padding = new Padding(8, 6, 0, 0);
            pnlButtons.Controls.Add(btnLoad);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnUpdate);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnSearch);

            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(944, 561);
            Controls.Add(dgvCustomers);
            Controls.Add(pnlButtons);
            Controls.Add(pnlInput);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Khách hàng thân thiết";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvCustomers;
        private TableLayoutPanel pnlInput;
        private FlowLayoutPanel pnlButtons;
        private Label lblId, lblName, lblPhone, lblAddress, lblPoints, lblRank, lblSearch;
        private TextBox txtCustomerId, txtCustomerName, txtPhoneNumber, txtAddress, txtRewardPoints, txtSearch;
        private ComboBox cboMembershipRank;
        private Button btnLoad, btnAdd, btnUpdate, btnDelete, btnSearch;
    }
}
