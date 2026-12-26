// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Kiem chung co che Rollback cua SqlTransaction (Tiet 4)

using System.Text;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = Encoding.UTF8;
string connString = args.Length > 0 ? args[0]
    : "Server=localhost;Database=SafeFoodMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("=== THỬ NGHIỆM SQLTRANSACTION ===");

using var connection = new SqlConnection(connString);
connection.Open();
Console.WriteLine($"-> Tồn kho SP 1 trước giao dịch: {ReadStock()}");

using (SqlTransaction transaction = connection.BeginTransaction())
{
    try
    {
        // Buoc 1: tru 5 don vi cua san pham ID = 1 (hop le)
        using (var cmd = new SqlCommand(
            "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id",
            connection, transaction))
        {
            cmd.Parameters.AddWithValue("@Qty", 5);
            cmd.Parameters.AddWithValue("@Id", 1);
            Console.WriteLine($"-> Bước 1: đã trừ kho SP 1 ({cmd.ExecuteNonQuery()} dòng).");
        }

        // Buoc 2: gia lap san pham thu hai het hang
        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho!");
        // Neu khong co loi thi goi transaction.Commit() o day
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
        transaction.Rollback();
        Console.WriteLine("-> Đã Rollback.");
    }
}

Console.WriteLine($"-> Tồn kho SP 1 sau Rollback: {ReadStock()} (không đổi)");

int ReadStock()
{
    using var cmd = new SqlCommand("SELECT StockQuantity FROM Products WHERE ProductId = 1", connection);
    return Convert.ToInt32(cmd.ExecuteScalar());
}
