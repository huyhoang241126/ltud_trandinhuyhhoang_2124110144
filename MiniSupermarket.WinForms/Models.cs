using System.ComponentModel;

namespace MiniSupermarket.WinForms
{
    public class Category
    {
        [DisplayName("Mã nhóm")] public int CategoryId { get; set; }
        [DisplayName("Tên nhóm hàng")] public string CategoryName { get; set; } = string.Empty;
        [DisplayName("Mô tả")] public string? Description { get; set; }
    }

    public class Customer
    {
        [DisplayName("Mã KH")] public int CustomerId { get; set; }
        [DisplayName("Họ tên")] public string CustomerName { get; set; } = string.Empty;
        [DisplayName("Số điện thoại")] public string PhoneNumber { get; set; } = string.Empty;
        [DisplayName("Địa chỉ")] public string? Address { get; set; }
        [DisplayName("Điểm thưởng")] public int RewardPoints { get; set; }
        [DisplayName("Hạng thẻ")] public string MembershipRank { get; set; } = "Chuẩn";
    }

    // ===== Buổi 4 =====
    // [DisplayName] = tiêu đề cột DataGridView, [Browsable(false)] = ẩn cột

    /// <summary>Sản phẩm (GET /api/products/with-category).</summary>
    public class ProductDto
    {
        [DisplayName("Mã SP")] public int ProductId { get; set; }
        [DisplayName("Mã vạch")] public string Barcode { get; set; } = string.Empty;
        [DisplayName("Tên sản phẩm")] public string ProductName { get; set; } = string.Empty;
        [DisplayName("ĐVT")] public string Unit { get; set; } = "Khay";
        [DisplayName("Đơn giá")] public decimal Price { get; set; }
        [DisplayName("Tồn kho")] public int StockQuantity { get; set; }
        [Browsable(false)] public int CategoryId { get; set; }
        [DisplayName("Nhóm hàng")] public string CategoryName { get; set; } = string.Empty;
        [Browsable(false)] public bool IsLowStock { get; set; }
    }

    /// <summary>Một dòng trong giỏ hàng POS.</summary>
    public class CartItemDto
    {
        [Browsable(false)] public int ProductId { get; set; }
        [DisplayName("Sản phẩm")] public string ProductName { get; set; } = string.Empty;
        [DisplayName("ĐVT")] public string Unit { get; set; } = string.Empty;
        [DisplayName("Đơn giá")] public decimal UnitPrice { get; set; }
        [DisplayName("SL")] public int Quantity { get; set; }
        [DisplayName("Thành tiền")] public decimal TotalPrice => UnitPrice * Quantity;
        [Browsable(false)] public int StockQuantity { get; set; }
    }

    public class CheckoutResult
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class UserDto
    {
        [Browsable(false)] public int UserId { get; set; }
        [DisplayName("Tên đăng nhập")] public string Username { get; set; } = string.Empty;
        [DisplayName("Họ và tên")] public string FullName { get; set; } = string.Empty;
        [DisplayName("Vai trò")] public string Role { get; set; } = string.Empty;
        [DisplayName("Đang hoạt động")] public bool IsActive { get; set; }
    }

    public class QuickReportDto
    {
        public DateTime Date { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? BestSeller { get; set; }
        public int BestSellerQuantity { get; set; }
    }
}
