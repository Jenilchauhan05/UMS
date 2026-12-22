using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.DTOs;
using UMS.Models;
using UMS.Services;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginDTO dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null || !user.IsActive)
            {
                return Unauthorized("Invalid credentials.");
            }

            bool isPasswordValid = false;
            try
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            }
            catch
            {
                isPasswordValid = false;
            }

            if (!isPasswordValid)
            {
                return Unauthorized("Invalid credentials.");
            }

            var (token, expiresAt) = _tokenService.GenerateToken(user);

            var response = new LoginResponseDTO
            {
                Token = token,
                Email = user.Email,
                Role = user.Role?.RoleName ?? string.Empty,
                ExpiresAt = expiresAt
            };

            return Ok(response);
        }

        [HttpGet("student-role")]
        public async Task<IActionResult> StudentRole()
        {
            var role = await _context.Roles.Where(r => r.RoleName == "Student")
                .Select(r => new { r.RoleId }).FirstOrDefaultAsync();
            return role == null ? NotFound("Student registration is unavailable.") : Ok(role);
        }

        [HttpPost("register")]
        public async Task<ActionResult<ResponseUserDTO>> Register(RegisterDTO dto)
        {
            var role = await _context.Roles.FindAsync(dto.RoleId);
            if (role == null)
            {
                return BadRequest("Invalid role ID.");
            }

            // Keep student signup public. Only administrators can provision privileged accounts.
            if (!User.IsInRole("Admin") && (User.Identity?.IsAuthenticated == true || role.RoleName != "Student"))
                return Forbid();

            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());
            if (emailExists)
            {
                return Conflict("Email already exists.");
            }

            var user = new User
            {
                RoleId = dto.RoleId,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var response = new ResponseUserDTO
            {
                UserId = user.UserId,
                RoleId = user.RoleId,
                RoleName = role.RoleName,
                Email = user.Email,
                IsActive = user.IsActive
            };

            return Ok(response);
        }
    }
}
