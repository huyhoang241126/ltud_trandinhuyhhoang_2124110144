namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel(); lblDate = new Label();
            dtpReportDate = new DateTimePicker(); btnRunReport = new Button();
            tblKpi = new TableLayoutPanel();
            pnlOrders = new Panel(); pnlRevenue = new Panel(); pnlBest = new Panel();
            lblOrdersCaption = new Label(); lblTotalOrders = new Label();
            lblRevenueCaption = new Label(); lblTotalRevenue = new Label();
            lblBestCaption = new Label(); lblBestSeller = new Label();
            SuspendLayout();

            // ---- Thanh chọn ngày ----
            lblDate.AutoSize = true; lblDate.Location = new Point(16, 21); lblDate.Text = "Ngày báo cáo:";
            dtpReportDate.Name = "dtpReportDate"; dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(110, 17); dtpReportDate.Width = 130;
            btnRunReport.Name = "btnRunReport"; btnRunReport.Text = "Xem báo cáo";
            btnRunReport.Location = new Point(255, 15); btnRunReport.Size = new Size(120, 30);
            pnlTop.Dock = DockStyle.Top; pnlTop.Height = 60; pnlTop.BackColor = Color.White;
            pnlTop.Controls.AddRange(new Control[] { lblDate, dtpReportDate, btnRunReport });

            // ---- 3 thẻ KPI ----
            void Card(Panel card, Label caption, Label value, string captionText, Color color, float valueSize)
            {
                caption.Dock = DockStyle.Top; caption.Height = 40; caption.Text = captionText;
                caption.ForeColor = Color.White; caption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                caption.TextAlign = ContentAlignment.BottomCenter;
                value.Dock = DockStyle.Fill; value.Text = "-";
                value.ForeColor = Color.White; value.Font = new Font("Segoe UI", valueSize, FontStyle.Bold);
                value.TextAlign = ContentAlignment.MiddleCenter;
                card.Dock = DockStyle.Fill; card.BackColor = color; card.Margin = new Padding(8);
                card.Controls.Add(value); card.Controls.Add(caption);
            }
            lblTotalOrders.Name = "lblTotalOrders"; lblTotalRevenue.Name = "lblTotalRevenue"; lblBestSeller.Name = "lblBestSeller";
            Card(pnlOrders, lblOrdersCaption, lblTotalOrders, "TỔNG SỐ HÓA ĐƠN", Color.FromArgb(41, 100, 180), 28F);
            Card(pnlRevenue, lblRevenueCaption, lblTotalRevenue, "TỔNG DOANH THU", Color.FromArgb(39, 153, 98), 24F);
            Card(pnlBest, lblBestCaption, lblBestSeller, "MẶT HÀNG BÁN CHẠY NHẤT", Color.FromArgb(230, 126, 34), 14F);

            tblKpi.Dock = DockStyle.Top; tblKpi.Height = 190; tblKpi.Padding = new Padding(8);
            tblKpi.ColumnCount = 3; tblKpi.RowCount = 1;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKpi.Controls.Add(pnlOrders, 0, 0);
            tblKpi.Controls.Add(pnlRevenue, 1, 0);
            tblKpi.Controls.Add(pnlBest, 2, 0);

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1000, 600);
            Controls.Add(tblKpi);
            Controls.Add(pnlTop);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            ResumeLayout(false);
        }

        private Panel pnlTop, pnlOrders, pnlRevenue, pnlBest;
        private Label lblDate, lblOrdersCaption, lblTotalOrders, lblRevenueCaption, lblTotalRevenue, lblBestCaption, lblBestSeller;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private TableLayoutPanel tblKpi;
    }
}
