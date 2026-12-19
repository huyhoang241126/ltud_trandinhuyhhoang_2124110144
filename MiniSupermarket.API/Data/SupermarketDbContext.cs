using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Phiên làm việc với SQL Server cho hệ thống SafeFood (Thịt sạch & Trứng tươi).
    /// Quản lý 6 thực thể và nạp dữ liệu mồi (mỗi bảng tối thiểu 15 dòng).
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // A. Chỉ mục duy nhất (Unique Index)
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // Tránh lỗi multiple cascade paths trên SQL Server
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer).WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);

            // B. Data Seeding (xem Data/SeedData.cs)
            modelBuilder.Entity<User>().HasData(SeedData.Users);
            modelBuilder.Entity<Category>().HasData(SeedData.Categories);
            modelBuilder.Entity<Product>().HasData(SeedData.Products);
            modelBuilder.Entity<Customer>().HasData(SeedData.Customers);
            modelBuilder.Entity<Order>().HasData(SeedData.Orders);
            modelBuilder.Entity<OrderDetail>().HasData(SeedData.OrderDetails);
        }
    }
}
