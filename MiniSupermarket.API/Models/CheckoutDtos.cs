// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: DTO thanh toan gio hang POS (Tiet 5)

namespace MiniSupermarket.API.Models
{
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Co trong JSON mau cua bai giang. Server KHONG dung, gia lay tu CSDL.
        public decimal UnitPrice { get; set; }
    }

    public class CheckoutRequestDto
    {
        // Co trong JSON mau cua bai giang. Server KHONG dung, thu ngan lay tu JWT.
        public string? CashierUsername { get; set; }

        // 0 = khach vang lai
        public int CustomerId { get; set; }

        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
