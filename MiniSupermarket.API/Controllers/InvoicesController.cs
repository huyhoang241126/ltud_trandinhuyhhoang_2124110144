using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    /// <summary>Xem hóa đơn đã bán: danh sách theo ngày và chi tiết từng hóa đơn.</summary>
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public InvoicesController(SupermarketDbContext context) => _context = context;

        // GET /api/invoices?fromDate=2026-10-01&toDate=2026-10-08&keyword=HD2026
        [HttpGet]
        public async Task<IActionResult> GetList(DateTime? fromDate, DateTime? toDate, string? keyword)
        {
            var query = _context.Orders.AsNoTracking();
            if (fromDate != null) query = query.Where(o => o.CreatedDate >= fromDate.Value.Date);
            if (toDate != null) query = query.Where(o => o.CreatedDate < toDate.Value.Date.AddDays(1));
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var key = keyword.Trim();
                query = query.Where(o => o.OrderCode.Contains(key) || o.CashierUsername.Contains(key)
                    || o.Customer!.CustomerName.Contains(key) || o.Customer.PhoneNumber.Contains(key));
            }

            return Ok(await query.OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId, o.OrderCode, o.CreatedDate, o.CashierUsername,
                    CustomerName = o.Customer!.CustomerName,
                    o.TotalItems, o.FinalAmount, o.RewardPoints
                })
                .ToListAsync());
        }

        // GET /api/invoices/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetails(int id)
        {
            if (!await _context.Orders.AnyAsync(o => o.OrderId == id))
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });

            return Ok(await _context.OrderDetails.AsNoTracking()
                .Where(d => d.OrderId == id)
                .Select(d => new
                {
                    d.Product!.ProductName, d.Product.Unit, d.Quantity, d.UnitPrice, d.LineTotal
                })
                .ToListAsync());
        }
    }
}
