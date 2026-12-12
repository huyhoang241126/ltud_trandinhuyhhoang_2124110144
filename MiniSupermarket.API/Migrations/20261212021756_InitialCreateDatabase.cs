using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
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
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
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
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thịt heo sạch", "Ba rọi, nạc vai, sườn non, chân giò, thịt xay" },
                    { 2, "Thịt bò sạch", "Thăn bò, bắp bò, nạm, gầu, bò xay" },
                    { 3, "Thịt gà & Gia cầm", "Gà ta, gà công nghiệp, vịt, ngan, nội tạng gia cầm" },
                    { 4, "Trứng tươi", "Trứng gà ta, trứng gà công nghiệp, trứng vịt, trứng cút" },
                    { 5, "Gia vị & Thực phẩm chế biến", "Nước mắm, hạt nêm, dầu ăn, xúc xích, giò chả" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936100000011", 1, 89000m, "Thịt ba rọi heo sạch 500g", 40 },
                    { 2, "8936100000028", 1, 75000m, "Thịt nạc vai heo sạch 500g", 35 },
                    { 3, "8936100000035", 1, 110000m, "Sườn non heo sạch 500g", 30 },
                    { 4, "8936100000042", 1, 125000m, "Chân giò heo sạch 1kg", 20 },
                    { 5, "8936200000018", 2, 135000m, "Thăn bò sạch 300g", 25 },
                    { 6, "8936200000025", 2, 150000m, "Bắp bò sạch 500g", 20 },
                    { 7, "8936200000032", 2, 140000m, "Nạm bò sạch 500g", 18 },
                    { 8, "8936300000015", 3, 210000m, "Gà ta nguyên con 1.5kg", 15 },
                    { 9, "8936300000022", 3, 45000m, "Đùi gà công nghiệp 500g", 50 },
                    { 10, "8936300000039", 3, 55000m, "Cánh gà sạch 500g", 40 },
                    { 11, "8936300000046", 3, 185000m, "Vịt xiêm nguyên con 1.8kg", 10 },
                    { 12, "8936400000012", 4, 48000m, "Trứng gà ta hộp 10 quả", 100 },
                    { 13, "8936400000029", 4, 35000m, "Trứng gà công nghiệp vỉ 10 quả", 150 },
                    { 14, "8936400000036", 4, 38000m, "Trứng vịt hộp 10 quả", 80 },
                    { 15, "8936400000043", 4, 28000m, "Trứng cút hộp 30 quả", 90 },
                    { 16, "8936500000019", 5, 62000m, "Nước mắm cá cơm 500ml", 60 },
                    { 17, "8936500000026", 5, 72000m, "Xúc xích heo sạch 500g", 45 },
                    { 18, "8936500000033", 5, 95000m, "Giò lụa heo sạch 500g", 25 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
