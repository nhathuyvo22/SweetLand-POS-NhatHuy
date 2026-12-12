
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class CategorySeeder
    {
        public static async Task SeedAsync(
            SupermarketDbContext context)
        {
            // Danh sách 15 danh mục hàng hóa
            var categories = new List<Category>
            {
                new Category
                {
                    CategoryName = "Bánh quy nhập khẩu",
                    Description = "Bánh quy bơ, bánh quy socola và bánh quy nhập khẩu"
                },
                new Category
                {
                    CategoryName = "Chocolate & Kẹo",
                    Description = "Chocolate, kẹo cứng và các loại kẹo nhập khẩu"
                },
                new Category
                {
                    CategoryName = "Snack & Đồ ăn vặt",
                    Description = "Snack khoai tây, snack rong biển và đồ ăn vặt"
                },
                new Category
                {
                    CategoryName = "Bánh wafer & Bánh xốp",
                    Description = "Bánh wafer, bánh xốp và bánh kem nhập khẩu"
                },
                new Category
                {
                    CategoryName = "Kẹo dẻo & Marshmallow",
                    Description = "Kẹo dẻo trái cây, marshmallow và kẹo mềm"
                },
                new Category
                {
                    CategoryName = "Bánh quy bơ",
                    Description = "Các loại bánh quy bơ nhập khẩu"
                },
                new Category
                {
                    CategoryName = "Bánh quy socola",
                    Description = "Bánh quy có nhân hoặc phủ socola"
                },
                new Category
                {
                    CategoryName = "Chocolate đen",
                    Description = "Chocolate đen với nhiều hàm lượng cacao"
                },
                new Category
                {
                    CategoryName = "Chocolate sữa",
                    Description = "Chocolate sữa nhập khẩu"
                },
                new Category
                {
                    CategoryName = "Kẹo trái cây",
                    Description = "Kẹo cứng hương vị trái cây"
                },
                new Category
                {
                    CategoryName = "Bánh snack",
                    Description = "Snack đóng gói nhiều hương vị"
                },
                new Category
                {
                    CategoryName = "Bánh gạo",
                    Description = "Bánh gạo giòn và bánh gạo ăn nhẹ"
                },
                new Category
                {
                    CategoryName = "Kẹo bạc hà",
                    Description = "Kẹo bạc hà và kẹo the mát"
                },
                new Category
                {
                    CategoryName = "Bánh quy nhân kem",
                    Description = "Bánh quy kẹp nhân kem"
                },
                new Category
                {
                    CategoryName = "Ngũ cốc ăn vặt",
                    Description = "Ngũ cốc đóng gói dùng làm đồ ăn nhẹ"
                }
            };

            // Chỉ thêm những danh mục chưa tồn tại
            foreach (var category in categories)
            {
                bool exists = await context.Categories
                    .AnyAsync(c => c.CategoryName == category.CategoryName);

                if (!exists)
                {
                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
