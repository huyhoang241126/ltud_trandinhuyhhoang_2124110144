// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Dem so mat hang bang ExecuteScalar

using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");
            try
            {
                using var connection = new SqlConnection(connString);
                using var command = new SqlCommand("SELECT COUNT(*) FROM Products", connection);
                connection.Open();

                // ExecuteScalar lay o dau tien (dong 1, cot 1), tra ve object
                object? result = command.ExecuteScalar();
                int total = result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
                Console.WriteLine($"-> Tổng số mặt hàng: {total} sản phẩm.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[LỖI SQL]: {ex.Message}");
            }
        }
    }
}
