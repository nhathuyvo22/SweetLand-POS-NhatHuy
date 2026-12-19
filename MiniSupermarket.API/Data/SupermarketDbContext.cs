using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(
            DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        // Khai báo 6 bảng trong Database
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==========================================
            // 1. USERS
            // ==========================================

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.PasswordHash)
                .HasMaxLength(255);

            modelBuilder.Entity<User>()
                .Property(u => u.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = "AQAAAAIAAYagAAAAECw7HxQyqIrw/UvLDfS7SuhX0TnBSdAvAz6uAZsblxiUxe/6OOHLq78165YnvReFyg==", FullName = "Admin Sweet Land", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "cashier01", PasswordHash = "AQAAAAIAAYagAAAAEAJeTdRE0Dj37Y3bbhDb8z2kxdZDXYjOZmVSE8W6Or+SuNHV3fuXmTeoi7yUbTLIsg==", FullName = "Nguyễn Văn An", Role = "Cashier", IsActive = true },
                new User { UserId = 3, Username = "cashier02", PasswordHash = "AQAAAAIAAYagAAAAEGNEeDh5agYZSdLDUIji6B0gygAAvwZepStXKSFpC9rBIJ4Xq26W9Z8XweP1JDQGxA==", FullName = "Trần Thị Bình", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier03", PasswordHash = "AQAAAAIAAYagAAAAEP1Ob84i2u1tzLKxVs8EjvYOPkuzWK2cO/7QFeztp2h9R9hIX5YFbtXpTVyVc3Bp8g==", FullName = "Lê Hoàng Nam", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier04", PasswordHash = "AQAAAAIAAYagAAAAEDYjzBqC22zJCTrnzOJbmpT/xW0AapywEvKv/TWmDD8k37VCrm+roycQ92mfg38j/w==", FullName = "Phạm Minh Anh", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier05", PasswordHash = "AQAAAAIAAYagAAAAEEUVQ73XFOiYYYNowEXakSjnWAMBHfxJQsaqOdkb2qoTAiHIiCImrB8U7yqMm/XYfg==", FullName = "Võ Thanh Tùng", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier06", PasswordHash = "AQAAAAIAAYagAAAAEBXY5UDqg8XUCl9PI2A8sQFKozG67eeAC9Ls+19D1Yrq80b9/qCSkfxyZ1bnOXfzsw==", FullName = "Đặng Ngọc Mai", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier07", PasswordHash = "AQAAAAIAAYagAAAAEJqXJy/jEW4LysZo9T1mnoMeV8w1DoGnGEfW9Qe1F5rsPIBDNoH2jpFTWv6nmssgiw==", FullName = "Bùi Quốc Huy", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier08", PasswordHash = "AQAAAAIAAYagAAAAECzN306XCdy7Z0+Q1vLegrM/AU9po2CSaZTGL2w1gAOukUe8nlk+LPBQMovZ9D8xqQ==", FullName = "Hoàng Thu Hà", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = "AQAAAAIAAYagAAAAEBWkYgPrVufWowClidTTM1c5irT4AE4/ywHT4gVa0HTygCwhjjBlB/2rN9kVh4RFkg==", FullName = "Nguyễn Thành Đạt", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = "AQAAAAIAAYagAAAAECoxC1F2GS4dBQYLBcibQeW913oxjrlRrY8Zrtl1EfkzifP2Aqyc9TwtWHjYQq2V+w==", FullName = "Trần Quốc Bảo", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = "AQAAAAIAAYagAAAAEA6wpSXp3gONWpGub97K64ypkq2jYLEe9a+LQ/RXHgLR2NGKBU4HpTWXTiXOiX5HxQ==", FullName = "Lê Thị Ngọc", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse04", PasswordHash = "AQAAAAIAAYagAAAAEOffVDVapZIBzWZmB50PpFI+FvP0lY84yddfS3Ao8M2Oso+W1Th4g8SgFEz3mA8wSw==", FullName = "Phạm Văn Long", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse05", PasswordHash = "AQAAAAIAAYagAAAAEPO4MND+E/Y7KCBuznymVl4rZc3WwRQICBLETDda6dV4kL0QN/M7k6aWe9sJbpixxg==", FullName = "Đỗ Minh Khang", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "admin02", PasswordHash = "AQAAAAIAAYagAAAAEF3Dgt3hGJtr4YZZZKF2Vl2tVc/78NZSQHPrn6ZNx8nhTQXcn+gsQLO5iRxT85hp8g==", FullName = "Trần Minh Tuấn", Role = "Admin", IsActive = true }
            );

            // ==========================================
            // 2. CATEGORIES
            // ==========================================

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            // Seed 15 danh mục Sweet Land (giữ nguyên CategoryId 1-5 và 7-16 theo DB thực tế)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh quy nhập khẩu", Description = "Bánh quy bơ, bánh quy socola và bánh quy nhập khẩu" },
                new Category { CategoryId = 2, CategoryName = "Chocolate & Kẹo", Description = "Chocolate, kẹo cứng và các loại kẹo nhập khẩu" },
                new Category { CategoryId = 3, CategoryName = "Snack & Đồ ăn vặt", Description = "Snack khoai tây, snack rong biển và đồ ăn vặt" },
                new Category { CategoryId = 4, CategoryName = "Bánh wafer & Bánh xốp", Description = "Bánh wafer, bánh xốp và bánh kem nhập khẩu" },
                new Category { CategoryId = 5, CategoryName = "Kẹo dẻo & Marshmallow", Description = "Kẹo dẻo trái cây, marshmallow và kẹo mềm" },
                new Category { CategoryId = 7, CategoryName = "Bánh quy bơ", Description = "Các loại bánh quy bơ nhập khẩu" },
                new Category { CategoryId = 8, CategoryName = "Bánh quy socola", Description = "Bánh quy có nhân hoặc phủ socola" },
                new Category { CategoryId = 9, CategoryName = "Chocolate đen", Description = "Chocolate đen với nhiều hàm lượng cacao" },
                new Category { CategoryId = 10, CategoryName = "Chocolate sữa", Description = "Chocolate sữa nhập khẩu" },
                new Category { CategoryId = 11, CategoryName = "Kẹo trái cây", Description = "Kẹo cứng hương vị trái cây" },
                new Category { CategoryId = 12, CategoryName = "Bánh snack", Description = "Snack đóng gói nhiều hương vị" },
                new Category { CategoryId = 13, CategoryName = "Bánh gạo", Description = "Bánh gạo giòn và bánh gạo ăn nhẹ" },
                new Category { CategoryId = 14, CategoryName = "Kẹo bạc hà", Description = "Kẹo bạc hà và kẹo the mát" },
                new Category { CategoryId = 15, CategoryName = "Bánh quy nhân kem", Description = "Bánh quy kẹp nhân kem" },
                new Category { CategoryId = 16, CategoryName = "Ngũ cốc ăn vặt", Description = "Ngũ cốc đóng gói dùng làm đồ ăn nhẹ" }
            );

            // ==========================================
            // 3. PRODUCTS
            // ==========================================

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Barcode)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .Property(p => p.CostPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "SL000001", ProductName = "Bánh quy bơ Danish", CategoryId = 1, CostPrice = 65000m, SellingPrice = 85000m, StockQuantity = 50, Unit = "Hộp", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 10, 15) },
                new Product { ProductId = 2, Barcode = "SL000002", ProductName = "Bánh quy socola Oreo", CategoryId = 8, CostPrice = 25000m, SellingPrice = 35000m, StockQuantity = 80, Unit = "Gói", Origin = "Mỹ", ExpiryDate = new DateTime(2027, 9, 20) },
                new Product { ProductId = 3, Barcode = "SL000003", ProductName = "Bánh quy nhân kem Lotus", CategoryId = 15, CostPrice = 55000m, SellingPrice = 72000m, StockQuantity = 40, Unit = "Hộp", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 8, 30) },
                new Product { ProductId = 4, Barcode = "SL000004", ProductName = "Chocolate đen Hershey", CategoryId = 9, CostPrice = 45000m, SellingPrice = 59000m, StockQuantity = 8, Unit = "Thanh", Origin = "Mỹ", ExpiryDate = new DateTime(2027, 1, 10) },
                new Product { ProductId = 5, Barcode = "SL000005", ProductName = "Chocolate sữa KitKat", CategoryId = 10, CostPrice = 18000m, SellingPrice = 25000m, StockQuantity = 100, Unit = "Thanh", Origin = "Nhật Bản", ExpiryDate = new DateTime(2027, 11, 15) },
                new Product { ProductId = 6, Barcode = "SL000006", ProductName = "Kẹo dẻo Haribo Goldbears", CategoryId = 5, CostPrice = 42000m, SellingPrice = 55000m, StockQuantity = 60, Unit = "Gói", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 7, 25) },
                new Product { ProductId = 7, Barcode = "SL000007", ProductName = "Kẹo trái cây Alpenliebe", CategoryId = 11, CostPrice = 22000m, SellingPrice = 30000m, StockQuantity = 70, Unit = "Gói", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 12, 1) },
                new Product { ProductId = 8, Barcode = "SL000008", ProductName = "Snack khoai tây Pringles", CategoryId = 3, CostPrice = 35000m, SellingPrice = 49000m, StockQuantity = 45, Unit = "Lon", Origin = "Mỹ", ExpiryDate = new DateTime(2027, 6, 18) },
                new Product { ProductId = 9, Barcode = "SL000009", ProductName = "Snack rong biển Tao Kae Noi", CategoryId = 12, CostPrice = 28000m, SellingPrice = 39000m, StockQuantity = 55, Unit = "Gói", Origin = "Hàn Quốc", ExpiryDate = new DateTime(2027, 5, 12) },
                new Product { ProductId = 10, Barcode = "SL000010", ProductName = "Bánh wafer Loacker", CategoryId = 4, CostPrice = 32000m, SellingPrice = 45000m, StockQuantity = 65, Unit = "Gói", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 9, 5) },
                new Product { ProductId = 11, Barcode = "SL000011", ProductName = "Bánh gạo Orion", CategoryId = 13, CostPrice = 26000m, SellingPrice = 35000m, StockQuantity = 50, Unit = "Gói", Origin = "Hàn Quốc", ExpiryDate = new DateTime(2027, 8, 1) },
                new Product { ProductId = 12, Barcode = "SL000012", ProductName = "Kẹo bạc hà Mentos", CategoryId = 14, CostPrice = 15000m, SellingPrice = 22000m, StockQuantity = 90, Unit = "Cuộn", Origin = "Nhật Bản", ExpiryDate = new DateTime(2027, 11, 30) },
                new Product { ProductId = 13, Barcode = "SL000013", ProductName = "Bánh quy bơ LU", CategoryId = 7, CostPrice = 48000m, SellingPrice = 65000m, StockQuantity = 40, Unit = "Hộp", Origin = "Châu Âu", ExpiryDate = new DateTime(2027, 10, 10) },
                new Product { ProductId = 14, Barcode = "SL000014", ProductName = "Marshmallow vị dâu", CategoryId = 5, CostPrice = 30000m, SellingPrice = 42000m, StockQuantity = 6, Unit = "Gói", Origin = "Nhật Bản", ExpiryDate = new DateTime(2027, 1, 5) },
                new Product { ProductId = 15, Barcode = "SL000015", ProductName = "Ngũ cốc ăn vặt Kellogg's", CategoryId = 16, CostPrice = 52000m, SellingPrice = 69000m, StockQuantity = 30, Unit = "Hộp", Origin = "Mỹ", ExpiryDate = new DateTime(2027, 7, 15) }
            );

            // ==========================================
            // 4. CUSTOMERS
            // ==========================================

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Customer>()
                .Property(c => c.MembershipRank)
                .HasDefaultValue("Chuẩn");

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Phường Sài Gòn, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Phường Xuân Hòa, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Phường Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Nguyễn Thị Mai", PhoneNumber = "0934567890", Address = "Phường Tân Thới Hiệp, TP. Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 5, CustomerName = "Phạm Minh Đức", PhoneNumber = "0901234501", Address = "Phường Đông Hưng Thuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Hoàng Thị Lan", PhoneNumber = "0901234502", Address = "Phường Thủ Đức, TP. HCM", RewardPoints = 220, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Võ Quốc Bảo", PhoneNumber = "0901234503", Address = "Phường Bình Thạnh, TP. HCM", RewardPoints = 0, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Đặng Ngọc Hân", PhoneNumber = "0901234504", Address = "Phường Tân Bình, TP. HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Bùi Minh Khang", PhoneNumber = "0901234505", Address = "Phường Tân Mỹ, TP. HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Đỗ Thị Thu", PhoneNumber = "0901234506", Address = "Phường Phú Nhuận, TP. HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 11, CustomerName = "Ngô Thành Nam", PhoneNumber = "0901234507", Address = "Phường Vườn Lài, TP. HCM", RewardPoints = 500, MembershipRank = "Vàng" },
                new Customer { CustomerId = 12, CustomerName = "Dương Mỹ Linh", PhoneNumber = "0901234508", Address = "Phường Chợ Lớn, TP. HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 13, CustomerName = "Trương Hoàng Phúc", PhoneNumber = "0901234509", Address = "Phường Chánh Hưng, TP. HCM", RewardPoints = 75, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Lý Thanh Tâm", PhoneNumber = "0901234510", Address = "Phường Bình Tân, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 15, CustomerName = "Mai Quốc Hưng", PhoneNumber = "0901234511", Address = "Phường Minh Phụng, TP. HCM", RewardPoints = 180, MembershipRank = "Vàng" }
            );

            // ==========================================
            // 5. ORDERS
            // ==========================================

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();

            // Thiết lập thời gian mặc định khi tạo đơn hàng
            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity<Order>()
                .Property(o => o.FinalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.RewardPoints)
                .HasDefaultValue(0);

            modelBuilder.Entity<Order>()
                .Property(o => o.PaymentMethod)
                .HasDefaultValue("Tiền mặt");

            modelBuilder.Entity<Order>()
                .Property(o => o.DiscountAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "SL-20261212-001", CreatedDate = new DateTime(2026, 12, 11, 0, 0, 0), CashierUsername = "cashier01", CustomerId = 1, TotalItems = 1, FinalAmount = 85000m, RewardPoints = 0 },
                new Order { OrderId = 2, OrderCode = "SL-20261212-002", CreatedDate = new DateTime(2026, 12, 10, 0, 0, 0), CashierUsername = "cashier02", CustomerId = 2, TotalItems = 2, FinalAmount = 70000m, RewardPoints = 0 },
                new Order { OrderId = 3, OrderCode = "SL-20261212-003", CreatedDate = new DateTime(2026, 12, 9, 0, 0, 0), CashierUsername = "cashier03", CustomerId = 3, TotalItems = 3, FinalAmount = 216000m, RewardPoints = 0 },
                new Order { OrderId = 4, OrderCode = "SL-20261212-004", CreatedDate = new DateTime(2026, 12, 8, 0, 0, 0), CashierUsername = "cashier04", CustomerId = 4, TotalItems = 1, FinalAmount = 59000m, RewardPoints = 0 },
                new Order { OrderId = 5, OrderCode = "SL-20261212-005", CreatedDate = new DateTime(2026, 12, 7, 0, 0, 0), CashierUsername = "cashier05", CustomerId = 5, TotalItems = 2, FinalAmount = 50000m, RewardPoints = 0 },
                new Order { OrderId = 6, OrderCode = "SL-20261212-006", CreatedDate = new DateTime(2026, 12, 6, 0, 0, 0), CashierUsername = "cashier06", CustomerId = 6, TotalItems = 3, FinalAmount = 165000m, RewardPoints = 0 },
                new Order { OrderId = 7, OrderCode = "SL-20261212-007", CreatedDate = new DateTime(2026, 12, 5, 0, 0, 0), CashierUsername = "cashier07", CustomerId = 7, TotalItems = 1, FinalAmount = 30000m, RewardPoints = 0 },
                new Order { OrderId = 8, OrderCode = "SL-20261212-008", CreatedDate = new DateTime(2026, 12, 4, 0, 0, 0), CashierUsername = "cashier08", CustomerId = 8, TotalItems = 2, FinalAmount = 98000m, RewardPoints = 0 },
                new Order { OrderId = 9, OrderCode = "SL-20261212-009", CreatedDate = new DateTime(2026, 12, 3, 0, 0, 0), CashierUsername = "cashier01", CustomerId = 9, TotalItems = 3, FinalAmount = 117000m, RewardPoints = 0 },
                new Order { OrderId = 10, OrderCode = "SL-20261212-010", CreatedDate = new DateTime(2026, 12, 2, 0, 0, 0), CashierUsername = "cashier02", CustomerId = 10, TotalItems = 1, FinalAmount = 45000m, RewardPoints = 0 },
                new Order { OrderId = 11, OrderCode = "SL-20261212-011", CreatedDate = new DateTime(2026, 12, 1, 0, 0, 0), CashierUsername = "cashier03", CustomerId = 11, TotalItems = 2, FinalAmount = 70000m, RewardPoints = 0 },
                new Order { OrderId = 12, OrderCode = "SL-20261212-012", CreatedDate = new DateTime(2026, 11, 30, 0, 0, 0), CashierUsername = "cashier04", CustomerId = 12, TotalItems = 3, FinalAmount = 66000m, RewardPoints = 0 },
                new Order { OrderId = 13, OrderCode = "SL-20261212-013", CreatedDate = new DateTime(2026, 11, 29, 0, 0, 0), CashierUsername = "cashier05", CustomerId = 13, TotalItems = 1, FinalAmount = 65000m, RewardPoints = 0 },
                new Order { OrderId = 14, OrderCode = "SL-20261212-014", CreatedDate = new DateTime(2026, 11, 28, 0, 0, 0), CashierUsername = "cashier06", CustomerId = 14, TotalItems = 2, FinalAmount = 84000m, RewardPoints = 0 },
                new Order { OrderId = 15, OrderCode = "SL-20261212-015", CreatedDate = new DateTime(2026, 11, 27, 0, 0, 0), CashierUsername = "cashier07", CustomerId = 15, TotalItems = 3, FinalAmount = 207000m, RewardPoints = 0 }
            );

            // ==========================================
            // 6. ORDER DETAILS
            // ==========================================

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .Property(od => od.LineTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 85000m, LineTotal = 85000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 3, UnitPrice = 72000m, LineTotal = 216000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 59000m, LineTotal = 59000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 3, UnitPrice = 55000m, LineTotal = 165000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 2, UnitPrice = 49000m, LineTotal = 98000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 3, UnitPrice = 39000m, LineTotal = 117000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 3, UnitPrice = 22000m, LineTotal = 66000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 2, UnitPrice = 42000m, LineTotal = 84000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 3, UnitPrice = 69000m, LineTotal = 207000m }
            );
        }
    }
}
