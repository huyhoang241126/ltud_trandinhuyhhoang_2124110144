using System.Drawing.Printing;
using System.Net.Http.Json;
using System.Text;

namespace MiniSupermarket.WinForms
{
    /// <summary>Quản lý hóa đơn: lọc theo ngày, xem chi tiết, in, hủy (chỉ Admin).</summary>
    public class FormInvoices : Form
    {
        private readonly DateTimePicker dtpFrom = new() { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly DateTimePicker dtpTo = new() { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly TextBox txtKeyword = new() { Width = 220 };
        private readonly Button btnSearch = new() { Name = "btnSearch", Text = "Tìm kiếm" };
        private readonly Button btnPrint = new() { Name = "btnPrint", Text = "In hóa đơn" };
        private readonly Button btnCancelOrder = new() { Name = "btnDelete", Text = "Hủy hóa đơn" };
        private readonly DataGridView dgvInvoices = NewGrid();
        private readonly DataGridView dgvLines = NewGrid();
        private readonly Label lblSummary = new() { Dock = DockStyle.Bottom, Height = 36, TextAlign = ContentAlignment.MiddleRight };

        private List<InvoiceLineDto> _lines = new();
        private int _linesOrderId;   // chi tiết đang hiển thị thuộc hóa đơn nào

        public FormInvoices()
        {
            ClientSize = new Size(1000, 600);
            Text = "Hóa đơn";

            var filter = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(8, 10, 0, 0) };
            filter.Controls.AddRange(new Control[]
            {
                Caption("Từ ngày"), dtpFrom, Caption("Đến ngày"), dtpTo, Caption("Từ khóa"), txtKeyword,
                btnSearch, btnPrint, btnCancelOrder
            });

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 230, Padding = new Padding(0, 8, 0, 0) };
            bottom.Controls.Add(dgvLines);
            bottom.Controls.Add(new Label { Dock = DockStyle.Top, Height = 28, Text = "CHI TIẾT HÓA ĐƠN" });

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 0) };
            body.Controls.Add(dgvInvoices);
            body.Controls.Add(bottom);

            Controls.Add(body);
            Controls.Add(lblSummary);
            Controls.Add(filter);

            dtpFrom.Value = new DateTime(2026, 10, 1);   // dữ liệu mẫu bắt đầu từ 01/10/2026
            dtpTo.Value = DateTime.Today;
            btnCancelOrder.Visible = Session.CanDelete;

            dgvInvoices.DataBindingComplete += (_, _) =>
            {
                FormatColumn(dgvInvoices, nameof(InvoiceDto.CreatedDate), "dd/MM/yyyy HH:mm");
                FormatColumn(dgvInvoices, nameof(InvoiceDto.FinalAmount), "N0");
            };
            dgvLines.DataBindingComplete += (_, _) =>
            {
                FormatColumn(dgvLines, nameof(InvoiceLineDto.UnitPrice), "N0");
                FormatColumn(dgvLines, nameof(InvoiceLineDto.LineTotal), "N0");
            };
            dgvInvoices.SelectionChanged += async (_, _) => await LoadLinesAsync();
            btnSearch.Click += async (_, _) => await LoadInvoicesAsync();
            txtKeyword.KeyDown += async (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await LoadInvoicesAsync();
            };
            btnPrint.Click += (_, _) => PrintInvoice();
            btnCancelOrder.Click += async (_, _) => await CancelInvoiceAsync();
            Load += async (_, _) => await LoadInvoicesAsync();
        }

        private InvoiceDto? Selected => dgvInvoices.CurrentRow?.DataBoundItem as InvoiceDto;

        private static Label Caption(string text)
            => new() { Text = text, AutoSize = true, Margin = new Padding(8, 8, 2, 0) };

        private static DataGridView NewGrid() => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        private static void FormatColumn(DataGridView grid, string name, string format)
        {
            if (grid.Columns[name] is { } column) column.DefaultCellStyle.Format = format;
        }

        private async Task LoadInvoicesAsync()
        {
            try
            {
                var url = $"invoices?fromDate={dtpFrom.Value:yyyy-MM-dd}&toDate={dtpTo.Value:yyyy-MM-dd}" +
                          $"&keyword={Uri.EscapeDataString(txtKeyword.Text.Trim())}";
                var res = await ApiClient.Http.GetAsync(url);
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi");
                    return;
                }
                var list = await res.Content.ReadFromJsonAsync<List<InvoiceDto>>(ApiClient.Json) ?? new();
                _linesOrderId = 0;
                _lines = new();
                dgvLines.DataSource = null;
                dgvInvoices.DataSource = list;
                lblSummary.Text = $"{list.Count} hóa đơn  |  Tổng doanh thu: {list.Sum(x => x.FinalAmount):N0} đ    ";
                await LoadLinesAsync();
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
        }

        private async Task LoadLinesAsync()
        {
            var invoice = Selected;
            if (invoice == null || invoice.OrderId == _linesOrderId) return;
            _linesOrderId = invoice.OrderId;
            try
            {
                var res = await ApiClient.Http.GetAsync($"invoices/{invoice.OrderId}");
                if (!res.IsSuccessStatusCode) { _linesOrderId = 0; return; }
                var lines = await res.Content.ReadFromJsonAsync<List<InvoiceLineDto>>(ApiClient.Json) ?? new();
                if (_linesOrderId != invoice.OrderId) return;   // người dùng đã chọn dòng khác
                _lines = lines;
                dgvLines.DataSource = lines;
            }
            catch (Exception ex) { _linesOrderId = 0; MessageBox.Show("Không tải được chi tiết: " + ex.Message); }
        }

        private void PrintInvoice()
        {
            var invoice = Selected;
            if (invoice == null || _linesOrderId != invoice.OrderId || _lines.Count == 0)
            {
                MessageBox.Show("Hãy chọn một hóa đơn và đợi chi tiết hiện ra.");
                return;
            }

            var text = new StringBuilder()
                .AppendLine("          SIÊU THỊ MINI SAFEFOOD")
                .AppendLine("            HÓA ĐƠN BÁN HÀNG")
                .AppendLine()
                .AppendLine($"Mã HĐ     : {invoice.OrderCode}")
                .AppendLine($"Ngày      : {invoice.CreatedDate:dd/MM/yyyy HH:mm}")
                .AppendLine($"Thu ngân  : {invoice.CashierUsername}")
                .AppendLine($"Khách hàng: {invoice.CustomerName}")
                .AppendLine(new string('-', 44));
            foreach (var line in _lines)
                text.AppendLine(line.ProductName)
                    .AppendLine($"   {line.Quantity} x {line.UnitPrice:N0}".PadRight(30) + $"{line.LineTotal,14:N0}");
            text.AppendLine(new string('-', 44))
                .AppendLine("TỔNG CỘNG".PadRight(30) + $"{invoice.FinalAmount,14:N0}")
                .AppendLine()
                .AppendLine("        Cảm ơn quý khách, hẹn gặp lại!");

            try
            {
                using var document = new PrintDocument { DocumentName = invoice.OrderCode };
                document.PrintPage += (_, e) =>
                {
                    using var font = new Font("Consolas", 11F);
                    e.Graphics!.DrawString(text.ToString(), font, Brushes.Black, 60, 60);
                };
                using var preview = new PrintPreviewDialog { Document = document, Width = 700, Height = 800 };
                preview.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show("Không in được: " + ex.Message); }
        }

        private async Task CancelInvoiceAsync()
        {
            var invoice = Selected;
            if (invoice == null) return;
            if (MessageBox.Show($"Hủy hóa đơn {invoice.OrderCode}? Tồn kho và điểm thưởng sẽ được hoàn lại.",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                var res = await ApiClient.Http.DeleteAsync($"checkout/cancel/{invoice.OrderId}");
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi");
                    return;
                }
                await LoadInvoicesAsync();
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
        }
    }
}
