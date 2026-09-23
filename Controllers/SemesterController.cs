using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using System;
using Microsoft.AspNetCore.Authorization;
using UMS.Common;
using System.Linq.Expressions;

namespace UMS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SemesterController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SemesterController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseSemesterDTO>>> GetSemesters([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Semester, object>>>
            {
                ["SemesterName"] = s => s.SemesterName,
                ["SemesterNumber"] = s => s.SemesterNumber,
                ["SemesterId"] = s => s.SemesterId
            };

            Expression<Func<Semester, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = s => (s.SemesterName != null && s.SemesterName.ToLower().Contains(search))
                                    || (s.Course != null && s.Course.CourseName.ToLower().Contains(search));
            }

            var result = await _context.Semesters
                .Include(s => s.Course)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    s => new ResponseSemesterDTO
                    {
                        SemesterId = s.SemesterId,
                        CourseId = s.CourseId,
                        CourseName = s.Course != null ? s.Course.CourseName : string.Empty,
                        SemesterName = s.SemesterName,
                        SemesterNumber = s.SemesterNumber,
                        IsActive = s.IsActive
                    },
                    defaultSortKey: "SemesterNumber");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseSemesterDTO>> GetSemester(string id)
        {
            var semester = await _context.Semesters
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.SemesterId == id);
            if (semester == null)
            {
                return NotFound();
            }
            var response = new ResponseSemesterDTO
            {
                SemesterId = semester.SemesterId,
                CourseId = semester.CourseId,
                CourseName = semester.Course != null ? semester.Course.CourseName : string.Empty,
                SemesterName = semester.SemesterName,
                SemesterNumber = semester.SemesterNumber,
                IsActive = semester.IsActive
            };
            return Ok(response);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseSemesterDTO>> CreateSemester(CreateSemesterDTO dto)
        {
            var CourseExists = await _context.Courses.AnyAsync(c => c.CourseId == dto.CourseId);
            if (!CourseExists)
            {
                return BadRequest("Course not found.");
            }

            var semester = new Semester
            {
                SemesterId = Guid.NewGuid().ToString(),
                CourseId = dto.CourseId,
                SemesterName = dto.SemesterName,
                SemesterNumber = dto.SemesterNumber,
            };
            _context.Semesters.Add(semester);
            await _context.SaveChangesAsync();

            var course = await _context.Courses.FindAsync(dto.CourseId);
            var response = new ResponseSemesterDTO
            {
                SemesterId = semester.SemesterId,
                CourseId = semester.CourseId,
                CourseName = course?.CourseName ?? string.Empty,
                SemesterName = semester.SemesterName,
                SemesterNumber = semester.SemesterNumber,
                IsActive = semester.IsActive,
            };
            return CreatedAtAction(nameof(GetSemester), new { id = semester.SemesterId }, response);
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSemester(string id, UpdateSemesterDTO dto)
        {
            var existingSemester = await _context.Semesters.FindAsync(id);
            if (existingSemester == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.CourseId) && dto.CourseId != existingSemester.CourseId)
            {
                var courseExists = await _context.Courses.AnyAsync(c => c.CourseId == dto.CourseId);
                if (!courseExists)
                {
                    return BadRequest("Course not found.");
                }
                existingSemester.CourseId = dto.CourseId;
            }
            if (!string.IsNullOrWhiteSpace(dto.SemesterName))
            {
                existingSemester.SemesterName = dto.SemesterName;
            }
            if (dto.SemesterNumber > 0)
            {
                existingSemester.SemesterNumber = dto.SemesterNumber;
            }
            existingSemester.IsActive = dto.IsActive;
            try
            {
                await _context.SaveChangesAsync();
                var course = await _context.Courses.FindAsync(existingSemester.CourseId);
                var response = new ResponseSemesterDTO
                {
                    SemesterId = existingSemester.SemesterId,
                    CourseId = existingSemester.CourseId,
                    CourseName = course?.CourseName ?? string.Empty,
                    SemesterName = existingSemester.SemesterName,
                    SemesterNumber = existingSemester.SemesterNumber,
                    IsActive = existingSemester.IsActive,
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteSemester(string id)
        {
            var semester = await _context.Semesters.FindAsync(id);
            if (semester == null)
            {
                return NotFound();
            }
            _context.Semesters.Remove(semester);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private bool SemesterExists(string id)
        {
            return _context.Semesters.Any(e => e.SemesterId == id);
        }
    }
}
