using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        public string Role { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "Mật khẩu mới không được để trống!")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự!")]
        public string NewPassword { get; set; } = string.Empty;
    }

    /// <summary>Quản trị tài khoản nhân viên - CHỈ Admin (Buổi 4: FormUserManagement).</summary>
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly SupermarketDbContext _context;
        public UsersController(SupermarketDbContext context) => _context = context;

        // GET /api/users - không trả mật khẩu về client
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _context.Users.AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new { u.UserId, u.Username, u.FullName, u.Role, u.IsActive })
                .ToListAsync());

        // POST /api/users
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
        {
            var role = ValidRoles.FirstOrDefault(r => r.Equals(req.Role?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (role == null)
                return BadRequest(new { message = "Vai trò không hợp lệ (Admin / Cashier / Warehouse)!" });

            var username = req.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            var user = new User
            {
                Username = username,
                PasswordHash = req.Password,   // lưu chữ thường theo thiết kế của đề tài (xem Models/User.cs)
                FullName = req.FullName.Trim(),
                Role = role,
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created,
                new { user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
        }

        // PUT /api/users/{id}/reset-password
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest req)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            user.PasswordHash = req.NewPassword;
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã đặt lại mật khẩu cho {user.Username}." });
        }

        // PUT /api/users/{id}/toggle-lock - khóa / mở khóa tài khoản
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });

            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                user.UserId,
                user.Username,
                user.IsActive,
                message = user.IsActive ? $"Đã mở khóa {user.Username}." : $"Đã khóa {user.Username}."
            });
        }
    }
}
