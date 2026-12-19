using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Báo cáo doanh thu nhanh theo ngày - CHỈ Admin.
    /// Ba lớp bảo vệ: (1) ẩn nút Sidebar, (2) kiểm tra vai trò trong sự kiện bấm nút của FormMainShell,
    /// (3) API /api/reports chỉ cho Admin (Authorize(Roles = "Admin")).
    /// </summary>
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            dtpReportDate.Value = DateTime.Today;
            btnRunReport.Click += async (_, _) => await RunReportAsync();
            Load += async (_, _) => await RunReportAsync();
        }

        private async Task RunReportAsync()
        {
            btnRunReport.Enabled = false;
            try
            {
                var date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var res = await ApiClient.Http.GetAsync($"reports/daily?date={date}");
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClient.ReadErrorAsync(res), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var r = await res.Content.ReadFromJsonAsync<QuickReportDto>(ApiClient.Json);
                if (r == null) return;

                lblTotalOrders.Text = r.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{r.TotalRevenue:N0} đ";
                lblBestSeller.Text = string.IsNullOrEmpty(r.BestSeller)
                    ? "Chưa có giao dịch"
                    : $"{r.BestSeller}\n(đã bán: {r.BestSellerQuantity})";
            }
            catch (Exception ex) { MessageBox.Show("Không kết nối được API: " + ex.Message); }
            finally { btnRunReport.Enabled = true; }
        }
    }
}
