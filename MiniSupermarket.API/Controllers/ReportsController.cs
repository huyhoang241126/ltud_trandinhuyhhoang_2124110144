using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    /// <summary>Báo cáo doanh thu nhanh (Buổi 4: FormQuickReport) - CHỈ Admin.</summary>
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly string _connectionString;

        public ReportsController(SupermarketDbContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // ===== Buoi 5: bao cao bang Stored Procedure (Database/Lab05_StoredProcedures.sql) =====

        // GET /api/reports/revenue-by-cashier
        [HttpGet("revenue-by-cashier")]
        public IActionResult RevenueByCashier()
            => CashierReport("sp_GetRevenueByCashier");

        // Bai tap 3.1 - GET /api/reports/revenue-by-date-range?fromDate=2026-10-01&toDate=2026-10-08
        [HttpGet("revenue-by-date-range")]
        public IActionResult RevenueByDateRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (fromDate.Year < 1753 || toDate < fromDate)
                return BadRequest(new { message = "Khoảng ngày không hợp lệ!" });

            return CashierReport("sp_GetRevenueByDateRange",
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate });
        }

        // Bai tap 3.2 - GET /api/reports/top5-products
        [HttpGet("top5-products")]
        public IActionResult Top5Products()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_GetTop5SellingProducts", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            connection.Open();

            var data = new List<object>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                data.Add(new
                {
                    productId = Convert.ToInt32(reader["ProductId"]),
                    productName = reader["ProductName"].ToString(),
                    totalQuantity = Convert.ToInt32(reader["TotalQuantity"]),
                    totalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                });
            }
            return Ok(data);
        }

        private IActionResult CashierReport(string procedure, params SqlParameter[] parameters)
        {
            var data = new List<CashierRevenueDto>();
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(procedure, connection)
                {
                    CommandType = CommandType.StoredProcedure   // bat buoc khi goi Stored Procedure
                };
                command.Parameters.AddRange(parameters);
                connection.Open();

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    data.Add(new CashierRevenueDto
                    {
                        CashierUsername = reader["CashierUsername"].ToString()!,
                        TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                        TotalRevenue = reader["TotalRevenue"] == DBNull.Value
                            ? 0m : Convert.ToDecimal(reader["TotalRevenue"]),
                        TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value
                            ? 0 : Convert.ToInt32(reader["TotalPointsAwarded"])
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi thực thi Stored Procedure: " + ex.Message });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now,
                totalCashiers = data.Count,
                grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                data
            });
        }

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
