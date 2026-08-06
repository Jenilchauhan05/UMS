using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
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
        public async Task<ActionResult<IEnumerable<Semester>>> GetSemesters()
        {
            return await _context.Semesters.Include(s => s.Course).ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Semester>> GetSemester(string id)
        {
            var semester = await _context.Set<Semester>()
                    .Include(s => s.Course)
                    .FirstOrDefaultAsync(s => s.SemesterId == id);
            if (semester == null)
            {
                return NotFound();
            }
            return semester;
        }
        [HttpPost]
        public async Task<ActionResult<Semester>> CreateSemester(Semester semester)
        {
            if (string.IsNullOrWhiteSpace(semester.SemesterId))
            {
                return BadRequest("SemesterId is required.");
            }

            if (SemesterExists(semester.SemesterId))
            {
                return Conflict("Semester already exists.");
            }
            _context.Semesters.Add(semester);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSemester), new { id = semester.SemesterId }, semester);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSemester(string id, Semester semester)
        {
            var existingSemester = await _context.Semesters.FindAsync(id);
            if (existingSemester == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(semester.SemesterName))
            {
                existingSemester.SemesterName = semester.SemesterName;
            }
            if (semester.SemesterNumber > 0)
            {
                existingSemester.SemesterNumber = semester.SemesterNumber;
            }
            if (!string.IsNullOrWhiteSpace(semester.CourseId))
            {
                existingSemester.CourseId = semester.CourseId;
            }
            if (semester.IsActive != existingSemester.IsActive)
            {
                existingSemester.IsActive = semester.IsActive;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingSemester);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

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
