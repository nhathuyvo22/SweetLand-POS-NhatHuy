
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class ProductSeeder
    {
        public static async Task SeedAsync(SupermarketDbContext context)
        {
            // Danh sách 15 sản phẩm mẫu
            var products = new List<(string Barcode, string Name,
                string CategoryName, decimal CostPrice,
                decimal SellingPrice, int Stock, string Unit)>
            {
                ("SL000001", "Bánh quy bơ Danish", "Bánh quy nhập khẩu", 65000, 85000, 50, "Hộp"),
                ("SL000002", "Bánh quy socola Oreo", "Bánh quy socola", 25000, 35000, 80, "Gói"),
                ("SL000003", "Bánh quy nhân kem Lotus", "Bánh quy nhân kem", 55000, 72000, 40, "Hộp"),
                ("SL000004", "Chocolate đen Hershey", "Chocolate đen", 45000, 59000, 35, "Thanh"),
                ("SL000005", "Chocolate sữa KitKat", "Chocolate sữa", 18000, 25000, 100, "Thanh"),
                ("SL000006", "Kẹo dẻo Haribo Goldbears", "Kẹo dẻo & Marshmallow", 42000, 55000, 60, "Gói"),
                ("SL000007", "Kẹo trái cây Alpenliebe", "Kẹo trái cây", 22000, 30000, 70, "Gói"),
                ("SL000008", "Snack khoai tây Pringles", "Snack & Đồ ăn vặt", 35000, 49000, 45, "Lon"),
                ("SL000009", "Snack rong biển Tao Kae Noi", "Bánh snack", 28000, 39000, 55, "Gói"),
                ("SL000010", "Bánh wafer Loacker", "Bánh wafer & Bánh xốp", 32000, 45000, 65, "Gói"),
                ("SL000011", "Bánh gạo Orion", "Bánh gạo", 26000, 35000, 50, "Gói"),
                ("SL000012", "Kẹo bạc hà Mentos", "Kẹo bạc hà", 15000, 22000, 90, "Cuộn"),
                ("SL000013", "Bánh quy bơ LU", "Bánh quy bơ", 48000, 65000, 40, "Hộp"),
                ("SL000014", "Marshmallow vị dâu", "Kẹo dẻo & Marshmallow", 30000, 42000, 35, "Gói"),
                ("SL000015", "Ngũ cốc ăn vặt Kellogg's", "Ngũ cốc ăn vặt", 52000, 69000, 30, "Hộp")
            };

            // Lấy danh sách danh mục để tránh truy vấn lặp lại nhiều lần
            var categories = await context.Categories
                .ToDictionaryAsync(c => c.CategoryName, c => c.CategoryId);

            foreach (var item in products)
            {
                // Kiểm tra sản phẩm đã tồn tại theo mã vạch
                bool exists = await context.Products
                    .AnyAsync(p => p.Barcode == item.Barcode);

                if (exists)
                    continue;

                // Kiểm tra danh mục tương ứng
                if (!categories.TryGetValue(item.CategoryName, out int categoryId))
                {
                    throw new InvalidOperationException(
                        $"Không tìm thấy danh mục '{item.CategoryName}' " +
                        $"cho sản phẩm '{item.Name}'!");
                }

                var product = new Product
                {
                    Barcode = item.Barcode,
                    ProductName = item.Name,
                    CategoryId = categoryId,
                    CostPrice = item.CostPrice,
                    SellingPrice = item.SellingPrice,
                    StockQuantity = item.Stock,
                    Unit = item.Unit
                };

                context.Products.Add(product);
            }

            await context.SaveChangesAsync();
        }
    }
}
