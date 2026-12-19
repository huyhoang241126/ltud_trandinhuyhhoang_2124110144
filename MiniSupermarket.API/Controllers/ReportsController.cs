using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    /// <summary>Báo cáo doanh thu nhanh (Buổi 4: FormQuickReport) - CHỈ Admin.</summary>
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        public ReportsController(SupermarketDbContext context) => _context = context;

        // GET /api/reports/daily?date=2026-10-01
        [HttpGet("daily")]
        public async Task<IActionResult> Daily([FromQuery] DateTime? date)
        {
            var start = (date ?? DateTime.Today).Date;
            var end = start.AddDays(1);

            var orders = _context.Orders.AsNoTracking()
                .Where(o => o.CreatedDate >= start && o.CreatedDate < end);

            var totalOrders = await orders.CountAsync();
            var totalRevenue = await orders.SumAsync(o => (decimal?)o.FinalAmount) ?? 0m;

            var best = await _context.OrderDetails.AsNoTracking()
                .Where(d => d.Order!.CreatedDate >= start && d.Order!.CreatedDate < end)
                .GroupBy(d => d.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefaultAsync();

            string? bestName = null;
            if (best != null)
                bestName = await _context.Products.AsNoTracking()
                    .Where(p => p.ProductId == best.ProductId)
                    .Select(p => p.ProductName).FirstOrDefaultAsync();

            return Ok(new
            {
                Date = start,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestName,
                BestSellerQuantity = best?.Quantity ?? 0
            });
        }
    }
}
