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
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/products?categoryId=...
        [HttpGet]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    p.StockQuantity,
                    p.Unit,
                    p.Origin,
                    p.ExpiryDate
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/products/barcode/{barcode}
        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.Barcode == barcode)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    p.StockQuantity,
                    p.Unit,
                    p.Origin,
                    p.ExpiryDate
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch '{barcode}'." });
            }

            return Ok(product);
        }

        // GET: api/products/search?keyword=...&categoryId=...
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> Search([FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p =>
                    p.Barcode.Contains(keyword) ||
                    p.ProductName.Contains(keyword) ||
                    p.Origin.Contains(keyword));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    p.StockQuantity,
                    p.Unit,
                    p.Origin,
                    p.ExpiryDate
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool barcodeExists = await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode);
            if (barcodeExists)
            {
                return Conflict(new { message = "Mã vạch sản phẩm đã tồn tại!" });
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục không tồn tại!" });
            }

            newProduct.ProductId = 0;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByBarcode), new { barcode = newProduct.Barcode }, newProduct);
        }

        // PUT: api/products/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updatedProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có ID = {id}." });
            }

            bool barcodeExists = await _context.Products
                .AnyAsync(p => p.Barcode == updatedProduct.Barcode && p.ProductId != id);
            if (barcodeExists)
            {
                return Conflict(new { message = "Mã vạch này đã thuộc sản phẩm khác!" });
            }

            existing.Barcode = updatedProduct.Barcode;
            existing.ProductName = updatedProduct.ProductName;
            existing.CategoryId = updatedProduct.CategoryId;
            existing.CostPrice = updatedProduct.CostPrice;
            existing.SellingPrice = updatedProduct.SellingPrice;
            existing.StockQuantity = updatedProduct.StockQuantity;
            existing.Unit = updatedProduct.Unit;
            existing.Origin = updatedProduct.Origin;
            existing.ExpiryDate = updatedProduct.ExpiryDate;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có ID = {id}." });
            }

            bool usedInOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (usedInOrders)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm đã có trong hóa đơn bán hàng!" });
            }

            _context.Products.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
