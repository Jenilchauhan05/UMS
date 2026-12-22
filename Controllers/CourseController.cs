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
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseCourseDTO>>> GetCourses([FromQuery] QueryParamsDTO queryParams,
            [FromQuery] bool? isActive = null, [FromQuery] string? departmentId = null)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Course, object>>>
            {
                ["CourseName"] = c => c.CourseName,
                ["CourseCode"] = c => c.CourseCode,
                ["Duration"] = c => c.Duration,
                ["CreatedAt"] = c => c.CreatedAt,
                ["CourseId"] = c => c.CourseId,
                ["DepartmentName"] = c => c.Department!.DepartmentName,
                ["IsActive"] = c => c.IsActive
            };

            Expression<Func<Course, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = c => (c.CourseName != null && c.CourseName.ToLower().Contains(search))
                                    || (c.CourseCode != null && c.CourseCode.ToLower().Contains(search))
                                    || (c.Description != null && c.Description.ToLower().Contains(search));
            }

            var query = _context.Courses.AsNoTracking();
            if (isActive.HasValue) query = query.Where(row => row.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(departmentId)) query = query.Where(row => row.DepartmentId == departmentId);

            var result = await query
                .Include(c => c.Department)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    c => new ResponseCourseDTO
                    {
                        CourseId = c.CourseId,
                        DepartmentId = c.DepartmentId,
                        DepartmentName = c.Department != null ? c.Department.DepartmentName : "",
                        CourseName = c.CourseName,
                        CourseCode = c.CourseCode,
                        Duration = c.Duration,
                        Description = c.Description,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    },
                    defaultSortKey: "CourseName");

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseCourseDTO>> GetCourse(string id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }
            var responseCourse = new ResponseCourseDTO
            {
                CourseId = course.CourseId,
                DepartmentId = course.DepartmentId,
                DepartmentName = course.Department != null ? course.Department.DepartmentName : "",
                CourseName = course.CourseName,
                CourseCode = course.CourseCode,
                Duration = course.Duration,
                Description = course.Description,
                IsActive = course.IsActive,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
            return Ok(responseCourse);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseCourseDTO>> CreateCourse(CreateCourseDTO dto)
        {
            var departmentExists = await _context.Departments
                .AnyAsync(d => d.DepartmentId == dto.DepartmentId);

            if (!departmentExists)
            {
                return NotFound();
            }

            var course = new Course
            {
                CourseId = Guid.NewGuid().ToString(),
                DepartmentId = dto.DepartmentId,
                CourseName = dto.CourseName,
                CourseCode = dto.CourseCode,
                Duration = dto.Duration,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            var department = await _context.Departments.FindAsync(dto.DepartmentId);
            var responseCourse = new ResponseCourseDTO
            {
                CourseId = course.CourseId,
                DepartmentId = course.DepartmentId,
                DepartmentName = department != null ? department.DepartmentName : "",
                CourseName = course.CourseName,
                CourseCode = course.CourseCode,
                Duration = course.Duration,
                Description = course.Description,
                IsActive = course.IsActive,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
            return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, responseCourse);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateCourse(string id, UpdateCourseDTO dto, [FromQuery] bool clearDescription = false)
        {
            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.DepartmentId) && dto.DepartmentId != existingCourse.DepartmentId)
            {
                var departmentExists = await _context.Departments
                    .AnyAsync(d => d.DepartmentId == dto.DepartmentId);
                if (!departmentExists)
                {
                    return NotFound();
                }
                existingCourse.DepartmentId = dto.DepartmentId;
            }
            if (!string.IsNullOrWhiteSpace(dto.CourseName))
            {
                existingCourse.CourseName = dto.CourseName;
            }
            if (!string.IsNullOrWhiteSpace(dto.CourseCode))
            {
                existingCourse.CourseCode = dto.CourseCode;
            }
            if (dto.Duration > 0)
            {
                existingCourse.Duration = dto.Duration;
            }
            if (clearDescription) existingCourse.Description = string.Empty;
            else if (!string.IsNullOrWhiteSpace(dto.Description))
            {
                existingCourse.Description = dto.Description;
            }
            existingCourse.IsActive = dto.IsActive;
            existingCourse.UpdatedAt = DateTime.UtcNow;
            try
            {
                await _context.SaveChangesAsync();
                var department = await _context.Departments.FindAsync(existingCourse.DepartmentId);
                var responseCourse = new ResponseCourseDTO
                {
                    CourseId = existingCourse.CourseId,
                    DepartmentId = existingCourse.DepartmentId,
                    DepartmentName = department != null ? department.DepartmentName : "",
                    CourseName = existingCourse.CourseName,
                    CourseCode = existingCourse.CourseCode,
                    Duration = existingCourse.Duration,
                    Description = existingCourse.Description,
                    IsActive = existingCourse.IsActive,
                    CreatedAt = existingCourse.CreatedAt,
                    UpdatedAt = existingCourse.UpdatedAt
                };
                return Ok(responseCourse);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating course: {ex.Message}");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(string id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            if (await _context.Semesters.AnyAsync(row => row.CourseId == id))
                return Conflict("This course is in use. Reassign linked records before deleting it.");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }

        private bool CourseExists(string id)
        {
            return _context.Courses.Any(e => e.CourseId == id);
        }
    }
}
