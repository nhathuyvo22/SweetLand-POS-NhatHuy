using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST: api/orders/checkout
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
                if (customer == null)
                {
                    return NotFound(new { message = $"Không tìm thấy khách hàng có SĐT '{request.CustomerPhone}'!" });
                }
            }
            else
            {
                customer = await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();
                if (customer == null)
                {
                    return BadRequest(new { message = "Hệ thống chưa có dữ liệu khách hàng mặc định!" });
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                int totalItems = 0;
                decimal subTotal = 0m;
                var details = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}." });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} {product.Unit}!" });
                    }

                    product.StockQuantity -= item.Quantity;

                    decimal unitPrice = product.SellingPrice;
                    decimal lineTotal = unitPrice * item.Quantity;
                    totalItems += item.Quantity;
                    subTotal += lineTotal;

                    details.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                string? normalizedCode = string.IsNullOrWhiteSpace(request.DiscountCode)
                    ? null
                    : request.DiscountCode.Trim().ToUpperInvariant();

                decimal discountAmount = normalizedCode switch
                {
                    "SWEET10" => Math.Round(subTotal * 0.10m, 0),
                    "SWEET20K" => Math.Min(20000m, subTotal),
                    "VIP50K" => Math.Min(50000m, subTotal),
                    _ => 0m
                };

                decimal finalAmount = Math.Max(0m, subTotal - discountAmount);
                int earnedPoints = (int)(finalAmount / 10000m);
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer.RewardPoints += earnedPoints;
                }

                string paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
                    ? "Tiền mặt"
                    : request.PaymentMethod.Trim();

                string orderCode = $"SL-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = DateTime.Now,
                    CashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername)
                        ? (User.Identity?.Name ?? "cashier")
                        : request.CashierUsername.Trim(),
                    CustomerId = customer.CustomerId,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = string.IsNullOrWhiteSpace(request.CustomerPhone) ? 0 : earnedPoints,
                    PaymentMethod = paymentMethod,
                    DiscountCode = discountAmount > 0 ? normalizedCode : null,
                    DiscountAmount = discountAmount,
                    OrderDetails = details
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Thanh toán thành công!",
                    orderCode = order.OrderCode,
                    totalItems = order.TotalItems,
                    subTotal,
                    discountAmount = order.DiscountAmount,
                    finalAmount = order.FinalAmount,
                    paymentMethod = order.PaymentMethod,
                    earnedPoints = order.RewardPoints
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi khi thanh toán: " + ex.Message });
            }
        }

        // GET: api/orders/quick-report?date=2026-12-19
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;
            var nextDate = targetDate.AddDays(1);

            var ordersInDay = await _context.Orders
                .Include(o => o.Customer)
                .Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate)
                .AsNoTracking()
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            int totalOrders = ordersInDay.Count;
            decimal totalRevenue = ordersInDay.Sum(o => o.FinalAmount);

            var bestSeller = await _context.OrderDetails
                .Include(od => od.Order)
                .Include(od => od.Product)
                .Where(od => od.Order != null && od.Order.CreatedDate >= targetDate && od.Order.CreatedDate < nextDate)
                .GroupBy(od => od.Product != null ? od.Product.ProductName : "Không xác định")
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQty = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQty)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                date = targetDate.ToString("yyyy-MM-dd"),
                totalOrders,
                totalRevenue,
                bestSeller = bestSeller != null
                    ? $"{bestSeller.ProductName} ({bestSeller.TotalQty})"
                    : "Chưa có dữ liệu",
                orders = ordersInDay.Select(o => new
                {
                    o.OrderCode,
                    CreatedTime = o.CreatedDate.ToString("HH:mm:ss"),
                    o.CashierUsername,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.PaymentMethod,
                    o.TotalItems,
                    o.DiscountAmount,
                    o.FinalAmount
                })
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public string? DiscountCode { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
