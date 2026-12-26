// Ho ten sinh vien: Tran Dinh Huy Hoang
// Ma sinh vien: 2124110144
// Mo ta: Menu goi 3 bai ADO.NET can ban (Tiet 1)

using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;

// Co the truyen chuoi ket noi khac: dotnet run -- "Server=.\SQLEXPRESS;..."
string connString = args.Length > 0 ? args[0]
    : "Server=localhost;Database=SafeFoodMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - TIẾT 1 ---");
    Console.WriteLine("1. Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Đọc danh sách (SqlDataReader)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "0":
        case null: return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
