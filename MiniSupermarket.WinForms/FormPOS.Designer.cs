namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCart = new DataGridView();
            var pnlCart = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 0, 12), BackColor = Color.White };
            pnlTop = new Panel(); pnlRight = new Panel();
            lblBarcode = new Label(); lblPhone = new Label(); lblCustomerName = new Label();
            txtBarcode = new TextBox(); txtCustomerPhone = new TextBox();
            lblTotalCaption = new Label(); lblTotalAmount = new Label();
            lblCashCaption = new Label(); txtCashReceived = new TextBox();
            lblChangeCaption = new Label(); lblChange = new Label();
            btnCheckout = new Button(); btnRemoveItem = new Button(); btnClearCart = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // ---- Thanh trên: mã vạch + khách hàng ----
            lblBarcode.AutoSize = true; lblBarcode.Location = new Point(12, 10);
            lblBarcode.Text = "Quét mã vạch rồi nhấn Enter:";
            txtBarcode.Name = "txtBarcode"; txtBarcode.Location = new Point(12, 34);
            txtBarcode.Width = 300; txtBarcode.Font = new Font("Segoe UI", 14F);
            lblPhone.AutoSize = true; lblPhone.Location = new Point(340, 10);
            lblPhone.Text = "SĐT khách hàng (Enter để tra cứu):";
            txtCustomerPhone.Name = "txtCustomerPhone"; txtCustomerPhone.Location = new Point(340, 34);
            txtCustomerPhone.Width = 200; txtCustomerPhone.Font = new Font("Segoe UI", 14F);
            lblCustomerName.Name = "lblCustomerName"; lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(560, 38);
            lblCustomerName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCustomerName.Text = "Khách vãng lai";

            pnlTop.Dock = DockStyle.Top; pnlTop.Height = 84; pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblBarcode); pnlTop.Controls.Add(txtBarcode);
            pnlTop.Controls.Add(lblPhone); pnlTop.Controls.Add(txtCustomerPhone);
            pnlTop.Controls.Add(lblCustomerName);

            // ---- Cột phải: tổng tiền, tiền khách đưa, tiền thối, nút ----
            lblTotalCaption.AutoSize = true; lblTotalCaption.Location = new Point(16, 10);
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblTotalCaption.Text = "TỔNG CỘNG";
            lblTotalAmount.Name = "lblTotalAmount"; lblTotalAmount.Location = new Point(16, 40);
            lblTotalAmount.Size = new Size(296, 50); lblTotalAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.Firebrick; lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            lblTotalAmount.Text = "0 đ";

            lblCashCaption.AutoSize = true; lblCashCaption.Location = new Point(16, 110);
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblCashCaption.Text = "Tiền khách đưa";
            txtCashReceived.Name = "txtCashReceived"; txtCashReceived.Location = new Point(16, 134);
            txtCashReceived.Size = new Size(296, 36); txtCashReceived.Font = new Font("Segoe UI", 16F);
            txtCashReceived.TextAlign = HorizontalAlignment.Right;

            lblChangeCaption.AutoSize = true; lblChangeCaption.Location = new Point(16, 190);
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblChangeCaption.Text = "Tiền thối lại";
            lblChange.Name = "lblChange"; lblChange.Location = new Point(16, 214);
            lblChange.Size = new Size(296, 40); lblChange.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblChange.TextAlign = ContentAlignment.MiddleRight; lblChange.Text = "0 đ";

            btnCheckout.Name = "btnCheckout"; btnCheckout.Location = new Point(16, 280); btnCheckout.Size = new Size(296, 56);
            btnCheckout.Text = "THANH TOÁN"; btnCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCheckout.BackColor = Color.FromArgb(39, 153, 98); btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat; btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.UseVisualStyleBackColor = false;
            btnRemoveItem.Name = "btnRemoveItem"; btnRemoveItem.Location = new Point(16, 350); btnRemoveItem.Size = new Size(296, 36);
            btnRemoveItem.Text = "Xóa dòng đang chọn";
            btnClearCart.Name = "btnClearCart"; btnClearCart.Location = new Point(16, 396); btnClearCart.Size = new Size(296, 36);
            btnClearCart.Text = "Hủy toàn bộ giỏ hàng";

            pnlRight.Dock = DockStyle.Right; pnlRight.Width = 330; pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(lblTotalCaption); pnlRight.Controls.Add(lblTotalAmount);
            pnlRight.Controls.Add(lblCashCaption); pnlRight.Controls.Add(txtCashReceived);
            pnlRight.Controls.Add(lblChangeCaption); pnlRight.Controls.Add(lblChange);
            pnlRight.Controls.Add(btnCheckout); pnlRight.Controls.Add(btnRemoveItem); pnlRight.Controls.Add(btnClearCart);

            // ---- Lưới giỏ hàng ----
            dgvCart.Name = "dgvCart"; dgvCart.Dock = DockStyle.Fill;
            dgvCart.AllowUserToAddRows = false; dgvCart.AllowUserToDeleteRows = false;
            dgvCart.RowHeadersVisible = false; dgvCart.BackgroundColor = Color.White;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.Font = new Font("Segoe UI", 11F);

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1000, 600);
            pnlCart.Controls.Add(dgvCart);
            Controls.Add(pnlCart);
            Controls.Add(pnlTop);
            Controls.Add(pnlRight);
            Name = "FormPOS";
            Text = "Bán hàng (POS)";
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
        }

        private DataGridView dgvCart;
        private Panel pnlTop, pnlRight;
        private Label lblBarcode, lblPhone, lblCustomerName, lblTotalCaption, lblTotalAmount, lblCashCaption, lblChangeCaption, lblChange;
        private TextBox txtBarcode, txtCustomerPhone, txtCashReceived;
        private Button btnCheckout, btnRemoveItem, btnClearCart;
    }
}
