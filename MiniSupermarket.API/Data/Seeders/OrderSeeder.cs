
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class OrderSeeder
    {
        public static async Task SeedAsync(SupermarketDbContext context)
        {
            // Lấy danh sách khách hàng và nhân viên thu ngân
            var customers = await context.Customers
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            var cashiers = await context.Users
                .Where(u => u.Role == "Cashier" && u.IsActive)
                .OrderBy(u => u.UserId)
                .ToListAsync();

            // Kiểm tra dữ liệu cần thiết trước khi tạo hóa đơn
            if (customers.Count == 0 || cashiers.Count == 0)
            {
                throw new InvalidOperationException(
                    "Cần có dữ liệu khách hàng và nhân viên thu ngân trước khi tạo đơn hàng!");
            }

            var today = DateTime.Today;

            // Tạo danh sách 15 hóa đơn mẫu
            var orders = new List<Order>();

            for (int i = 1; i <= 15; i++)
            {
                // Chọn khách hàng và nhân viên theo vòng lặp
                var customer = customers[(i - 1) % customers.Count];
                var cashier = cashiers[(i - 1) % cashiers.Count];

                orders.Add(new Order
                {
                    OrderCode = $"SL-{today:yyyyMMdd}-{i:000}",
                    CreatedDate = today.AddDays(-i),
                    CashierUsername = cashier.Username,
                    CustomerId = customer.CustomerId,

                    // Tổng tiền và số lượng sẽ được tính từ OrderDetails
                    TotalItems = 0,
                    FinalAmount = 0,

                    RewardPoints = 0
                });
            }

            // Chỉ thêm những hóa đơn chưa tồn tại
            foreach (var order in orders)
            {
                bool exists = await context.Orders
                    .AnyAsync(o => o.OrderCode == order.OrderCode);

                if (!exists)
                {
                    context.Orders.Add(order);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
