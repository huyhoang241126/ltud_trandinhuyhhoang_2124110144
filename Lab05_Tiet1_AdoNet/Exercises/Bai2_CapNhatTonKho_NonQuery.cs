// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Cap nhat ton kho bang ExecuteNonQuery va SqlParameter

using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai2_CapNhatTonKho_NonQuery
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 2: CẬP NHẬT TỒN KHO (ExecuteNonQuery + SqlParameter) ===");
            Console.Write("Nhập ProductId cần cập nhật: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("-> ProductId không hợp lệ.");
                return;
            }
            Console.Write("Nhập số lượng tồn kho mới: ");
            if (!int.TryParse(Console.ReadLine(), out int newStock) || newStock < 0)
            {
                Console.WriteLine("-> Số lượng tồn kho phải là số nguyên >= 0.");
                return;
            }

            try
            {
                using var connection = new SqlConnection(connString);
                // Dung tham so, khong cong chuoi SQL (chong SQL Injection)
                using var command = new SqlCommand(
                    "UPDATE Products SET StockQuantity = @Stock WHERE ProductId = @Id", connection);
                command.Parameters.Add("@Stock", SqlDbType.Int).Value = newStock;
                command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                connection.Open();

                int rows = command.ExecuteNonQuery();
                Console.WriteLine(rows > 0
                    ? $"-> Thành công: SP ID={productId}, tồn kho mới={newStock} ({rows} dòng)."
                    : $"-> Không tìm thấy sản phẩm có ID={productId}.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[LỖI SQL]: {ex.Message}");
            }
        }
    }
}
