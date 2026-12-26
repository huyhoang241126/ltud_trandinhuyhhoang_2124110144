// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: API thanh toan va huy don POS bang SqlTransaction (Tiet 5)

using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    internal delegate SqlCommand CommandFactory(string sql, params (string Name, object Value)[] parameters);

    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private const string WalkInPhone = "0000000000";
        private readonly string _connectionString;

        public CheckoutController(IConfiguration configuration)
            => _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // POST api/checkout
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể thanh toán!" });
            if (request.Items.Any(i => i.Quantity <= 0))
                return BadRequest(new { message = "Số lượng mua phải lớn hơn 0!" });

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            // Moi command deu gan cung mot transaction
            SqlCommand Cmd(string sql, params (string Name, object Value)[] parameters)
            {
                var command = new SqlCommand(sql, connection, transaction);
                foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
                return command;
            }

            try
            {
                // 0. Khach hang
                int customerId = request.CustomerId;
                bool isMember;
                if (customerId <= 0)
                {
                    using var walkIn = Cmd(@"
IF NOT EXISTS (SELECT 1 FROM Customers WITH (UPDLOCK, HOLDLOCK) WHERE PhoneNumber = @Phone)
    INSERT INTO Customers (CustomerName, PhoneNumber, RewardPoints, MembershipRank)
    VALUES (N'Khách vãng lai', @Phone, 0, N'Chuẩn');
SELECT CustomerId FROM Customers WHERE PhoneNumber = @Phone;", ("@Phone", WalkInPhone));
                    customerId = (int)walkIn.ExecuteScalar();
                    isMember = false;
                }
                else
                {
                    using var find = Cmd("SELECT PhoneNumber FROM Customers WHERE CustomerId = @Id", ("@Id", customerId));
                    var phone = find.ExecuteScalar() as string
                        ?? throw new InvalidOperationException($"Không tìm thấy khách hàng ID: {customerId}");
                    isMember = phone != WalkInPhone;
                }

                // Gop cac dong trung san pham
                var lines = request.Items.GroupBy(i => i.ProductId)
                    .Select(g => (ProductId: g.Key, Quantity: g.Sum(x => x.Quantity)))
                    .ToList();

                // 1. Lay gia va kiem tra ton kho (UPDLOCK: quay khac phai cho, tranh ban qua so luong)
                var details = new List<(int ProductId, int Quantity, decimal Price)>();
                foreach (var line in lines)
                {
                    using var check = Cmd(
                        "SELECT ProductName, Price, StockQuantity FROM Products WITH (UPDLOCK) WHERE ProductId = @Id",
                        ("@Id", line.ProductId));
                    using var reader = check.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {line.ProductId}");

                    int stock = reader.GetInt32(reader.GetOrdinal("StockQuantity"));
                    if (stock < line.Quantity)
                        throw new InvalidOperationException(
                            $"Sản phẩm '{reader["ProductName"]}' (ID: {line.ProductId}) không đủ tồn kho! " +
                            $"(Tồn kho: {stock}, yêu cầu mua: {line.Quantity})");

                    details.Add((line.ProductId, line.Quantity, reader.GetDecimal(reader.GetOrdinal("Price"))));
                }

                decimal finalAmount = details.Sum(d => d.Price * d.Quantity);
                int totalItems = details.Sum(d => d.Quantity);
                int points = isMember ? (int)(finalAmount / 10000m) : 0;   // 10.000d = 1 diem

                // 2. Ma hoa don HDyyyyMMdd-NNN (lay so lon nhat + 1 de khong trung sau khi huy don)
                var now = DateTime.Now;
                string prefix = $"HD{now:yyyyMMdd}-";
                using var nextSeq = Cmd(@"
SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(OrderCode, 12, 10) AS int)), 0) + 1
FROM Orders WITH (UPDLOCK, HOLDLOCK)
WHERE OrderCode LIKE @Prefix + '%'", ("@Prefix", prefix));
                string orderCode = $"{prefix}{(int)nextSeq.ExecuteScalar():000}";

                // 3. Tao hoa don, lay OrderId bang OUTPUT INSERTED
                using var insertOrder = Cmd(@"
INSERT INTO Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
OUTPUT INSERTED.OrderId
VALUES (@Code, @Date, @Cashier, @Customer, @Items, @Amount, @Points)",
                    ("@Code", orderCode), ("@Date", now), ("@Cashier", User.Identity!.Name!),
                    ("@Customer", customerId), ("@Items", totalItems), ("@Amount", finalAmount), ("@Points", points));
                int orderId = (int)insertOrder.ExecuteScalar();

                // 4. Luu chi tiet va tru kho
                foreach (var d in details)
                {
                    using var insertDetail = Cmd(@"
INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
VALUES (@Order, @Product, @Qty, @Price, @Total)",
                        ("@Order", orderId), ("@Product", d.ProductId), ("@Qty", d.Quantity),
                        ("@Price", d.Price), ("@Total", d.Price * d.Quantity));
                    insertDetail.ExecuteNonQuery();

                    using var updateStock = Cmd(
                        "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id",
                        ("@Qty", d.Quantity), ("@Id", d.ProductId));
                    updateStock.ExecuteNonQuery();
                }

                // 5. Cong diem va cap nhat hang thanh vien
                if (points > 0) ChangePoints(Cmd, customerId, points);

                transaction.Commit();
                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = points
                });
            }
            catch (InvalidOperationException ex)
            {
                transaction.Rollback();
                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
            catch (SqlException ex)
            {
                // using se tu Rollback khi transaction chua Commit
                return StatusCode(500, new { success = false, message = "Lỗi CSDL, giao dịch đã bị hủy: " + ex.Message });
            }
        }

        // Bai tap mo rong - DELETE api/checkout/cancel/{orderId}  (chi Admin)
        [Authorize(Roles = "Admin")]
        [HttpDelete("cancel/{orderId:int}")]
        public IActionResult CancelOrder(int orderId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            SqlCommand Cmd(string sql, params (string Name, object Value)[] parameters)
            {
                var command = new SqlCommand(sql, connection, transaction);
                foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
                return command;
            }

            try
            {
                // 1. Kiem tra hoa don
                int customerId, points;
                using (var get = Cmd("SELECT CustomerId, RewardPoints FROM Orders WITH (UPDLOCK) WHERE OrderId = @Id",
                           ("@Id", orderId)))
                using (var reader = get.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        transaction.Rollback();
                        return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {orderId}!" });
                    }
                    customerId = reader.GetInt32(0);
                    points = reader.GetInt32(1);
                }

                // 2. Hoan tra ton kho
                using (var restore = Cmd(@"
UPDATE p SET p.StockQuantity = p.StockQuantity + d.Qty
FROM Products p
JOIN (SELECT ProductId, SUM(Quantity) AS Qty FROM OrderDetails WHERE OrderId = @Id GROUP BY ProductId) d
  ON d.ProductId = p.ProductId", ("@Id", orderId)))
                    restore.ExecuteNonQuery();

                // 3. Tru lai diem thuong
                if (points > 0) ChangePoints(Cmd, customerId, -points);

                // 4. Xoa chi tiet truoc, hoa don sau (rang buoc khoa ngoai)
                using (var delete = Cmd(
                           "DELETE FROM OrderDetails WHERE OrderId = @Id; DELETE FROM Orders WHERE OrderId = @Id;",
                           ("@Id", orderId)))
                    delete.ExecuteNonQuery();

                transaction.Commit();
                return Ok(new { success = true, message = $"Đã hủy hóa đơn #{orderId} và hoàn trả tồn kho." });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { success = false, message = "Hủy hóa đơn thất bại, đã Rollback: " + ex.Message });
            }
        }

        // Cong/tru diem (khong am) va tinh lai hang thanh vien
        private static void ChangePoints(
            CommandFactory cmd, int customerId, int delta)
        {
            using var command = cmd(@"
UPDATE c SET
    RewardPoints = n.Points,
    MembershipRank = CASE WHEN n.Points >= 500 THEN N'Bạch Kim'
                          WHEN n.Points >= 300 THEN N'Vàng'
                          WHEN n.Points >= 100 THEN N'Bạc'
                          ELSE N'Chuẩn' END
FROM Customers c
CROSS APPLY (SELECT CASE WHEN c.RewardPoints + @Delta < 0 THEN 0 ELSE c.RewardPoints + @Delta END AS Points) n
WHERE c.CustomerId = @Id", ("@Delta", delta), ("@Id", customerId));
            command.ExecuteNonQuery();
        }
    }
}
