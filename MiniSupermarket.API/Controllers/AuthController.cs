using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(SupermarketDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST /api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new { message = "Vui lòng nhập tên đăng nhập và mật khẩu!" });

            var user = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == req.Username);

            if (user == null || user.PasswordHash != req.Password)
                return Unauthorized(new { message = "Sai tên đăng nhập hoặc mật khẩu!" });
            if (!user.IsActive)
                return StatusCode(403, new { message = "Tài khoản đã bị khóa!" });

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Secret"]!));
            var hours = int.TryParse(_config["JwtSettings:ExpireHours"], out var h) ? h : 8;
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(hours),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                userId = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role
            });
        }

        // POST /api/auth/logout - JWT không lưu phiên phía server, client xóa token là đăng xuất
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout() => Ok(new { message = "Đã đăng xuất." });

        // GET /api/auth/me
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me() => Ok(new
        {
            username = User.Identity?.Name,
            role = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}
