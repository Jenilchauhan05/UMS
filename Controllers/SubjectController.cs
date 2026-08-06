using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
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
        public async Task<ActionResult<IEnumerable<Subject>>> GetSubjects()
        {
            return await _context.Subjects.Include(s => s.Semester).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Subject>> GetSubject(string id)
        {
            var subject = await _context.Set<Subject>()
                    .Include(s => s.Semester)
                    .FirstOrDefaultAsync(s => s.SubjectId == id);
            if (subject == null)
            {
                return NotFound();
            }
            return subject;
        }
        [HttpPost]
        public async Task<ActionResult<Subject>> CreateSubject(Subject subject)
        {
            if (string.IsNullOrWhiteSpace(subject.SubjectId))
            {
                return BadRequest("SubjectId is required.");
            }
            if (await SubjectExistsAsync(subject.SubjectId))
            {
                return Conflict("Subject already exists.");
            }
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSubject), new { id = subject.SubjectId }, subject);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSubject(string id, Subject subject)
        {
            var existingSubject = await _context.Subjects.FindAsync(id);
            if (existingSubject == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(subject.SubjectName))
            {
                existingSubject.SubjectName = subject.SubjectName;
            }
            if (!string.IsNullOrWhiteSpace(subject.SemesterId))
            {
                existingSubject.SemesterId = subject.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(subject.SubjectCode))
            {
                existingSubject.SubjectCode = subject.SubjectCode;
            }
            if (subject.Credits != 0)
            {
                existingSubject.Credits = subject.Credits;
            }
            if (subject.IsActive != existingSubject.IsActive)
            {
                existingSubject.IsActive = subject.IsActive;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingSubject);
            }
            catch(Exception ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(string id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound();
            }
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> SubjectExistsAsync(string id)
        {
            return await _context.Subjects.AnyAsync(s => s.SubjectId == id);
        }
    }
}
