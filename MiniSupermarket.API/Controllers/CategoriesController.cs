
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
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection
        public CategoriesController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh mục
        // GET /api/categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ BY ID: Lấy chi tiết danh mục theo ID
        // GET /api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy nhóm hàng có ID = {id}."
                });
            }

            return Ok(category);
        }

        // 3. SEARCH: Tìm kiếm theo tên hoặc mô tả
        // GET /api/categories/search?keyword=...
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa tìm kiếm!"
                });
            }

            var result = await _context.Categories
                .Where(c => c.CategoryName.Contains(keyword)
                         || (c.Description != null &&
                             c.Description.Contains(keyword)))
                .AsNoTracking()
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm danh mục mới
        // POST /api/categories
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Category newCategory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Để MySQL tự sinh khóa chính
            newCategory.CategoryId = 0;

            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCategory.CategoryId },
                newCategory
            );
        }

        // 5. UPDATE: Cập nhật danh mục
        // PUT /api/categories/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Category updatedCategory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Categories.FindAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy nhóm hàng có ID = {id}."
                });
            }

            existing.CategoryName = updatedCategory.CategoryName;
            existing.Description = updatedCategory.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE: Xóa danh mục
        // DELETE /api/categories/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.Categories.FindAsync(id);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = $"Không tìm thấy nhóm hàng có ID = {id}."
                });
            }

            bool hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                return Conflict(new
                {
                    message = "Không thể xóa nhóm hàng này vì vẫn còn sản phẩm đang thuộc nhóm hàng!"
                });
            }

            _context.Categories.Remove(existing);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 7. Kiểm tra quyền Admin
        // GET /api/categories/admin-dashboard
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống Sweet Land."
            });
        }

        // 8. Kiểm tra quyền nhân viên
        // GET /api/categories/staff-pos
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Màn hình POS Sweet Land sẵn sàng phục vụ bán hàng."
            });
        }
    }
}
