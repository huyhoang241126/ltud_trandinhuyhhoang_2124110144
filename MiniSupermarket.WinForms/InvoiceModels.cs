using System.ComponentModel;

namespace MiniSupermarket.WinForms
{
    public class InvoiceDto
    {
        [Browsable(false)] public int OrderId { get; set; }
        [DisplayName("Mã hóa đơn")] public string OrderCode { get; set; } = string.Empty;
        [DisplayName("Ngày lập")] public DateTime CreatedDate { get; set; }
        [DisplayName("Thu ngân")] public string CashierUsername { get; set; } = string.Empty;
        [DisplayName("Khách hàng")] public string CustomerName { get; set; } = string.Empty;
        [DisplayName("SL")] public int TotalItems { get; set; }
        [DisplayName("Tổng tiền")] public decimal FinalAmount { get; set; }
        [DisplayName("Điểm")] public int RewardPoints { get; set; }
    }

    public class InvoiceLineDto
    {
        [DisplayName("Sản phẩm")] public string ProductName { get; set; } = string.Empty;
        [DisplayName("ĐVT")] public string Unit { get; set; } = string.Empty;
        [DisplayName("SL")] public int Quantity { get; set; }
        [DisplayName("Đơn giá")] public decimal UnitPrice { get; set; }
        [DisplayName("Thành tiền")] public decimal LineTotal { get; set; }
    }
}
