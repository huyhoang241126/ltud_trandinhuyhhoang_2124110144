using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    public class CheckoutItem
    {
        [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm không hợp lệ!")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua tối thiểu là 1!")]
        public int Quantity { get; set; }
    }

    public class CheckoutRequest
    {
        // Để trống = khách vãng lai
        public string? CustomerPhone { get; set; }

        [MinLength(1, ErrorMessage = "Giỏ hàng đang trống!")]
        public List<CheckoutItem> Items { get; set; } = new();
    }

    /// <summary>Thanh toán tại quầy POS (Buổi 4) - Admin và Cashier.</summary>
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private const string WalkInPhone = "0000000000";   // khách vãng lai dùng chung
        private readonly SupermarketDbContext _context;
        public OrdersController(SupermarketDbContext context) => _context = context;

        // POST /api/orders/checkout
        // Giá và thu ngân lấy từ server (không tin dữ liệu client); toàn bộ thao tác nằm trong 1 transaction.
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest req)
        {
            var cashier = User.Identity?.Name ?? string.Empty;

            // Gộp các dòng trùng sản phẩm
            var lines = req.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            await using var tx = await _context.Database.BeginTransactionAsync();

            // 1. Khách hàng
            var phone = req.CustomerPhone?.Trim();
            var isMember = !string.IsNullOrEmpty(phone) && phone != WalkInPhone;
            Customer? customer;
            if (isMember)
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                if (customer == null)
                    return BadRequest(new { message = "Số điện thoại này chưa đăng ký khách hàng thành viên!" });
            }
            else
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == WalkInPhone);
                if (customer == null)
                {
                    customer = new Customer { CustomerName = "Khách vãng lai", PhoneNumber = WalkInPhone, MembershipRank = "Chuẩn" };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }
            }

            // 2. Kiểm tra sản phẩm + tồn kho
            var ids = lines.Select(l => l.ProductId).ToList();
            var products = await _context.Products.Where(p => ids.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            var details = new List<OrderDetail>();
            foreach (var line in lines)
            {
                if (!products.TryGetValue(line.ProductId, out var product))
                    return BadRequest(new { message = $"Sản phẩm mã {line.ProductId} không tồn tại!" });
                if (product.StockQuantity < line.Quantity)
                    return BadRequest(new { message = $"'{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });

                product.StockQuantity -= line.Quantity;
                details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = line.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = product.Price * line.Quantity
                });
            }

            // 3. Tạo hóa đơn: HDyyyyMMdd-NNN
            var now = DateTime.Now;
            var prefix = $"HD{now:yyyyMMdd}-";
            // Lay so lon nhat + 1 (dem so dong se bi trung ma sau khi huy don)
            var codes = await _context.Orders.Where(o => o.OrderCode.StartsWith(prefix))
                .Select(o => o.OrderCode).ToListAsync();
            var seq = codes.Select(c => int.TryParse(c.AsSpan(prefix.Length), out var n) ? n : 0)
                .DefaultIfEmpty(0).Max() + 1;
            var finalAmount = details.Sum(d => d.LineTotal);
            var points = isMember ? (int)(finalAmount / 10000m) : 0;   // 10.000đ = 1 điểm (như dữ liệu mẫu)

            var order = new Order
            {
                OrderCode = $"{prefix}{seq:000}",
                CreatedDate = now,
                CustomerId = customer.CustomerId,
                CashierUsername = cashier,
                TotalItems = details.Sum(d => d.Quantity),
                FinalAmount = finalAmount,
                RewardPoints = points,
                OrderDetails = details
            };
            _context.Orders.Add(order);

            // 4. Cộng điểm + cập nhật hạng thành viên
            if (isMember)
            {
                customer.RewardPoints += points;
                customer.MembershipRank = customer.RewardPoints switch
                {
                    >= 500 => "Bạch Kim",
                    >= 300 => "Vàng",
                    >= 100 => "Bạc",
                    _ => "Chuẩn"
                };
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new
            {
                order.OrderId,
                order.OrderCode,
                CustomerName = customer.CustomerName,
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints
            });
        }
    }
}
