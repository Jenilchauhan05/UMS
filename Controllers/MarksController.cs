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
    public class MarksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MarksController(AppDbContext context)
        {
            _context = context;
        }
        private Task<bool> SameSemesterAsync(int enrollmentId, string subjectId, int examId) =>
            _context.Enrollments.AnyAsync(e => e.EnrollmentId == enrollmentId &&
                _context.Subjects.Any(s => s.SubjectId == subjectId && s.SemesterId == e.SemesterId) &&
                _context.Exams.Any(x => x.ExamId == examId && x.SemesterId == e.SemesterId));

        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseMarksDTO>>> GetMarks([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Marks, object>>>
            {
                ["MarksId"] = m => m.MarksId,
                ["InternalMarks"] = m => m.InternalMarks,
                ["ExternalMarks"] = m => m.ExternalMarks,
                ["StudentName"] = m => m.Enrollment != null && m.Enrollment.Student != null ? m.Enrollment.Student.StudentName : string.Empty,
                ["SubjectName"] = m => m.Subject != null ? m.Subject.SubjectName : string.Empty,
                ["ExamName"] = m => m.Exam != null ? m.Exam.ExamName : string.Empty
            };

            Expression<Func<Marks, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = m => (m.Enrollment != null && m.Enrollment.Student != null && m.Enrollment.Student.StudentName.ToLower().Contains(search))
                                    || (m.Subject != null && m.Subject.SubjectName.ToLower().Contains(search))
                                    || (m.Exam != null && m.Exam.ExamName.ToLower().Contains(search));
            }

            var result = await _context.Marks
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    m => new ResponseMarksDTO
                    {
                        MarksId = m.MarksId,
                        EnrollmentId = m.EnrollmentId,
                        StudentName = m.Enrollment != null && m.Enrollment.Student != null ? m.Enrollment.Student.StudentName : "",
                        SubjectId = m.SubjectId,
                        SubjectName = m.Subject != null ? m.Subject.SubjectName : "",
                        ExamId = m.ExamId,
                        ExamName = m.Exam != null ? m.Exam.ExamName : "",
                        InternalMarks = m.InternalMarks,
                        ExternalMarks = m.ExternalMarks
                    },
                    defaultSortKey: "MarksId");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseMarksDTO>> GetMarks(int id)
        {
            var marks = await _context.Marks
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .FirstOrDefaultAsync(m => m.MarksId == id);
            if (marks == null)
            {
                return NotFound();
            }
            var responseMarksDTO = new ResponseMarksDTO
            {
                MarksId = marks.MarksId,
                EnrollmentId = marks.EnrollmentId,
                StudentName = marks.Enrollment != null && marks.Enrollment.Student != null ? marks.Enrollment.Student.StudentName : "",
                SubjectId = marks.SubjectId,
                SubjectName = marks.Subject != null ? marks.Subject.SubjectName : "",
                ExamId = marks.ExamId,
                ExamName = marks.Exam != null ? marks.Exam.ExamName : "",
                InternalMarks = marks.InternalMarks,
                ExternalMarks = marks.ExternalMarks
            };
            return Ok(responseMarksDTO);
        }
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost]
        public async Task<ActionResult<ResponseMarksDTO>> PostMarks(CreateMarksDTO dto)
        {
            if (User.IsInRole("Faculty") && !await _context.CanRecordAsync(dto.EnrollmentId, dto.SubjectId, dto.ExamId))
                return Forbid();

            var enrollmentExists = await _context.Enrollments.AnyAsync(e => e.EnrollmentId == dto.EnrollmentId);
            if (!enrollmentExists)
            {
                return BadRequest("Enrollment with this ID does not exist.");
            }
            var subjectExists = await _context.Subjects.AnyAsync(s => s.SubjectId == dto.SubjectId);
            if (!subjectExists)
            {
                return BadRequest("Subject with this ID does not exist.");
            }
            var examExists = await _context.Exams.AnyAsync(e => e.ExamId == dto.ExamId);
            if (!examExists)
            {
                return BadRequest("Exam with this ID does not exist.");
            }
            if (!await SameSemesterAsync(dto.EnrollmentId, dto.SubjectId, dto.ExamId))
                return BadRequest("Enrollment, subject and exam must belong to the same semester.");

            var alreadyExists = await _context.Marks.AnyAsync(m =>
                m.EnrollmentId == dto.EnrollmentId &&
                m.SubjectId == dto.SubjectId &&
                m.ExamId == dto.ExamId);
            if (alreadyExists)
            {
                return Conflict("Marks with this ID already exists.");
            }
            var marks = new Marks
            {
                EnrollmentId = dto.EnrollmentId,
                SubjectId = dto.SubjectId,
                ExamId = dto.ExamId,
                InternalMarks = dto.InternalMarks,
                ExternalMarks = dto.ExternalMarks
            };
            _context.Marks.Add(marks);
            await _context.SaveChangesAsync();

            var savedMarks = await _context.Marks
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(m => m.Subject)
                .Include(m => m.Exam)
                .FirstOrDefaultAsync(m => m.MarksId == marks.MarksId);

            var responseMarksDTO = new ResponseMarksDTO
            {
                MarksId = savedMarks!.MarksId,
                EnrollmentId = savedMarks.EnrollmentId,
                StudentName = savedMarks.Enrollment != null && savedMarks.Enrollment.Student != null ? savedMarks.Enrollment.Student.StudentName : "",
                SubjectId = savedMarks.SubjectId,
                SubjectName = savedMarks.Subject != null ? savedMarks.Subject.SubjectName : "",
                ExamId = savedMarks.ExamId,
                ExamName = savedMarks.Exam != null ? savedMarks.Exam.ExamName : "",
                InternalMarks = savedMarks.InternalMarks,
                ExternalMarks = savedMarks.ExternalMarks
            };
            return CreatedAtAction("GetMarks", new { id = marks.MarksId }, responseMarksDTO);
        }
        [Authorize(Roles = "Admin,Faculty")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateMarks(int id, UpdateMarksDTO dto)
        {
            var existingMarks = await _context.Marks.FindAsync(id);
            if (existingMarks == null) {
                return NotFound();
            }
            if (User.IsInRole("Faculty") &&
                (existingMarks.EnrollmentId != dto.EnrollmentId || existingMarks.SubjectId != dto.SubjectId ||
                 existingMarks.ExamId != dto.ExamId || !await _context.CanRecordAsync(dto.EnrollmentId, dto.SubjectId, dto.ExamId)))
                return Forbid();

            if (dto.EnrollmentId > 0)
            {
                existingMarks.EnrollmentId = dto.EnrollmentId;
            }
            if (!string.IsNullOrWhiteSpace(dto.SubjectId))
            {
                existingMarks.SubjectId = dto.SubjectId;
            }
            if (dto.ExamId > 0)
            {
                existingMarks.ExamId = dto.ExamId;
            }
            if (!await SameSemesterAsync(existingMarks.EnrollmentId, existingMarks.SubjectId, existingMarks.ExamId))
                return BadRequest("Enrollment, subject and exam must belong to the same semester.");
            if (await _context.Marks.AnyAsync(m => m.MarksId != id &&
                m.EnrollmentId == existingMarks.EnrollmentId && m.SubjectId == existingMarks.SubjectId &&
                m.ExamId == existingMarks.ExamId))
                return Conflict("Marks already exist for this enrollment, subject and exam.");

            if (dto.InternalMarks >= 0)
            {
                existingMarks.InternalMarks = dto.InternalMarks;
            }
            if (dto.ExternalMarks >= 0)
            {
                existingMarks.ExternalMarks = dto.ExternalMarks;
            }
            try
            {
                await _context.SaveChangesAsync();

                var savedMarks = await _context.Marks
                    .Include(m => m.Enrollment)
                        .ThenInclude(e => e!.Student)
                    .Include(m => m.Subject)
                    .Include(m => m.Exam)
                    .FirstOrDefaultAsync(m => m.MarksId == existingMarks.MarksId);

                var responseMarksDTO = new ResponseMarksDTO
                {
                    MarksId = savedMarks!.MarksId,
                    EnrollmentId = savedMarks.EnrollmentId,
                    StudentName = savedMarks.Enrollment != null && savedMarks.Enrollment.Student != null ? savedMarks.Enrollment.Student.StudentName : "",
                    SubjectId = savedMarks.SubjectId,
                    SubjectName = savedMarks.Subject != null ? savedMarks.Subject.SubjectName : "",
                    ExamId = savedMarks.ExamId,
                    ExamName = savedMarks.Exam != null ? savedMarks.Exam.ExamName : "",
                    InternalMarks = savedMarks.InternalMarks,
                    ExternalMarks = savedMarks.ExternalMarks
                };
                return Ok(responseMarksDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMarks(int id)
        {
            var marks = await _context.Marks.FindAsync(id);
            if (marks == null)
            {
                return NotFound();
            }
            _context.Marks.Remove(marks);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> MarksExistsAsync(int id)
        {
            return await _context.Marks.AnyAsync(m => m.MarksId == id);
        }
    }
}
