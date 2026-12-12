
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders
{
    public static class CustomerSeeder
    {
        public static async Task SeedAsync(SupermarketDbContext context)
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerName = "Nguyễn Văn A",
                    PhoneNumber = "0901122334",
                    Address = "Quận 1, TP. HCM",
                    RewardPoints = 150,
                    MembershipRank = "Vàng"
                },
                new Customer
                {
                    CustomerName = "Trần Thị B",
                    PhoneNumber = "0918877665",
                    Address = "Quận 3, TP. HCM",
                    RewardPoints = 50,
                    MembershipRank = "Bạc"
                },
                new Customer
                {
                    CustomerName = "Lê Văn C",
                    PhoneNumber = "0983344556",
                    Address = "Quận Gò Vấp, TP. HCM",
                    RewardPoints = 10,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Nguyễn Thị Mai",
                    PhoneNumber = "0934567890",
                    Address = "Quận 12, TP. Hồ Chí Minh",
                    RewardPoints = 30,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Phạm Minh Đức",
                    PhoneNumber = "0901234501",
                    Address = "Quận 12, TP. HCM",
                    RewardPoints = 80,
                    MembershipRank = "Bạc"
                },
                new Customer
                {
                    CustomerName = "Hoàng Thị Lan",
                    PhoneNumber = "0901234502",
                    Address = "Thủ Đức, TP. HCM",
                    RewardPoints = 220,
                    MembershipRank = "Vàng"
                },
                new Customer
                {
                    CustomerName = "Võ Quốc Bảo",
                    PhoneNumber = "0901234503",
                    Address = "Quận Bình Thạnh, TP. HCM",
                    RewardPoints = 0,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Đặng Ngọc Hân",
                    PhoneNumber = "0901234504",
                    Address = "Quận Tân Bình, TP. HCM",
                    RewardPoints = 350,
                    MembershipRank = "Vàng"
                },
                new Customer
                {
                    CustomerName = "Bùi Minh Khang",
                    PhoneNumber = "0901234505",
                    Address = "Quận 7, TP. HCM",
                    RewardPoints = 30,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Đỗ Thị Thu",
                    PhoneNumber = "0901234506",
                    Address = "Quận Phú Nhuận, TP. HCM",
                    RewardPoints = 120,
                    MembershipRank = "Bạc"
                },
                new Customer
                {
                    CustomerName = "Ngô Thành Nam",
                    PhoneNumber = "0901234507",
                    Address = "Quận 10, TP. HCM",
                    RewardPoints = 500,
                    MembershipRank = "Vàng"
                },
                new Customer
                {
                    CustomerName = "Dương Mỹ Linh",
                    PhoneNumber = "0901234508",
                    Address = "Quận 5, TP. HCM",
                    RewardPoints = 15,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Trương Hoàng Phúc",
                    PhoneNumber = "0901234509",
                    Address = "Quận 8, TP. HCM",
                    RewardPoints = 75,
                    MembershipRank = "Bạc"
                },
                new Customer
                {
                    CustomerName = "Lý Thanh Tâm",
                    PhoneNumber = "0901234510",
                    Address = "Quận Bình Tân, TP. HCM",
                    RewardPoints = 10,
                    MembershipRank = "Chuẩn"
                },
                new Customer
                {
                    CustomerName = "Mai Quốc Hưng",
                    PhoneNumber = "0901234511",
                    Address = "Quận 11, TP. HCM",
                    RewardPoints = 180,
                    MembershipRank = "Vàng"
                }
            };

            foreach (var customer in customers)
            {
                // Kiểm tra số điện thoại để tránh thêm dữ liệu trùng
                bool exists = await context.Customers
                    .AnyAsync(c => c.PhoneNumber == customer.PhoneNumber);

                if (!exists)
                {
                    context.Customers.Add(customer);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
