using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MarksController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Marks>>> GetMarks()
        {
            return await _context.Marks
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e.Semester)
                    .ThenInclude(s => s.Course)
                    .ThenInclude(c => c.Department)
                .ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Marks>> GetMarks(int id)
        {
            var marks = await _context.Marks
                .Include(m => m.Enrollment)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(m => m.MarksId == id);
            if (marks == null)
            {
                return NotFound();
            }
            return marks;
        }
        [HttpPost]
        public async Task<ActionResult<Marks>> PostMarks(Marks marks)
        {
            if (await MarksExistsAsync(marks.MarksId))
            {
                return Conflict("Marks with this ID already exists.");
            }
            bool exists = await _context.Marks.AnyAsync(m =>
            m.EnrollmentId == marks.EnrollmentId &&
            m.SubjectId == marks.SubjectId &&
            m.ExamId == marks.ExamId);

            if (exists)
            {
                return Conflict("Marks already exist for this student, subject and exam.");
            }
            _context.Marks.Add(marks);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetMarks", new { id = marks.MarksId }, marks);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateMarks(int id, Marks marks)
        {
            var existingMarks = await _context.Marks.FindAsync(id);
            if (existingMarks == null) {
                return NotFound();
            }
            if (marks.EnrollmentId > 0)
            {
                existingMarks.EnrollmentId = marks.EnrollmentId;
            }
            if (!string.IsNullOrWhiteSpace(marks.SubjectId))
            {
                existingMarks.SubjectId = marks.SubjectId;
            }
            if (marks.ExamId > 0)
            {
                existingMarks.ExamId = marks.ExamId;
            }
            if (marks.InternalMarks >= 0)
            {
                existingMarks.InternalMarks = marks.InternalMarks;
            }
            if (marks.ExternalMarks >= 0)
            {
                existingMarks.ExternalMarks = marks.ExternalMarks;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingMarks);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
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
