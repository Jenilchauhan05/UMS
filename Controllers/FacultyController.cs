using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FacultyController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Faculty>>> GetFaculties()
        {
            return await _context.Faculties.Include(f => f.User).Include(f => f.Semester).ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Faculty>> GetFaculty(string id)
        {
            var faculty = await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Semester)
                .ThenInclude(s => s.Course)
                .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(f => f.FacultyId == id);
            if (faculty == null)
            {
                return NotFound();
            }
            return faculty;
        }
        [HttpPost]
        public async Task<ActionResult<Faculty>> PostFaculty(Faculty faculty)
        {
            if (await FacultyExistsAsync(faculty.FacultyId))
            {
                return Conflict("Faculty with the same ID already exists.");
            }
            _context.Faculties.Add(faculty);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetFaculty", new { id = faculty.FacultyId }, faculty);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateFaculty(string id, Faculty faculty)
        {
            var existingFaculty = await _context.Faculties.FindAsync(id);
            if (existingFaculty == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(faculty.FacultyName))
            {
                existingFaculty.FacultyName = faculty.FacultyName;
            }
            if (!string.IsNullOrWhiteSpace(faculty.Designation))
            {
                existingFaculty.Designation = faculty.Designation;
            }
            if (faculty.Experience > 0)
            {
                existingFaculty.Experience = faculty.Experience;
            }
            if (!string.IsNullOrWhiteSpace(faculty.OfficeNumber))
            {
                existingFaculty.OfficeNumber = faculty.OfficeNumber;
            }
            if (!string.IsNullOrWhiteSpace(faculty.Phone))
            {
                existingFaculty.Phone = faculty.Phone;
            }
            if (!string.IsNullOrWhiteSpace(faculty.Photo))
            {
                existingFaculty.Photo = faculty.Photo;
            }
            if (!string.IsNullOrWhiteSpace(faculty.SemesterId))
            {
                existingFaculty.SemesterId = faculty.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(faculty.FacultyCode))
            {
                existingFaculty.FacultyCode = faculty.FacultyCode;
            }
            if (faculty.UserId > 0)
            {
                existingFaculty.UserId = faculty.UserId;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingFaculty);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFaculty(string id)
        {
            var faculty = await _context.Faculties.FindAsync(id);
            if (faculty == null)
            {
                return NotFound();
            }
            _context.Faculties.Remove(faculty);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> FacultyExistsAsync(string id)
        {
            return await _context.Faculties.AnyAsync(f => f.FacultyId == id);
        }
    }
}
