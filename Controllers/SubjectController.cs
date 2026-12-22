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
    public class SubjectController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SubjectController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseSubjectDTO>>> GetSubjects([FromQuery] QueryParamsDTO queryParams,
            [FromQuery] bool? isActive = null, [FromQuery] string? courseId = null, [FromQuery] string? semesterId = null)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Subject, object>>>
            {
                ["SubjectName"] = s => s.SubjectName,
                ["SubjectCode"] = s => s.SubjectCode,
                ["Credits"] = s => s.Credits,
                ["SubjectId"] = s => s.SubjectId,
                ["SemesterName"] = s => s.Semester!.SemesterName,
                ["CourseName"] = s => s.Semester!.Course!.CourseName,
                ["IsActive"] = s => s.IsActive
            };

            Expression<Func<Subject, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = s => (s.SubjectName != null && s.SubjectName.ToLower().Contains(search))
                                    || (s.SubjectCode != null && s.SubjectCode.ToLower().Contains(search));
            }

            var query = _context.Subjects.AsNoTracking();
            if (isActive.HasValue) query = query.Where(row => row.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(courseId)) query = query.Where(row => row.Semester!.CourseId == courseId);
            if (!string.IsNullOrWhiteSpace(semesterId)) query = query.Where(row => row.SemesterId == semesterId);

            var result = await query
                .Include(s => s.Semester)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    s => new ResponseSubjectDTO
                    {
                        SubjectId = s.SubjectId,
                        SemesterId = s.SemesterId,
                        SemesterName = s.Semester != null ? s.Semester.SemesterName : string.Empty,
                        SubjectName = s.SubjectName,
                        SubjectCode = s.SubjectCode,
                        Credits = s.Credits,
                        IsActive = s.IsActive
                    },
                    defaultSortKey: "SubjectName");

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseSubjectDTO>> GetSubject(string id)
        {
            var subject = await _context.Subjects
                .Include(s => s.Semester)
                .FirstOrDefaultAsync(s => s.SubjectId == id);
            if (subject == null)
            {
                return NotFound();
            }
            var responseSubject = new ResponseSubjectDTO
            {
                SubjectId = subject.SubjectId,
                SemesterId = subject.SemesterId,
                SemesterName = subject.Semester != null ? subject.Semester.SemesterName : string.Empty,
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                Credits = subject.Credits,
                IsActive = subject.IsActive
            };
            return Ok(responseSubject);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseSubjectDTO>> CreateSubject(CreateSubjectDTO dto)
        {
            var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
            if (!semesterExists)
            {
                return BadRequest("Semester does not exist.");
            }
            var codeExists = await _context.Subjects.AnyAsync(s => s.SubjectCode == dto.SubjectCode);
            if (codeExists)
            {
                return BadRequest("Subject code already exists.");
            }
            var subject = new Subject
            {
                SubjectId = Guid.NewGuid().ToString()   ,
                SemesterId = dto.SemesterId,
                SubjectName = dto.SubjectName,
                SubjectCode = dto.SubjectCode,
                Credits = dto.Credits
            };
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            var semester = await _context.Semesters.FindAsync(subject.SemesterId);
            var responseSubject = new ResponseSubjectDTO
            {
                SubjectId = subject.SubjectId,
                SemesterId = subject.SemesterId,
                SemesterName = semester != null ? semester.SemesterName : string.Empty,
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                Credits = subject.Credits,
                IsActive = subject.IsActive
            };
            return CreatedAtAction(nameof(GetSubject), new { id = subject.SubjectId }, responseSubject);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSubject(string id, UpdateSubjectDTO dto)
        {
            var existingSubject = await _context.Subjects.FindAsync(id);
            if (existingSubject == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.SubjectName))
            {
                existingSubject.SubjectName = dto.SubjectName;
            }
            if (!string.IsNullOrWhiteSpace(dto.SemesterId) && dto.SemesterId != existingSubject.SemesterId)
            {
                var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
                if (!semesterExists)
                {
                    return BadRequest("Semester does not exist.");
                }
                existingSubject.SemesterId = dto.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(dto.SubjectCode) && dto.SubjectCode != existingSubject.SubjectCode)
            {
                var codeExists = await _context.Subjects.AnyAsync(s => s.SubjectCode == dto.SubjectCode);
                if (codeExists)
                {
                    return BadRequest("Subject code already exists.");
                }
                existingSubject.SubjectCode = dto.SubjectCode;
            }
            if (dto.Credits > 0)
            {
                existingSubject.Credits = dto.Credits;
            }
            existingSubject.IsActive = dto.IsActive;
            try
            {
                await _context.SaveChangesAsync();
                var semester = await _context.Semesters.FindAsync(existingSubject.SemesterId);
                var responseSubject = new ResponseSubjectDTO
                {
                    SubjectId = existingSubject.SubjectId,
                    SemesterId = existingSubject.SemesterId,
                    SemesterName = semester != null ? semester.SemesterName : string.Empty,
                    SubjectName = existingSubject.SubjectName,
                    SubjectCode = existingSubject.SubjectCode,
                    Credits = existingSubject.Credits,
                    IsActive = existingSubject.IsActive
                };
                return Ok(responseSubject);
            }
            catch(Exception ex) {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(string id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }
            if (await _context.Attendances.AnyAsync(row => row.SubjectId == id) ||
                await _context.Marks.AnyAsync(row => row.SubjectId == id) ||
                await _context.AttendanceLogs.AnyAsync(row => row.SubjectId == id))
                return Conflict("This subject is in use. Reassign linked records before deleting it.");

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }

        private async Task<bool> SubjectExistsAsync(string id)
        {
            return await _context.Subjects.AnyAsync(s => s.SubjectId == id);
        }
    }
}
