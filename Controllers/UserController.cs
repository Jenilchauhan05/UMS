using UMS.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace UMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseUserDTO>>> GetUsers([FromQuery] QueryParamsDTO query)
        {
            var term = query.Search?.Trim() ?? string.Empty;
            var result = await _context.Users.ToPagedResultAsync(query,
                new()
                {
                    ["UserId"] = u => u.UserId, ["Email"] = u => u.Email,
                    ["RoleId"] = u => u.RoleId, ["RoleName"] = u => u.Role!.RoleName,
                    ["IsActive"] = u => u.IsActive
                },
                u => u.Email.Contains(term) || u.Role!.RoleName.Contains(term),
                u => new ResponseUserDTO
                {
                    UserId = u.UserId, Email = u.Email, RoleId = u.RoleId,
                    RoleName = u.Role!.RoleName, IsActive = u.IsActive
                }, "UserId");
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseUserDTO>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
            {
                return NotFound();
            }
            var response = new ResponseUserDTO
            {
                UserId = user.UserId,
                RoleId = user.RoleId,
                RoleName = user.Role != null ? user.Role.RoleName : string.Empty,
                Email = user.Email,
                IsActive = user.IsActive
            };
            return Ok(response);
        }
        [HttpPost]
        public async Task<ActionResult<ResponseUserDTO>> CreateUser(CreateUserDTO dto)
        {
            var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == dto.RoleId);
            if (!roleExists)
            {
                return BadRequest("Invalid role ID.");
            }
            var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (emailExists)
            {
                return Conflict("Email already exists.");
            }
            if (dto.Password.Length < 6 || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Password must be at least 6 characters long.");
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

            var role = await _context.Roles.FindAsync(dto.RoleId);
            var response = new ResponseUserDTO
            {
                UserId = user.UserId,
                RoleId = user.RoleId,
                RoleName = role != null ? role.RoleName : string.Empty,
                Email = user.Email,
                IsActive = user.IsActive
            };
            return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, response);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDTO dto)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }
            var changingRole = dto.RoleId != 0 && dto.RoleId != existingUser.RoleId;
            if (id == _context.ActorId && (changingRole || !dto.IsActive))
                return Conflict("You cannot disable or change the role of your own account.");
            if (changingRole && await HasProfileAsync(id))
                return Conflict("Cannot change the role of a linked profile.");
            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != existingUser.Email)
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email && u.UserId != id);
                if (emailExists)
                {
                    return Conflict("Email already exists.");
                }
                existingUser.Email = dto.Email;
            }
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                if (dto.Password.Length < 6)
                {
                    return BadRequest("Password must be at least 6 characters long.");
                }
                existingUser.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            existingUser.IsActive = dto.IsActive;
            if (dto.RoleId != 0 && dto.RoleId != existingUser.RoleId)
            {
                var roleExists = await _context.Roles.AnyAsync(r => r.RoleId == dto.RoleId);
                if (!roleExists)
                {
                    return BadRequest("Invalid role ID.");
                }
                existingUser.RoleId = dto.RoleId;
            }
            try
            {
                await _context.SaveChangesAsync();
                var role = await _context.Roles.FindAsync(existingUser.RoleId);

                var response = new ResponseUserDTO
                {
                    UserId = existingUser.UserId,
                    RoleId = existingUser.RoleId,
                    RoleName = role != null ? role.RoleName : string.Empty,
                    Email = existingUser.Email,
                    IsActive = existingUser.IsActive
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            if (id == _context.ActorId || await HasProfileAsync(id))
                return Conflict("Cannot delete your own account or a user with a linked profile.");
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }
        private async Task<bool> HasProfileAsync(int id) =>
            await _context.Students.AnyAsync(s => s.UserId == id) ||
            await _context.Faculties.AnyAsync(f => f.UserId == id);

        private async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
