namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCategories = new DataGridView();
            pnlInput = new TableLayoutPanel();
            pnlButtons = new FlowLayoutPanel();
            lblId = new Label(); lblName = new Label(); lblDesc = new Label(); lblSearch = new Label();
            txtCategoryId = new TextBox(); txtCategoryName = new TextBox();
            txtDescription = new TextBox(); txtSearch = new TextBox();
            btnLoad = new Button(); btnAdd = new Button(); btnUpdate = new Button();
            btnDelete = new Button(); btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            lblId.AutoSize = true; lblId.Text = "Mã nhóm:";
            lblName.AutoSize = true; lblName.Text = "Tên nhóm:";
            lblDesc.AutoSize = true; lblDesc.Text = "Mô tả:";
            lblSearch.AutoSize = true; lblSearch.Text = "Từ khóa:";
            txtCategoryId.Name = "txtCategoryId"; txtCategoryId.ReadOnly = true; txtCategoryId.Width = 80;
            txtCategoryName.Name = "txtCategoryName"; txtCategoryName.Width = 260;
            txtDescription.Name = "txtDescription"; txtDescription.Width = 260;
            txtSearch.Name = "txtSearch"; txtSearch.Width = 160;

            pnlInput.ColumnCount = 4;
            pnlInput.Dock = DockStyle.Top;
            pnlInput.Height = 120;
            pnlInput.Padding = new Padding(8);
            pnlInput.Controls.Add(lblId, 0, 0);
            pnlInput.Controls.Add(txtCategoryId, 1, 0);
            pnlInput.Controls.Add(lblSearch, 2, 0);
            pnlInput.Controls.Add(txtSearch, 3, 0);
            pnlInput.Controls.Add(lblName, 0, 1);
            pnlInput.Controls.Add(txtCategoryName, 1, 1);
            pnlInput.Controls.Add(lblDesc, 0, 2);
            pnlInput.Controls.Add(txtDescription, 1, 2);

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

            dgvCategories.Name = "dgvCategories";
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(804, 521);
            Controls.Add(dgvCategories);
            Controls.Add(pnlButtons);
            Controls.Add(pnlInput);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Nhóm hàng";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvCategories;
        private TableLayoutPanel pnlInput;
        private FlowLayoutPanel pnlButtons;
        private Label lblId, lblName, lblDesc, lblSearch;
        private TextBox txtCategoryId, txtCategoryName, txtDescription, txtSearch;
        private Button btnLoad, btnAdd, btnUpdate, btnDelete, btnSearch;
    }
}
