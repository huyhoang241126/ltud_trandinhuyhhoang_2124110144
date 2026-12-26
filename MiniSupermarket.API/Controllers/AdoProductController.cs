// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Controller ADO.NET: tra cuu ma vach va mo hinh ngat ket noi (Tiet 2)

using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Warehouse,Cashier")]
    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private const string SelectProduct =
            "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products";

        private readonly string _connectionString;

        public AdoProductController(IConfiguration configuration)
            => _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // GET api/ado-products/barcode/893456700001  (Connected - SqlDataReader)
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return BadRequest(new { message = "Mã vạch không được để trống!" });

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(SelectProduct + " WHERE Barcode = @Barcode", connection);
            command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            if (reader.Read()) return Ok(Map(reader));
            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // GET api/ado-products/disconnected-cache  (Disconnected - DataTable)
        [HttpGet("disconnected-cache")]
        public IActionResult GetDisconnected()
        {
            var table = new DataTable("CachedProducts");
            using (var connection = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter(SelectProduct + " ORDER BY ProductId", connection))
            {
                adapter.Fill(table);   // Fill tu mo va tu dong ket noi
            }

            var data = table.Rows.Cast<DataRow>().Select(row => new ProductLookupDto
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Barcode = row["Barcode"].ToString()!,
                ProductName = row["ProductName"].ToString()!,
                Price = Convert.ToDecimal(row["Price"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"])
            }).ToList();

            return Ok(new { totalLoaded = table.Rows.Count, cachedAt = DateTime.Now, data });
        }

        // Bai tap 2.1 - GET api/ado-products/filter-stock?minStock=20
        // Lay san pham co ton kho <= nguong de canh bao nhap hang
        [HttpGet("filter-stock")]
        public IActionResult FilterStock([FromQuery] int minStock = 20)
        {
            if (minStock < 0) return BadRequest(new { message = "Ngưỡng tồn kho phải >= 0!" });

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(
                SelectProduct + " WHERE StockQuantity <= @MinStock ORDER BY StockQuantity", connection);
            command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;
            connection.Open();

            var list = new List<ProductLookupDto>();
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read()) list.Add(Map(reader));
            return Ok(list);
        }

        // Bai tap 2.2 - GET api/ado-products/count-by-category
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory()
        {
            var table = new DataTable();
            using (var connection = new SqlConnection(_connectionString))
            using (var adapter = new SqlDataAdapter(
                "SELECT CategoryId, COUNT(*) AS Total FROM Products GROUP BY CategoryId ORDER BY CategoryId",
                connection))
            {
                adapter.Fill(table);
            }

            var result = new List<object>();
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"Nhom {row["CategoryId"]}: {row["Total"]} san pham");
                result.Add(new { categoryId = (int)row["CategoryId"], total = (int)row["Total"] });
            }
            return Ok(result);
        }

        private static ProductLookupDto Map(SqlDataReader reader) => new()
        {
            ProductId = Convert.ToInt32(reader["ProductId"]),
            Barcode = reader["Barcode"].ToString()!,
            ProductName = reader["ProductName"].ToString()!,
            Price = Convert.ToDecimal(reader["Price"]),
            StockQuantity = Convert.ToInt32(reader["StockQuantity"])
        };
    }
}
