using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/categories
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này (Buổi 2)
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection (thay cho danh sách In-Memory ở Buổi 1, 2)
        public CategoriesController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ nhóm hàng từ SQL Server (GET /api/categories)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // AsNoTracking: chỉ đọc, không cần EF theo dõi thay đổi => nhanh hơn
            var list = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(list);
        }

        // 2. READ: Lấy chi tiết một nhóm hàng theo ID (GET /api/categories/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL!" });
            }
            return Ok(category);
        }

        // 3. SEARCH: Tìm kiếm nhóm hàng theo từ khóa (GET /api/categories/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            keyword = keyword.Trim();

            // EF Core dịch biểu thức LINQ thành câu lệnh SQL (LIKE / CHARINDEX) tương ứng
            var result = await _context.Categories
                .AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới nhóm hàng vào Database (POST /api/categories)
        [HttpPost]
        [Authorize(Roles = "Admin")] // Chỉ Admin được thêm/sửa/xóa nhóm hàng; Cashier chỉ xem/tìm kiếm
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            // [ApiController] đã tự kiểm tra Data Annotations và trả 400 BadRequest nếu dữ liệu sai.
            // Luôn để SQL Server tự sinh ID (Identity), bỏ qua ID mà Client có thể gửi lên.
            newCat.CategoryId = 0;

            _context.Categories.Add(newCat);
            await _context.SaveChangesAsync(); // Lưu thay đổi xuống SQL Server

            return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
        }

        // 5. UPDATE: Cập nhật nhóm hàng vào Database (PUT /api/categories/{id})
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Chỉ Admin được thêm/sửa/xóa nhóm hàng; Cashier chỉ xem/tìm kiếm
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa nhóm hàng khỏi Database (DELETE /api/categories/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Chỉ Admin được thêm/sửa/xóa nhóm hàng; Cashier chỉ xem/tìm kiếm
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            // Ràng buộc khóa ngoại: không xóa nhóm hàng khi vẫn còn sản phẩm thuộc nhóm đó
            bool hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                return Conflict(new { message = "Không thể xóa: nhóm hàng này vẫn còn sản phẩm. Hãy chuyển hoặc xóa các sản phẩm trước!" });
            }

            _context.Categories.Remove(cat);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi) - Buổi 2
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini SafeFood." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được) - Buổi 2
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}
