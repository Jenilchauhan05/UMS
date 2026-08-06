using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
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
        public async Task<ActionResult<IEnumerable<Exam>>> GetExams()
        {
            return await _context.Exams
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                        .ThenInclude(c => c.Department)
                .ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Exam>> GetExam(int id)
        {
            var exam = await _context.Exams
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                        .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(e => e.ExamId == id);

            if (exam == null)
            {
                return NotFound();
            }

            return exam;
        }
        [HttpPost]
        public async Task<ActionResult<Exam>> PostExam(Exam exam)
        {
            if (await ExamExistsAsync(exam.ExamId))
            {
                return Conflict("Exam with this ID already exists.");
            }
            bool exists = await _context.Exams.AnyAsync(e =>
            e.SemesterId == exam.SemesterId &&
            e.ExamName == exam.ExamName);

            if (exists)
            {
                return Conflict("This exam already exists.");
            }
            _context.Exams.Add(exam);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExam", new { id = exam.ExamId }, exam);
        }
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateExam(int id, Exam exam)
        {
            var existingExam = await _context.Exams.FindAsync(id);

            if (existingExam == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(exam.SemesterId))
            {
                existingExam.SemesterId = exam.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(exam.ExamName))
            {
                existingExam.ExamName = exam.ExamName;
            }
            if (exam.ExamDate != DateTime.MinValue)
            {
                existingExam.ExamDate = exam.ExamDate;
            }
            if (!string.IsNullOrWhiteSpace(exam.ExamType))
            {
                existingExam.ExamType = exam.ExamType;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingExam);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Exam>> DeleteExam(int id)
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
