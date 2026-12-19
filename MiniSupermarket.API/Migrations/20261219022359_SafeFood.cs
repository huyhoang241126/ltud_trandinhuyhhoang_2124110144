using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SafeFood : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thịt heo sạch", "Ba chỉ, sườn non, thăn, nạc dăm, chân giò heo VietGAP" },
                    { 2, "Thịt bò tươi", "Thăn bò, nạm bò, gầu bò, bò xay" },
                    { 3, "Thịt gà sạch", "Gà ta nguyên con, ức gà phi lê, đùi gà, cánh gà" },
                    { 4, "Thịt vịt & ngan", "Vịt nguyên con, ngan, đùi vịt" },
                    { 5, "Trứng gà tươi", "Trứng gà công nghiệp sạch, trứng gà ta, trứng gà Omega 3" },
                    { 6, "Trứng vịt", "Trứng vịt tươi, trứng vịt muối, trứng vịt lộn" },
                    { 7, "Trứng cút", "Trứng cút tươi, trứng cút luộc đóng gói" },
                    { 8, "Trứng gà ác & đặc biệt", "Trứng gà ác, trứng gà thả vườn, trứng gà hữu cơ" },
                    { 9, "Thủy sản tươi", "Cá phi lê, tôm thẻ, mực ống tươi" },
                    { 10, "Xúc xích - Giò chả", "Giò lụa, chả quế, xúc xích heo, lạp xưởng" },
                    { 11, "Thịt đông lạnh", "Chân gà đông lạnh, cánh gà đông lạnh, thịt xay cấp đông" },
                    { 12, "Rau củ tươi", "Rau thơm, hành, cà chua, khoai tây dùng nấu cùng thịt" },
                    { 13, "Gia vị ướp thịt", "Bột ướp nướng, tiêu xay, sả ớt ướp sẵn" },
                    { 14, "Nước chấm & Sốt", "Nước mắm, sốt BBQ, tương ớt, muối tiêu chanh" },
                    { 15, "Bao bì & Hộp đựng", "Khay xốp, hộp nhựa đựng trứng, túi hút chân không" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Quận 1, TPHCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 2, "45 Điện Biên Phủ, Bình Thạnh, TPHCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TPHCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức, TPHCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Tân Phú, TPHCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TPHCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TPHCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "123456", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "123456", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "123456", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "123456", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "123456", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "123456", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "123456", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "123456", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "123456", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "123456", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "123456", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "123456", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "123456", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "123456", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 10, 1, 15, 17, 0, 0, DateTimeKind.Unspecified), 1, 270000m, "HD20261001-001", 27, 3 },
                    { 2, "cashier02", new DateTime(2026, 10, 1, 12, 34, 0, 0, DateTimeKind.Unspecified), 2, 213000m, "HD20261001-002", 21, 4 },
                    { 3, "cashier03", new DateTime(2026, 10, 2, 9, 51, 0, 0, DateTimeKind.Unspecified), 3, 519000m, "HD20261002-001", 51, 8 },
                    { 4, "cashier04", new DateTime(2026, 10, 2, 16, 8, 0, 0, DateTimeKind.Unspecified), 4, 112000m, "HD20261002-002", 11, 4 },
                    { 5, "cashier05", new DateTime(2026, 10, 3, 13, 25, 0, 0, DateTimeKind.Unspecified), 5, 185000m, "HD20261003-001", 18, 1 },
                    { 6, "cashier06", new DateTime(2026, 10, 3, 10, 42, 0, 0, DateTimeKind.Unspecified), 6, 144000m, "HD20261003-002", 14, 3 },
                    { 7, "cashier07", new DateTime(2026, 10, 4, 17, 59, 0, 0, DateTimeKind.Unspecified), 7, 242000m, "HD20261004-001", 24, 5 },
                    { 8, "cashier01", new DateTime(2026, 10, 4, 14, 16, 0, 0, DateTimeKind.Unspecified), 8, 338000m, "HD20261004-002", 33, 4 },
                    { 9, "cashier02", new DateTime(2026, 10, 5, 11, 33, 0, 0, DateTimeKind.Unspecified), 9, 702000m, "HD20261005-001", 70, 14 },
                    { 10, "cashier03", new DateTime(2026, 10, 5, 8, 50, 0, 0, DateTimeKind.Unspecified), 10, 787000m, "HD20261005-002", 78, 6 },
                    { 11, "cashier04", new DateTime(2026, 10, 6, 15, 7, 0, 0, DateTimeKind.Unspecified), 11, 391000m, "HD20261006-001", 39, 8 },
                    { 12, "cashier05", new DateTime(2026, 10, 6, 12, 24, 0, 0, DateTimeKind.Unspecified), 12, 347000m, "HD20261006-002", 34, 5 },
                    { 13, "cashier06", new DateTime(2026, 10, 7, 9, 41, 0, 0, DateTimeKind.Unspecified), 13, 1105000m, "HD20261007-001", 110, 9 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 16, 58, 0, 0, DateTimeKind.Unspecified), 14, 208000m, "HD20261007-002", 20, 4 },
                    { 15, "cashier01", new DateTime(2026, 10, 8, 13, 15, 0, 0, DateTimeKind.Unspecified), 15, 375000m, "HD20261008-001", 37, 3 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "893456700001", 1, 89000m, "Thịt Ba Chỉ Heo Sạch Khay 500g", 60, "Khay" },
                    { 2, "893456700002", 1, 125000m, "Sườn Non Heo Sạch Khay 500g", 45, "Khay" },
                    { 3, "893456700003", 1, 82000m, "Thịt Nạc Dăm Heo Khay 500g", 50, "Khay" },
                    { 4, "893456700004", 1, 118000m, "Chân Giò Heo Rút Xương 1kg", 25, "Kg" },
                    { 5, "893456700005", 2, 165000m, "Thăn Bò Úc Khay 300g", 30, "Khay" },
                    { 6, "893456700006", 2, 135000m, "Nạm Bò Tươi Khay 500g", 35, "Khay" },
                    { 7, "893456700007", 2, 72000m, "Bò Xay Sạch Khay 300g", 18, "Khay" },
                    { 8, "893456700008", 3, 185000m, "Gà Ta Thả Vườn Nguyên Con 1.5kg", 20, "Con" },
                    { 9, "893456700009", 3, 52000m, "Ức Gà Phi Lê Khay 500g", 70, "Khay" },
                    { 10, "893456700010", 3, 48000m, "Đùi Gà Góc Tư Khay 500g", 65, "Khay" },
                    { 11, "893456700011", 3, 45000m, "Cánh Gà Tươi Khay 500g", 55, "Khay" },
                    { 12, "893456700012", 4, 165000m, "Vịt Làm Sạch Nguyên Con 1.8kg", 15, "Con" },
                    { 13, "893456700013", 5, 36000m, "Trứng Gà Tươi Sạch Vỉ 10 Quả", 200, "Vỉ" },
                    { 14, "893456700014", 5, 48000m, "Trứng Gà Ta Vỉ 10 Quả", 120, "Vỉ" },
                    { 15, "893456700015", 5, 52000m, "Trứng Gà Omega 3 Hộp 10 Quả", 90, "Hộp" },
                    { 16, "893456700016", 6, 38000m, "Trứng Vịt Tươi Vỉ 10 Quả", 110, "Vỉ" },
                    { 17, "893456700017", 6, 32000m, "Trứng Vịt Muối Hộp 4 Quả", 80, "Hộp" },
                    { 18, "893456700018", 7, 30000m, "Trứng Cút Tươi Vỉ 30 Quả", 150, "Vỉ" },
                    { 19, "893456700019", 7, 28000m, "Trứng Cút Luộc Đóng Gói 20 Quả", 60, "Gói" },
                    { 20, "893456700020", 8, 65000m, "Trứng Gà Ác Hộp 10 Quả", 40, "Hộp" },
                    { 21, "893456700021", 8, 69000m, "Trứng Gà Hữu Cơ Hộp 6 Quả", 12, "Hộp" },
                    { 22, "893456700022", 9, 75000m, "Cá Basa Phi Lê Khay 500g", 40, "Khay" },
                    { 23, "893456700023", 10, 95000m, "Giò Lụa Thượng Hạng 500g", 35, "Cây" },
                    { 24, "893456700024", 10, 42000m, "Xúc Xích Heo Tiệt Trùng Gói 5 Cây", 100, "Gói" },
                    { 25, "893456700025", 11, 55000m, "Chân Gà Đông Lạnh Gói 500g", 80, "Gói" },
                    { 26, "893456700026", 13, 12000m, "Bột Ướp Thịt Nướng Gói 50g", 200, "Gói" },
                    { 27, "893456700027", 14, 32000m, "Nước Mắm Nam Ngư Chai 500ml", 90, "Chai" },
                    { 28, "893456700028", 15, 15000m, "Hộp Nhựa Đựng Trứng 12 Quả", 150, "Cái" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 165000m, 1, 5, 1, 165000m },
                    { 2, 36000m, 1, 13, 1, 36000m },
                    { 3, 69000m, 1, 21, 1, 69000m },
                    { 4, 56000m, 2, 19, 2, 28000m },
                    { 5, 125000m, 2, 2, 1, 125000m },
                    { 6, 32000m, 2, 17, 1, 32000m },
                    { 7, 192000m, 3, 14, 4, 48000m },
                    { 8, 82000m, 3, 3, 1, 82000m },
                    { 9, 185000m, 3, 8, 1, 185000m },
                    { 10, 60000m, 3, 18, 2, 30000m },
                    { 11, 112000m, 4, 19, 4, 28000m },
                    { 12, 185000m, 5, 8, 1, 185000m },
                    { 13, 96000m, 6, 10, 2, 48000m },
                    { 14, 48000m, 6, 14, 1, 48000m },
                    { 15, 60000m, 7, 18, 2, 30000m },
                    { 16, 32000m, 7, 27, 1, 32000m },
                    { 17, 150000m, 7, 22, 2, 75000m },
                    { 18, 118000m, 8, 4, 1, 118000m },
                    { 19, 30000m, 8, 18, 1, 30000m },
                    { 20, 190000m, 8, 23, 2, 95000m },
                    { 21, 225000m, 9, 22, 3, 75000m },
                    { 22, 120000m, 9, 18, 4, 30000m },
                    { 23, 192000m, 9, 14, 4, 48000m },
                    { 24, 165000m, 9, 25, 3, 55000m },
                    { 25, 370000m, 10, 8, 2, 185000m },
                    { 26, 12000m, 10, 26, 1, 12000m },
                    { 27, 405000m, 10, 6, 3, 135000m },
                    { 28, 45000m, 11, 11, 1, 45000m },
                    { 29, 42000m, 11, 24, 1, 42000m },
                    { 30, 208000m, 11, 15, 4, 52000m },
                    { 31, 96000m, 11, 10, 2, 48000m },
                    { 32, 165000m, 12, 5, 1, 165000m },
                    { 33, 38000m, 12, 16, 1, 38000m },
                    { 34, 144000m, 12, 14, 3, 48000m },
                    { 35, 380000m, 13, 23, 4, 95000m },
                    { 36, 660000m, 13, 12, 4, 165000m },
                    { 37, 65000m, 13, 20, 1, 65000m },
                    { 38, 208000m, 14, 9, 4, 52000m },
                    { 39, 375000m, 15, 2, 3, 125000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
