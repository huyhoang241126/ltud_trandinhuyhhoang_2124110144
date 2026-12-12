using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server của siêu thị mini SafeFood
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Cấu hình ràng buộc bằng Fluent API =====

            // Quan hệ 1 - N giữa Category và Product.
            // Restrict: không cho xóa nhóm hàng khi vẫn còn sản phẩm thuộc nhóm đó (tránh mất hàng hóa ngoài ý muốn)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Mã vạch sản phẩm không được trùng nhau (phục vụ tra cứu theo Barcode ở Buổi 4)
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            // Số điện thoại khách hàng không được trùng nhau (dùng để tra cứu tích điểm tại quầy POS)
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            // Giá trị mặc định ở mức cột trong SQL Server: RewardPoints = 0, MembershipRank = 'Chuẩn'
            modelBuilder.Entity<Customer>()
                .Property(c => c.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Customer>()
                .Property(c => c.MembershipRank)
                .HasDefaultValue("Chuẩn");

            // ===== Dữ liệu mồi ban đầu (Data Seeding) - nạp sẵn khi chạy Migration =====

            // 5 nhóm hàng của siêu thị mini Thịt sạch & Trứng tươi SafeFood
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thịt heo sạch", Description = "Ba rọi, nạc vai, sườn non, chân giò, thịt xay" },
                new Category { CategoryId = 2, CategoryName = "Thịt bò sạch", Description = "Thăn bò, bắp bò, nạm, gầu, bò xay" },
                new Category { CategoryId = 3, CategoryName = "Thịt gà & Gia cầm", Description = "Gà ta, gà công nghiệp, vịt, ngan, nội tạng gia cầm" },
                new Category { CategoryId = 4, CategoryName = "Trứng tươi", Description = "Trứng gà ta, trứng gà công nghiệp, trứng vịt, trứng cút" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Thực phẩm chế biến", Description = "Nước mắm, hạt nêm, dầu ăn, xúc xích, giò chả" }
            );

            // 18 sản phẩm mẫu (thịt sạch, trứng tươi...) thuộc 5 nhóm hàng
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936100000011", ProductName = "Thịt ba rọi heo sạch 500g", Price = 89000m, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8936100000028", ProductName = "Thịt nạc vai heo sạch 500g", Price = 75000m, StockQuantity = 35, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8936100000035", ProductName = "Sườn non heo sạch 500g", Price = 110000m, StockQuantity = 30, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8936100000042", ProductName = "Chân giò heo sạch 1kg", Price = 125000m, StockQuantity = 20, CategoryId = 1 },
                new Product { ProductId = 5, Barcode = "8936200000018", ProductName = "Thăn bò sạch 300g", Price = 135000m, StockQuantity = 25, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8936200000025", ProductName = "Bắp bò sạch 500g", Price = 150000m, StockQuantity = 20, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8936200000032", ProductName = "Nạm bò sạch 500g", Price = 140000m, StockQuantity = 18, CategoryId = 2 },
                new Product { ProductId = 8, Barcode = "8936300000015", ProductName = "Gà ta nguyên con 1.5kg", Price = 210000m, StockQuantity = 15, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "8936300000022", ProductName = "Đùi gà công nghiệp 500g", Price = 45000m, StockQuantity = 50, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8936300000039", ProductName = "Cánh gà sạch 500g", Price = 55000m, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 11, Barcode = "8936300000046", ProductName = "Vịt xiêm nguyên con 1.8kg", Price = 185000m, StockQuantity = 10, CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "8936400000012", ProductName = "Trứng gà ta hộp 10 quả", Price = 48000m, StockQuantity = 100, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8936400000029", ProductName = "Trứng gà công nghiệp vỉ 10 quả", Price = 35000m, StockQuantity = 150, CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "8936400000036", ProductName = "Trứng vịt hộp 10 quả", Price = 38000m, StockQuantity = 80, CategoryId = 4 },
                new Product { ProductId = 15, Barcode = "8936400000043", ProductName = "Trứng cút hộp 30 quả", Price = 28000m, StockQuantity = 90, CategoryId = 4 },
                new Product { ProductId = 16, Barcode = "8936500000019", ProductName = "Nước mắm cá cơm 500ml", Price = 62000m, StockQuantity = 60, CategoryId = 5 },
                new Product { ProductId = 17, Barcode = "8936500000026", ProductName = "Xúc xích heo sạch 500g", Price = 72000m, StockQuantity = 45, CategoryId = 5 },
                new Product { ProductId = 18, Barcode = "8936500000033", ProductName = "Giò lụa heo sạch 500g", Price = 95000m, StockQuantity = 25, CategoryId = 5 }
            );

            // 3 khách hàng thân thiết mẫu
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
            );
        }
    }
}
