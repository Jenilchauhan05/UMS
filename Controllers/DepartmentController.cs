using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DepartmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseDepartmentDTO>>> GetDepartments()
        {
            var departments = await _context.Departments
                .Select(d => new ResponseDepartmentDTO
                {
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.DepartmentName,
                    DepartmentCode = d.DepartmentCode,
                    Description = d.Description,
                    IsActive = d.IsActive
                })
                .ToListAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDepartmentDTO>> GetDepartment(string id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            var responseDepartment = new ResponseDepartmentDTO
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                DepartmentCode = department.DepartmentCode,
                Description = department.Description,
                IsActive = department.IsActive
            };
            return Ok(responseDepartment);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseDepartmentDTO>> CreateDepartment(CreateDepartmentDTO dto)
        {
            var department = new Department
            {
                DepartmentId = Guid.NewGuid().ToString(),
                DepartmentName = dto.DepartmentName,
                DepartmentCode = dto.DepartmentCode,
                Description = dto.Description,
                IsActive = true
            };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            var responseDepartment = new ResponseDepartmentDTO
            {
                DepartmentId = department.DepartmentId,
                DepartmentName = department.DepartmentName,
                DepartmentCode = department.DepartmentCode,
                Description = department.Description,
                IsActive = department.IsActive
            };
            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, responseDepartment); 
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateDepartment(string id, UpdateDepartmentDTO department)
        {
            var existingDepartment = await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(department.DepartmentName))
            {
                existingDepartment.DepartmentName = department.DepartmentName;
            }
            if (!string.IsNullOrWhiteSpace(department.DepartmentCode))
            {
                existingDepartment.DepartmentCode = department.DepartmentCode;
            }
            if (!string.IsNullOrWhiteSpace(department.Description))
            {
                existingDepartment.Description = department.Description;
            }
            existingDepartment.IsActive = department.IsActive;
            existingDepartment.UpdatedAt = DateTime.UtcNow;
            try
            {
                await _context.SaveChangesAsync();
                var responseDepartment = new ResponseDepartmentDTO
                {
                    DepartmentId = existingDepartment.DepartmentId,
                    DepartmentName = existingDepartment.DepartmentName,
                    DepartmentCode = existingDepartment.DepartmentCode,
                    Description = existingDepartment.Description,
                    IsActive = existingDepartment.IsActive
                };
                return Ok(existingDepartment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(string id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool DepartmentExists(string id)
        {
            return _context.Departments.Any(e => e.DepartmentId == id);
        }
    }
}
