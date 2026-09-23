using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using FluentValidation;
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
            private readonly IValidator<CreateDepartmentDTO> _validator;
            public DepartmentController(AppDbContext context, IValidator<CreateDepartmentDTO> validator)
        {
            _context = context;
            _validator = validator;
        }
        public DepartmentController(AppDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<ActionResult<PagedResultDTO<ResponseDepartmentDTO>>> GetDepartments([FromQuery] QueryParamsDTO queryParams)
            {
                var sortableFields = new Dictionary<string, Expression<Func<Department, object>>>
                {
                    ["DepartmentName"] = d => d.DepartmentName,
                    ["DepartmentCode"] = d => d.DepartmentCode,
                    ["CreatedAt"] = d => d.CreatedAt,
                    ["DepartmentId"] = d => d.DepartmentId
                };

                Expression<Func<Department, bool>>? searchPredicate = null;
                if (!string.IsNullOrWhiteSpace(queryParams.Search))
                {
                    var search = queryParams.Search.Trim().ToLower();
                    searchPredicate = d => (d.DepartmentName != null && d.DepartmentName.ToLower().Contains(search))
                                        || (d.DepartmentCode != null && d.DepartmentCode.ToLower().Contains(search))
                                        || (d.Description != null && d.Description.ToLower().Contains(search));
                }

                var result = await _context.Departments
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
