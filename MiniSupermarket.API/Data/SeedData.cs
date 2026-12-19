using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>Dữ liệu mồi (Data Seeding) cho hệ thống SafeFood - Thịt sạch & Trứng tươi.
    /// Dữ liệu Orders/OrderDetails đã được tính khớp: TotalItems = tổng Quantity, FinalAmount = tổng LineTotal.</summary>
    public static class SeedData
    {
        // Mật khẩu lưu dạng chữ thường (123456) theo đề bài để dễ kiểm thử - chỉ dùng cho đồ án học tập
        public static User[] Users => new[]
        {
            new User { UserId = 1, Username = "admin01", PasswordHash = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
            new User { UserId = 2, Username = "admin02", PasswordHash = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
            new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
            new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
            new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
            new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
            new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
            new User { UserId = 8, Username = "ware01", PasswordHash = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
            new User { UserId = 9, Username = "ware02", PasswordHash = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
            new User { UserId = 10, Username = "ware03", PasswordHash = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
            new User { UserId = 11, Username = "ware04", PasswordHash = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
            new User { UserId = 12, Username = "admin_backup", PasswordHash = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
            new User { UserId = 13, Username = "cashier06", PasswordHash = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
            new User { UserId = 14, Username = "ware05", PasswordHash = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
            new User { UserId = 15, Username = "supervisor", PasswordHash = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
        };

        public static Category[] Categories => new[]
        {
            new Category { CategoryId = 1, CategoryName = "Thịt heo sạch", Description = "Ba chỉ, sườn non, thăn, nạc dăm, chân giò heo VietGAP" },
            new Category { CategoryId = 2, CategoryName = "Thịt bò tươi", Description = "Thăn bò, nạm bò, gầu bò, bò xay" },
            new Category { CategoryId = 3, CategoryName = "Thịt gà sạch", Description = "Gà ta nguyên con, ức gà phi lê, đùi gà, cánh gà" },
            new Category { CategoryId = 4, CategoryName = "Thịt vịt & ngan", Description = "Vịt nguyên con, ngan, đùi vịt" },
            new Category { CategoryId = 5, CategoryName = "Trứng gà tươi", Description = "Trứng gà công nghiệp sạch, trứng gà ta, trứng gà Omega 3" },
            new Category { CategoryId = 6, CategoryName = "Trứng vịt", Description = "Trứng vịt tươi, trứng vịt muối, trứng vịt lộn" },
            new Category { CategoryId = 7, CategoryName = "Trứng cút", Description = "Trứng cút tươi, trứng cút luộc đóng gói" },
            new Category { CategoryId = 8, CategoryName = "Trứng gà ác & đặc biệt", Description = "Trứng gà ác, trứng gà thả vườn, trứng gà hữu cơ" },
            new Category { CategoryId = 9, CategoryName = "Thủy sản tươi", Description = "Cá phi lê, tôm thẻ, mực ống tươi" },
            new Category { CategoryId = 10, CategoryName = "Xúc xích - Giò chả", Description = "Giò lụa, chả quế, xúc xích heo, lạp xưởng" },
            new Category { CategoryId = 11, CategoryName = "Thịt đông lạnh", Description = "Chân gà đông lạnh, cánh gà đông lạnh, thịt xay cấp đông" },
            new Category { CategoryId = 12, CategoryName = "Rau củ tươi", Description = "Rau thơm, hành, cà chua, khoai tây dùng nấu cùng thịt" },
            new Category { CategoryId = 13, CategoryName = "Gia vị ướp thịt", Description = "Bột ướp nướng, tiêu xay, sả ớt ướp sẵn" },
            new Category { CategoryId = 14, CategoryName = "Nước chấm & Sốt", Description = "Nước mắm, sốt BBQ, tương ớt, muối tiêu chanh" },
            new Category { CategoryId = 15, CategoryName = "Bao bì & Hộp đựng", Description = "Khay xốp, hộp nhựa đựng trứng, túi hút chân không" }
        };

        public static Product[] Products => new[]
        {
            new Product { ProductId = 1, Barcode = "893456700001", ProductName = "Thịt Ba Chỉ Heo Sạch Khay 500g", Unit = "Khay", Price = 89000m, StockQuantity = 60, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "893456700002", ProductName = "Sườn Non Heo Sạch Khay 500g", Unit = "Khay", Price = 125000m, StockQuantity = 45, CategoryId = 1 },
            new Product { ProductId = 3, Barcode = "893456700003", ProductName = "Thịt Nạc Dăm Heo Khay 500g", Unit = "Khay", Price = 82000m, StockQuantity = 50, CategoryId = 1 },
            new Product { ProductId = 4, Barcode = "893456700004", ProductName = "Chân Giò Heo Rút Xương 1kg", Unit = "Kg", Price = 118000m, StockQuantity = 25, CategoryId = 1 },
            new Product { ProductId = 5, Barcode = "893456700005", ProductName = "Thăn Bò Úc Khay 300g", Unit = "Khay", Price = 165000m, StockQuantity = 30, CategoryId = 2 },
            new Product { ProductId = 6, Barcode = "893456700006", ProductName = "Nạm Bò Tươi Khay 500g", Unit = "Khay", Price = 135000m, StockQuantity = 35, CategoryId = 2 },
            new Product { ProductId = 7, Barcode = "893456700007", ProductName = "Bò Xay Sạch Khay 300g", Unit = "Khay", Price = 72000m, StockQuantity = 18, CategoryId = 2 },
            new Product { ProductId = 8, Barcode = "893456700008", ProductName = "Gà Ta Thả Vườn Nguyên Con 1.5kg", Unit = "Con", Price = 185000m, StockQuantity = 20, CategoryId = 3 },
            new Product { ProductId = 9, Barcode = "893456700009", ProductName = "Ức Gà Phi Lê Khay 500g", Unit = "Khay", Price = 52000m, StockQuantity = 70, CategoryId = 3 },
            new Product { ProductId = 10, Barcode = "893456700010", ProductName = "Đùi Gà Góc Tư Khay 500g", Unit = "Khay", Price = 48000m, StockQuantity = 65, CategoryId = 3 },
            new Product { ProductId = 11, Barcode = "893456700011", ProductName = "Cánh Gà Tươi Khay 500g", Unit = "Khay", Price = 45000m, StockQuantity = 55, CategoryId = 3 },
            new Product { ProductId = 12, Barcode = "893456700012", ProductName = "Vịt Làm Sạch Nguyên Con 1.8kg", Unit = "Con", Price = 165000m, StockQuantity = 15, CategoryId = 4 },
            new Product { ProductId = 13, Barcode = "893456700013", ProductName = "Trứng Gà Tươi Sạch Vỉ 10 Quả", Unit = "Vỉ", Price = 36000m, StockQuantity = 200, CategoryId = 5 },
            new Product { ProductId = 14, Barcode = "893456700014", ProductName = "Trứng Gà Ta Vỉ 10 Quả", Unit = "Vỉ", Price = 48000m, StockQuantity = 120, CategoryId = 5 },
            new Product { ProductId = 15, Barcode = "893456700015", ProductName = "Trứng Gà Omega 3 Hộp 10 Quả", Unit = "Hộp", Price = 52000m, StockQuantity = 90, CategoryId = 5 },
            new Product { ProductId = 16, Barcode = "893456700016", ProductName = "Trứng Vịt Tươi Vỉ 10 Quả", Unit = "Vỉ", Price = 38000m, StockQuantity = 110, CategoryId = 6 },
            new Product { ProductId = 17, Barcode = "893456700017", ProductName = "Trứng Vịt Muối Hộp 4 Quả", Unit = "Hộp", Price = 32000m, StockQuantity = 80, CategoryId = 6 },
            new Product { ProductId = 18, Barcode = "893456700018", ProductName = "Trứng Cút Tươi Vỉ 30 Quả", Unit = "Vỉ", Price = 30000m, StockQuantity = 150, CategoryId = 7 },
            new Product { ProductId = 19, Barcode = "893456700019", ProductName = "Trứng Cút Luộc Đóng Gói 20 Quả", Unit = "Gói", Price = 28000m, StockQuantity = 60, CategoryId = 7 },
            new Product { ProductId = 20, Barcode = "893456700020", ProductName = "Trứng Gà Ác Hộp 10 Quả", Unit = "Hộp", Price = 65000m, StockQuantity = 40, CategoryId = 8 },
            new Product { ProductId = 21, Barcode = "893456700021", ProductName = "Trứng Gà Hữu Cơ Hộp 6 Quả", Unit = "Hộp", Price = 69000m, StockQuantity = 12, CategoryId = 8 },
            new Product { ProductId = 22, Barcode = "893456700022", ProductName = "Cá Basa Phi Lê Khay 500g", Unit = "Khay", Price = 75000m, StockQuantity = 40, CategoryId = 9 },
            new Product { ProductId = 23, Barcode = "893456700023", ProductName = "Giò Lụa Thượng Hạng 500g", Unit = "Cây", Price = 95000m, StockQuantity = 35, CategoryId = 10 },
            new Product { ProductId = 24, Barcode = "893456700024", ProductName = "Xúc Xích Heo Tiệt Trùng Gói 5 Cây", Unit = "Gói", Price = 42000m, StockQuantity = 100, CategoryId = 10 },
            new Product { ProductId = 25, Barcode = "893456700025", ProductName = "Chân Gà Đông Lạnh Gói 500g", Unit = "Gói", Price = 55000m, StockQuantity = 80, CategoryId = 11 },
            new Product { ProductId = 26, Barcode = "893456700026", ProductName = "Bột Ướp Thịt Nướng Gói 50g", Unit = "Gói", Price = 12000m, StockQuantity = 200, CategoryId = 13 },
            new Product { ProductId = 27, Barcode = "893456700027", ProductName = "Nước Mắm Nam Ngư Chai 500ml", Unit = "Chai", Price = 32000m, StockQuantity = 90, CategoryId = 14 },
            new Product { ProductId = 28, Barcode = "893456700028", ProductName = "Hộp Nhựa Đựng Trứng 12 Quả", Unit = "Cái", Price = 15000m, StockQuantity = 150, CategoryId = 15 }
        };

        public static Customer[] Customers => new[]
        {
            new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Quận 1, TPHCM", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Bình Thạnh, TPHCM", RewardPoints = 350, MembershipRank = "Vàng" },
            new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Gò Vấp, TPHCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phú Nhuận, TPHCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Tân Bình, TPHCM", RewardPoints = 210, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TPHCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TPHCM", RewardPoints = 410, MembershipRank = "Vàng" },
            new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Bình Tân, TPHCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TPHCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TPHCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, TP. Thủ Đức, TPHCM", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Tân Phú, TPHCM", RewardPoints = 290, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TPHCM", RewardPoints = 480, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TPHCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
        };

        public static Order[] Orders => new[]
        {
            new Order { OrderId = 1, OrderCode = "HD20261001-001", CreatedDate = new DateTime(2026, 10, 1, 15, 17, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 270000m, RewardPoints = 27 },
            new Order { OrderId = 2, OrderCode = "HD20261001-002", CreatedDate = new DateTime(2026, 10, 1, 12, 34, 0), CustomerId = 2, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 213000m, RewardPoints = 21 },
            new Order { OrderId = 3, OrderCode = "HD20261002-001", CreatedDate = new DateTime(2026, 10, 2, 9, 51, 0), CustomerId = 3, CashierUsername = "cashier03", TotalItems = 8, FinalAmount = 519000m, RewardPoints = 51 },
            new Order { OrderId = 4, OrderCode = "HD20261002-002", CreatedDate = new DateTime(2026, 10, 2, 16, 8, 0), CustomerId = 4, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 112000m, RewardPoints = 11 },
            new Order { OrderId = 5, OrderCode = "HD20261003-001", CreatedDate = new DateTime(2026, 10, 3, 13, 25, 0), CustomerId = 5, CashierUsername = "cashier05", TotalItems = 1, FinalAmount = 185000m, RewardPoints = 18 },
            new Order { OrderId = 6, OrderCode = "HD20261003-002", CreatedDate = new DateTime(2026, 10, 3, 10, 42, 0), CustomerId = 6, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 144000m, RewardPoints = 14 },
            new Order { OrderId = 7, OrderCode = "HD20261004-001", CreatedDate = new DateTime(2026, 10, 4, 17, 59, 0), CustomerId = 7, CashierUsername = "cashier07", TotalItems = 5, FinalAmount = 242000m, RewardPoints = 24 },
            new Order { OrderId = 8, OrderCode = "HD20261004-002", CreatedDate = new DateTime(2026, 10, 4, 14, 16, 0), CustomerId = 8, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 338000m, RewardPoints = 33 },
            new Order { OrderId = 9, OrderCode = "HD20261005-001", CreatedDate = new DateTime(2026, 10, 5, 11, 33, 0), CustomerId = 9, CashierUsername = "cashier02", TotalItems = 14, FinalAmount = 702000m, RewardPoints = 70 },
            new Order { OrderId = 10, OrderCode = "HD20261005-002", CreatedDate = new DateTime(2026, 10, 5, 8, 50, 0), CustomerId = 10, CashierUsername = "cashier03", TotalItems = 6, FinalAmount = 787000m, RewardPoints = 78 },
            new Order { OrderId = 11, OrderCode = "HD20261006-001", CreatedDate = new DateTime(2026, 10, 6, 15, 7, 0), CustomerId = 11, CashierUsername = "cashier04", TotalItems = 8, FinalAmount = 391000m, RewardPoints = 39 },
            new Order { OrderId = 12, OrderCode = "HD20261006-002", CreatedDate = new DateTime(2026, 10, 6, 12, 24, 0), CustomerId = 12, CashierUsername = "cashier05", TotalItems = 5, FinalAmount = 347000m, RewardPoints = 34 },
            new Order { OrderId = 13, OrderCode = "HD20261007-001", CreatedDate = new DateTime(2026, 10, 7, 9, 41, 0), CustomerId = 13, CashierUsername = "cashier06", TotalItems = 9, FinalAmount = 1105000m, RewardPoints = 110 },
            new Order { OrderId = 14, OrderCode = "HD20261007-002", CreatedDate = new DateTime(2026, 10, 7, 16, 58, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 4, FinalAmount = 208000m, RewardPoints = 20 },
            new Order { OrderId = 15, OrderCode = "HD20261008-001", CreatedDate = new DateTime(2026, 10, 8, 13, 15, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 375000m, RewardPoints = 37 }
        };

        public static OrderDetail[] OrderDetails => new[]
        {
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 5, Quantity = 1, UnitPrice = 165000m, LineTotal = 165000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 13, Quantity = 1, UnitPrice = 36000m, LineTotal = 36000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 21, Quantity = 1, UnitPrice = 69000m, LineTotal = 69000m },
            new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 19, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 2, ProductId = 17, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 3, ProductId = 14, Quantity = 4, UnitPrice = 48000m, LineTotal = 192000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 82000m, LineTotal = 82000m },
            new OrderDetail { OrderDetailId = 9, OrderId = 3, ProductId = 8, Quantity = 1, UnitPrice = 185000m, LineTotal = 185000m },
            new OrderDetail { OrderDetailId = 10, OrderId = 3, ProductId = 18, Quantity = 2, UnitPrice = 30000m, LineTotal = 60000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 4, ProductId = 19, Quantity = 4, UnitPrice = 28000m, LineTotal = 112000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 5, ProductId = 8, Quantity = 1, UnitPrice = 185000m, LineTotal = 185000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 6, ProductId = 10, Quantity = 2, UnitPrice = 48000m, LineTotal = 96000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 6, ProductId = 14, Quantity = 1, UnitPrice = 48000m, LineTotal = 48000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 7, ProductId = 18, Quantity = 2, UnitPrice = 30000m, LineTotal = 60000m },
            new OrderDetail { OrderDetailId = 16, OrderId = 7, ProductId = 27, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
            new OrderDetail { OrderDetailId = 17, OrderId = 7, ProductId = 22, Quantity = 2, UnitPrice = 75000m, LineTotal = 150000m },
            new OrderDetail { OrderDetailId = 18, OrderId = 8, ProductId = 4, Quantity = 1, UnitPrice = 118000m, LineTotal = 118000m },
            new OrderDetail { OrderDetailId = 19, OrderId = 8, ProductId = 18, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
            new OrderDetail { OrderDetailId = 20, OrderId = 8, ProductId = 23, Quantity = 2, UnitPrice = 95000m, LineTotal = 190000m },
            new OrderDetail { OrderDetailId = 21, OrderId = 9, ProductId = 22, Quantity = 3, UnitPrice = 75000m, LineTotal = 225000m },
            new OrderDetail { OrderDetailId = 22, OrderId = 9, ProductId = 18, Quantity = 4, UnitPrice = 30000m, LineTotal = 120000m },
            new OrderDetail { OrderDetailId = 23, OrderId = 9, ProductId = 14, Quantity = 4, UnitPrice = 48000m, LineTotal = 192000m },
            new OrderDetail { OrderDetailId = 24, OrderId = 9, ProductId = 25, Quantity = 3, UnitPrice = 55000m, LineTotal = 165000m },
            new OrderDetail { OrderDetailId = 25, OrderId = 10, ProductId = 8, Quantity = 2, UnitPrice = 185000m, LineTotal = 370000m },
            new OrderDetail { OrderDetailId = 26, OrderId = 10, ProductId = 26, Quantity = 1, UnitPrice = 12000m, LineTotal = 12000m },
            new OrderDetail { OrderDetailId = 27, OrderId = 10, ProductId = 6, Quantity = 3, UnitPrice = 135000m, LineTotal = 405000m },
            new OrderDetail { OrderDetailId = 28, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
            new OrderDetail { OrderDetailId = 29, OrderId = 11, ProductId = 24, Quantity = 1, UnitPrice = 42000m, LineTotal = 42000m },
            new OrderDetail { OrderDetailId = 30, OrderId = 11, ProductId = 15, Quantity = 4, UnitPrice = 52000m, LineTotal = 208000m },
            new OrderDetail { OrderDetailId = 31, OrderId = 11, ProductId = 10, Quantity = 2, UnitPrice = 48000m, LineTotal = 96000m },
            new OrderDetail { OrderDetailId = 32, OrderId = 12, ProductId = 5, Quantity = 1, UnitPrice = 165000m, LineTotal = 165000m },
            new OrderDetail { OrderDetailId = 33, OrderId = 12, ProductId = 16, Quantity = 1, UnitPrice = 38000m, LineTotal = 38000m },
            new OrderDetail { OrderDetailId = 34, OrderId = 12, ProductId = 14, Quantity = 3, UnitPrice = 48000m, LineTotal = 144000m },
            new OrderDetail { OrderDetailId = 35, OrderId = 13, ProductId = 23, Quantity = 4, UnitPrice = 95000m, LineTotal = 380000m },
            new OrderDetail { OrderDetailId = 36, OrderId = 13, ProductId = 12, Quantity = 4, UnitPrice = 165000m, LineTotal = 660000m },
            new OrderDetail { OrderDetailId = 37, OrderId = 13, ProductId = 20, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
            new OrderDetail { OrderDetailId = 38, OrderId = 14, ProductId = 9, Quantity = 4, UnitPrice = 52000m, LineTotal = 208000m },
            new OrderDetail { OrderDetailId = 39, OrderId = 15, ProductId = 2, Quantity = 3, UnitPrice = 125000m, LineTotal = 375000m }
        };
    }
}
