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
    public class RoleController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RoleController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseRoleDTO>>> GetRoles([FromQuery] QueryParamsDTO query)
        {
            var term = query.Search?.Trim() ?? string.Empty;
            var result = await _context.Roles.ToPagedResultAsync(query,
                new() { ["RoleId"] = r => r.RoleId, ["RoleName"] = r => r.RoleName },
                r => r.RoleName.Contains(term),
                r => new ResponseRoleDTO { RoleId = r.RoleId, RoleName = r.RoleName }, "RoleId");
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseRoleDTO>> GetRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            var responseRole = new ResponseRoleDTO
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            };
            return Ok(responseRole);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseRoleDTO>> CreateRole(CreateRoleDTO role)
        {
            if (role == null || string.IsNullOrWhiteSpace(role.RoleName))
            {
                return BadRequest("RoleName is required.");
            }

            if (await RoleExistsAsync(role.RoleName))
            {
                return Conflict("Role already exists.");
            }

            var newRole = new Role
            {
                RoleName = role.RoleName
            };
            _context.Roles.Add(newRole);
            await _context.SaveChangesAsync();

            var responseRole = new ResponseRoleDTO
            {
                RoleId = newRole.RoleId,
                RoleName = newRole.RoleName
            };

            return CreatedAtAction(nameof(GetRole), new { id = newRole.RoleId }, responseRole);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateRole(int id, UpdateRoleDTO role)
        {
            var existingRole = await _context.Roles.FindAsync(id);
            if (existingRole == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(role.RoleName))
            {
                var name = role.RoleName.Trim();
                if (IsBuiltIn(existingRole.RoleName) && name != existingRole.RoleName)
                    return Conflict("Built-in roles cannot be renamed.");
                if (await _context.Roles.AnyAsync(r => r.RoleId != id && r.RoleName == name))
                    return Conflict("Role already exists.");
                existingRole.RoleName = name;
            }
            try
            {
                await _context.SaveChangesAsync();
                var updatedRole = new ResponseRoleDTO
                {
                    RoleId = existingRole.RoleId,
                    RoleName = existingRole.RoleName
                };
                return Ok(updatedRole);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating role: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            if (IsBuiltIn(role.RoleName) || await _context.Users.AnyAsync(u => u.RoleId == id))
                return Conflict("Cannot delete a built-in role or one assigned to users.");
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }

        private static bool IsBuiltIn(string name) =>
            name is "Admin" or "Faculty" or "Student";

        private async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _context.Roles.AnyAsync(r => r.RoleName == roleName);
        }
    }
}
