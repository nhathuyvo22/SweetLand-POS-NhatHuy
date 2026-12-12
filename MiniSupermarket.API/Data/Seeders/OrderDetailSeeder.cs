
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class OrderDetailSeeder
    {
        public static async Task SeedAsync(SupermarketDbContext context)
        {
            // Lấy 15 hóa đơn và 15 sản phẩm đầu tiên
            var orders = await context.Orders
                .OrderBy(o => o.OrderId)
                .Take(15)
                .ToListAsync();

            var products = await context.Products
                .OrderBy(p => p.ProductId)
                .Take(15)
                .ToListAsync();

            // Kiểm tra dữ liệu cần thiết
            if (orders.Count < 15 || products.Count < 15)
            {
                throw new InvalidOperationException(
                    "Cần có ít nhất 15 hóa đơn và 15 sản phẩm trước khi tạo chi tiết hóa đơn!");
            }

            var details = new List<OrderDetail>();

            for (int i = 0; i < 15; i++)
            {
                var order = orders[i];
                var product = products[i];

                int quantity = (i % 3) + 1;
                decimal unitPrice = product.SellingPrice;

                details.Add(new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = product.ProductId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    LineTotal = quantity * unitPrice
                });
            }

            // Thêm chi tiết hóa đơn nếu chưa tồn tại
            foreach (var detail in details)
            {
                bool exists = await context.OrderDetails.AnyAsync(od =>
                    od.OrderId == detail.OrderId &&
                    od.ProductId == detail.ProductId);

                if (!exists)
                {
                    context.OrderDetails.Add(detail);
                }
            }

            await context.SaveChangesAsync();

            // Tính lại tổng số lượng và tổng tiền từ dữ liệu thực tế
            var orderIds = orders.Select(o => o.OrderId).ToList();

            foreach (var orderId in orderIds)
            {
                var order = await context.Orders
                    .FirstAsync(o => o.OrderId == orderId);

                var orderDetails = await context.OrderDetails
                    .Where(od => od.OrderId == orderId)
                    .ToListAsync();

                order.TotalItems = orderDetails.Sum(d => d.Quantity);
                order.FinalAmount = orderDetails.Sum(d => d.LineTotal);
            }

            await context.SaveChangesAsync();
        }
    }
}
