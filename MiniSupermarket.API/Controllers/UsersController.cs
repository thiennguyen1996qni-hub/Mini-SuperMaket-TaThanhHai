using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được phép quản trị tài khoản hệ thống
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách toàn bộ tài khoản nhân viên (ẩn trường Password)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. Tạo tài khoản nhân viên mới (Admin / Cashier / Warehouse)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được trống!" });
            }

            string username = req.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại trong hệ thống!" });
            }

            string role = string.IsNullOrWhiteSpace(req.Role) ? "Cashier" : req.Role.Trim();
            var newUser = new User
            {
                Username = username,
                Password = req.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(req.FullName) ? username : req.FullName.Trim(),
                Role = role,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                newUser.Id,
                newUser.Username,
                newUser.FullName,
                newUser.Role,
                newUser.IsActive
            });
        }

        // 3. Đặt lại mật khẩu cho nhân viên (Mặc định 123456 hoặc mật khẩu mới truyền lên)
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            user.Password = string.IsNullOrWhiteSpace(dto?.NewPassword) ? "123456" : dto.NewPassword.Trim();
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành công!" });
        }

        // 4. Khóa / Mở khóa tài khoản nhân viên
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản Admin đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Username,
                user.IsActive,
                message = user.IsActive
                    ? $"Đã mở khóa tài khoản '{user.Username}'."
                    : $"Đã khóa tài khoản '{user.Username}'."
            });
        }
    }

    public class CreateUserRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
    }
}
