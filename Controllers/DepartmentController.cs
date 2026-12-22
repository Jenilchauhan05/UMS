using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using Microsoft.AspNetCore.Authorization;
using UMS.Common;
using System.Linq.Expressions;

namespace UMS.Controllers
    {
        [Authorize]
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
            public async Task<ActionResult<PagedResultDTO<ResponseDepartmentDTO>>> GetDepartments([FromQuery] QueryParamsDTO queryParams,
                [FromQuery] bool? isActive = null)
            {
                var sortableFields = new Dictionary<string, Expression<Func<Department, object>>>
                {
                    ["DepartmentName"] = d => d.DepartmentName,
                    ["DepartmentCode"] = d => d.DepartmentCode,
                    ["CreatedAt"] = d => d.CreatedAt,
                    ["DepartmentId"] = d => d.DepartmentId,
                    ["IsActive"] = d => d.IsActive
                };

                Expression<Func<Department, bool>>? searchPredicate = null;
                if (!string.IsNullOrWhiteSpace(queryParams.Search))
                {
                    var search = queryParams.Search.Trim().ToLower();
                    searchPredicate = d => (d.DepartmentName != null && d.DepartmentName.ToLower().Contains(search))
                                        || (d.DepartmentCode != null && d.DepartmentCode.ToLower().Contains(search))
                                        || (d.Description != null && d.Description.ToLower().Contains(search));
                }

                var query = _context.Departments.AsNoTracking();
                if (isActive.HasValue) query = query.Where(row => row.IsActive == isActive.Value);

                var result = await query
                    .ToPagedResultAsync(
                        queryParams,
                        sortableFields,
                        searchPredicate,
                        d => new ResponseDepartmentDTO
                        {
                            DepartmentId = d.DepartmentId,
                            DepartmentName = d.DepartmentName,
                            DepartmentCode = d.DepartmentCode,
                            Description = d.Description,
                            IsActive = d.IsActive
                        },
                        defaultSortKey: "DepartmentName");

                return Ok(result);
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

            [Authorize(Roles = "Admin")]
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

            [Authorize(Roles = "Admin")]
            [HttpPatch("{id}")]
            public async Task<IActionResult> UpdateDepartment(string id, UpdateDepartmentDTO department, [FromQuery] bool clearDescription = false)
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
                if (clearDescription) existingDepartment.Description = string.Empty;
                else if (!string.IsNullOrWhiteSpace(department.Description))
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
                    return Ok(responseDepartment);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }

            [Authorize(Roles = "Admin")]
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteDepartment(string id)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                var department = await _context.Departments.FindAsync(id);
                if (department == null)
                {
                    return NotFound();
                }
                if (await _context.Courses.AnyAsync(row => row.DepartmentId == id))
                    return Conflict("This department is in use. Reassign linked records before deleting it.");

                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return NoContent();
            }

            private bool DepartmentExists(string id)
            {
                return _context.Departments.Any(e => e.DepartmentId == id);
            }
        }
    }
