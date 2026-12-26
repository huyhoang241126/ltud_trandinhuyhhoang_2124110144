namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            pnlSearch = new Panel(); pnlDetail = new Panel();
            lblSearch = new Label(); lblFilter = new Label();
            txtSearchBarcode = new TextBox(); cboFilterCategory = new ComboBox();
            btnSearch = new Button(); btnLoad = new Button();
            lblId = new Label(); lblBarcode = new Label(); lblName = new Label(); lblUnit = new Label();
            lblPrice = new Label(); lblStock = new Label(); lblCategory = new Label();
            txtId = new TextBox(); txtBarcode = new TextBox(); txtProductName = new TextBox(); txtUnit = new TextBox();
            nudPrice = new NumericUpDown(); nudStock = new NumericUpDown(); cboCategory = new ComboBox();
            btnAdd = new Button(); btnUpdate = new Button(); btnDelete = new Button(); btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // ---- Thanh tìm kiếm / lọc ----
            lblSearch.AutoSize = true; lblSearch.Location = new Point(12, 20); lblSearch.Text = "Mã vạch / tên:";
            txtSearchBarcode.Name = "txtSearchBarcode"; txtSearchBarcode.Location = new Point(105, 16); txtSearchBarcode.Width = 170;
            lblFilter.AutoSize = true; lblFilter.Location = new Point(295, 20); lblFilter.Text = "Nhóm hàng:";
            cboFilterCategory.Name = "cboFilterCategory"; cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(375, 16); cboFilterCategory.Width = 180;
            btnSearch.Name = "btnSearch"; btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(105, 54); btnSearch.Size = new Size(110, 34);
            btnLoad.Name = "btnLoad"; btnLoad.Text = "Tải lại"; btnLoad.Location = new Point(225, 54); btnLoad.Size = new Size(110, 34);
            pnlSearch.Dock = DockStyle.Top; pnlSearch.Height = 100; pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearchBarcode, lblFilter, cboFilterCategory, btnSearch, btnLoad });

            // ---- Khung chi tiết bên phải ----
            int y = 16;
            void Row(Label lbl, string text, Control ctl, int h = 27)
            {
                lbl.AutoSize = true; lbl.Text = text; lbl.Location = new Point(12, y + 4);
                ctl.Location = new Point(105, y); ctl.Width = 210;
                pnlDetail.Controls.Add(lbl); pnlDetail.Controls.Add(ctl);
                y += 40;
            }
            txtId.Name = "txtId"; txtId.ReadOnly = true;
            txtBarcode.Name = "txtBarcode"; txtProductName.Name = "txtProductName";
            txtUnit.Name = "txtUnit"; txtUnit.Text = "Khay";
            nudPrice.Name = "nudPrice"; nudPrice.Maximum = 100000000; nudPrice.Increment = 1000; nudPrice.ThousandsSeparator = true;
            nudStock.Name = "nudStock"; nudStock.Maximum = 1000000; nudStock.ThousandsSeparator = true;
            cboCategory.Name = "cboCategory"; cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            Row(lblId, "Mã SP:", txtId);
            Row(lblBarcode, "Mã vạch:", txtBarcode);
            Row(lblName, "Tên sản phẩm:", txtProductName);
            Row(lblUnit, "Đơn vị tính:", txtUnit);
            Row(lblPrice, "Đơn giá (đ):", nudPrice);
            Row(lblStock, "Tồn kho:", nudStock);
            Row(lblCategory, "Nhóm hàng:", cboCategory);

            btnAdd.Name = "btnAdd"; btnAdd.Text = "Thêm mới"; btnAdd.Location = new Point(12, y + 8); btnAdd.Size = new Size(150, 34);
            btnUpdate.Name = "btnUpdate"; btnUpdate.Text = "Cập nhật"; btnUpdate.Location = new Point(170, y + 8); btnUpdate.Size = new Size(145, 34);
            btnDelete.Name = "btnDelete"; btnDelete.Text = "Xóa"; btnDelete.Location = new Point(12, y + 50); btnDelete.Size = new Size(150, 34);
            btnClear.Name = "btnClear"; btnClear.Text = "Nhập mới"; btnClear.Location = new Point(170, y + 50); btnClear.Size = new Size(145, 34);
            pnlDetail.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            pnlDetail.Dock = DockStyle.Right; pnlDetail.Width = 340; pnlDetail.BackColor = Color.White;

            // ---- Lưới sản phẩm (chiếm phần còn lại ≈ 68%) ----
            dgvProducts.Name = "dgvProducts"; dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true; dgvProducts.AllowUserToAddRows = false; dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false; dgvProducts.BackgroundColor = Color.White;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1000, 600);
            Controls.Add(dgvProducts);
            Controls.Add(pnlSearch);
            Controls.Add(pnlDetail);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvProducts;
        private Panel pnlSearch, pnlDetail;
        private Label lblSearch, lblFilter, lblId, lblBarcode, lblName, lblUnit, lblPrice, lblStock, lblCategory;
        private TextBox txtSearchBarcode, txtId, txtBarcode, txtProductName, txtUnit;
        private ComboBox cboFilterCategory, cboCategory;
        private NumericUpDown nudPrice, nudStock;
        private Button btnSearch, btnLoad, btnAdd, btnUpdate, btnDelete, btnClear;
    }
}
