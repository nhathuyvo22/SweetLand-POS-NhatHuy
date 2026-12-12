
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class UserSeeder
    {
        public static async Task SeedAsync(
            SupermarketDbContext context)
        {
            var passwordHasher = new PasswordHasher<User>();

            var users = new List<User>
            {
                CreateUser("admin", "Admin Sweet Land", "Admin", passwordHasher),
                CreateUser("cashier01", "Nguyễn Văn An", "Cashier", passwordHasher),
                CreateUser("cashier02", "Trần Thị Bình", "Cashier", passwordHasher),
                CreateUser("cashier03", "Lê Hoàng Nam", "Cashier", passwordHasher),
                CreateUser("cashier04", "Phạm Minh Anh", "Cashier", passwordHasher),
                CreateUser("cashier05", "Võ Thanh Tùng", "Cashier", passwordHasher),
                CreateUser("cashier06", "Đặng Ngọc Mai", "Cashier", passwordHasher),
                CreateUser("cashier07", "Bùi Quốc Huy", "Cashier", passwordHasher),
                CreateUser("cashier08", "Hoàng Thu Hà", "Cashier", passwordHasher),
                CreateUser("warehouse01", "Nguyễn Thành Đạt", "Warehouse", passwordHasher),
                CreateUser("warehouse02", "Trần Quốc Bảo", "Warehouse", passwordHasher),
                CreateUser("warehouse03", "Lê Thị Ngọc", "Warehouse", passwordHasher),
                CreateUser("warehouse04", "Phạm Văn Long", "Warehouse", passwordHasher),
                CreateUser("warehouse05", "Đỗ Minh Khang", "Warehouse", passwordHasher),
                CreateUser("admin02", "Trần Minh Tuấn", "Admin", passwordHasher)
            };

            foreach (var user in users)
            {
                // Kiểm tra từng Username để tránh tạo tài khoản trùng
                bool exists = await context.Users
                    .AnyAsync(u => u.Username == user.Username);

                if (!exists)
                {
                    context.Users.Add(user);
                }
            }

            await context.SaveChangesAsync();
        }

        private static User CreateUser(
            string username,
            string fullName,
            string role,
            PasswordHasher<User> hasher)
        {
            var user = new User
            {
                Username = username,
                FullName = fullName,
                Role = role,
                IsActive = true
            };

            // Mã hóa mật khẩu trước khi lưu vào Database
            user.PasswordHash = hasher.HashPassword(
                user,
                "SweetLand@123");

            return user;
        }
    }
}
