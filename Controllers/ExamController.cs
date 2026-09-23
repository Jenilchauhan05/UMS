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
    public class ExamController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ExamController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseExamDTO>>> GetExams([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Exam, object>>>
            {
                ["ExamName"] = e => e.ExamName,
                ["ExamDate"] = e => e.ExamDate,
                ["ExamType"] = e => e.ExamType,
                ["ExamId"] = e => e.ExamId
            };

            Expression<Func<Exam, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = e => (e.ExamName != null && e.ExamName.ToLower().Contains(search))
                                    || (e.ExamType != null && e.ExamType.ToLower().Contains(search));
            }

            var result = await _context.Exams
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    e => new ResponseExamDTO
                    {
                        ExamId = e.ExamId,
                        SemesterId = e.SemesterId,
                        SemesterName = e.Semester != null ? e.Semester.SemesterName : string.Empty,
                        ExamName = e.ExamName,
                        ExamType = e.ExamType
                    },
                    defaultSortKey: "ExamName");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseExamDTO>> GetExam(int id)
        {
            var exam = await _context.Exams
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(e => e.ExamId == id);

            if (exam == null)
            {
                return NotFound();
            }
            var responseExam = new ResponseExamDTO
            {
                ExamId = exam.ExamId,
                SemesterId = exam.SemesterId,
                SemesterName = exam.Semester != null ? exam.Semester.SemesterName : string.Empty,
                ExamName = exam.ExamName,
                ExamType = exam.ExamType
            };
            return Ok(responseExam);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseExamDTO>> PostExam(CreateExamDTO dto)
        {
            var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
            if (!semesterExists)
            {
                return BadRequest("semester does not exist");
            }
            var alreadyExists = await _context.Exams.AnyAsync(e =>
                e.SemesterId == dto.SemesterId && e.ExamName == dto.ExamName);
            if (alreadyExists)
            {
                return Conflict("this exam already exist for this semester");
            }
            var exam = new Exam
            {
                SemesterId = dto.SemesterId,
                ExamName = dto.ExamName,
                ExamType = dto.ExamType
            };
            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            var saved = await _context.Exams
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(e => e.ExamId == exam.ExamId);

            var response = new ResponseExamDTO
            {
                ExamId = saved!.ExamId,
                SemesterId = saved.SemesterId,
                ExamName = saved.ExamName,
                ExamType = saved.ExamType
            };

            return CreatedAtAction(nameof(GetExam), new { id = exam.ExamId }, response);
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateExam(int id, UpdateExamDTO dto)
        {
            var existingExam = await _context.Exams.FindAsync(id);

            if (existingExam == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.SemesterId))
            {
                var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
                if (!semesterExists)
                {
                    return BadRequest("semester does not exist");
                }
                existingExam.SemesterId = dto.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(dto.ExamName))
            {
                existingExam.ExamName = dto.ExamName;
            }
            if (!string.IsNullOrWhiteSpace(dto.ExamType))
            {
                existingExam.ExamType = dto.ExamType;
            }
            try
            {
                await _context.SaveChangesAsync();
                
                var saved = await _context.Exams
                    .Include(e => e.Semester)
                        .ThenInclude(s => s.Course)
                    .FirstOrDefaultAsync(e => e.ExamId == existingExam.ExamId);

                var response = new ResponseExamDTO
                {
                    ExamId = saved!.ExamId,
                    SemesterId = saved.SemesterId,
                    SemesterName = saved.Semester != null ? saved.Semester.SemesterName : string.Empty,
                    ExamName = saved.ExamName,
                    ExamType = saved.ExamType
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
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.Exams.FindAsync(id);
            if (exam == null)
            {
                return NotFound();
            }

            _context.Exams.Remove(exam);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        private async Task<bool> ExamExistsAsync(int id)
        {
            return await _context.Exams.AnyAsync(e => e.ExamId == id);
        }
    }
}
