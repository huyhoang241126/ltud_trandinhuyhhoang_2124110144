// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Duyet danh sach san pham bang SqlDataReader

using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (SqlDataReader) ===");
            try
            {
                using var connection = new SqlConnection(connString);
                using var command = new SqlCommand(
                    "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM Products ORDER BY ProductId",
                    connection);
                connection.Open();

                // Ket noi phai mo trong suot qua trinh doc
                using SqlDataReader reader = command.ExecuteReader();
                string line = new('-', 90);
                Console.WriteLine(line);
                Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-40} | {"ĐƠN GIÁ",10} | {"TỒN",5}");
                Console.WriteLine(line);

                int count = 0;
                while (reader.Read())
                {
                    count++;
                    Console.WriteLine($"{reader["ProductId"],-6} | {reader["Barcode"],-14} | {reader["ProductName"],-40} | " +
                                      $"{Convert.ToDecimal(reader["Price"]),10:N0} | {reader["StockQuantity"],5}");
                }
                Console.WriteLine(line);
                Console.WriteLine($"-> Đã đọc {count} mặt hàng.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[LỖI SQL]: {ex.Message}");
            }
        }
    }
}
