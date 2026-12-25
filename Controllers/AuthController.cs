using InventoryProduction.DbContext;
using InventoryProduction.Models;
using InventoryProduction.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace InventoryProduction.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest(new { message = "Password dan Konfirmasi Password tidak cocok." });
            }
            if (await _context.Users.AnyAsync(u => u.EmployeeBadgeNumber == request.EmployeeBadgeNumber))
            {
                return Conflict(new { message = "Employee Badge Number sudah terdaftar." });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var newUser = new User
            {
                EmployeeBadgeNumber = request.EmployeeBadgeNumber,
                FullName = request.FullName,
                PasswordHash = passwordHash,
                IsAdmin = false
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Registrasi berhasil.",
                userId = newUser.UserID,
                fullName = newUser.FullName
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.EmployeeBadgeNumber == request.EmployeeBadgeNumber);

            if (user == null)
            {
                return NotFound(new { message = "Employee Badge Number tidak ditemukan." });
            }
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Password salah." });
            }

            return Ok(new
            {
                message = "Login berhasil!",
                userId = user.UserID,
                fullName = user.FullName,
                isAdmin = user.IsAdmin
            });
        }
    }
}
