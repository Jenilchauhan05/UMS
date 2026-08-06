using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollments()
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                        .ThenInclude(c => c.Department)
                .ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetEnrollment(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Semester)
                    .ThenInclude(s => s.Course)
                        .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return enrollment;
        }
        [HttpPost]
        public async Task<ActionResult<Enrollment>> CreateEnrollment(Enrollment enrollment)
        {
            if (await EnrollmentExistsAsync(enrollment.EnrollmentId))
            {
                return Conflict("Enrollment with the same ID already exists.");
            }
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetEnrollment", new { id = enrollment.EnrollmentId }, enrollment);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, Enrollment enrollment)
        {
            var existingEnrollment = await _context.Enrollments.FindAsync(id);
            if (existingEnrollment == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(enrollment.StudentId))
            {
                existingEnrollment.StudentId = enrollment.StudentId;
            }
            if (!string.IsNullOrWhiteSpace(enrollment.SemesterId))
            {
                existingEnrollment.SemesterId = enrollment.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(enrollment.AcademicYear))
            {
                existingEnrollment.AcademicYear = enrollment.AcademicYear;
            }
            if (enrollment.AdmissionDate != default(DateTime))
            {
                existingEnrollment.AdmissionDate = enrollment.AdmissionDate;
            }
            if (!string.IsNullOrWhiteSpace(enrollment.Status.ToString()))
            {
                existingEnrollment.Status = enrollment.Status;
            }
            if (!string.IsNullOrWhiteSpace(enrollment.Division))
            {
                existingEnrollment.Division = enrollment.Division;
            }
            if (enrollment.RollNo > 0)
            {
                existingEnrollment.RollNo = enrollment.RollNo;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingEnrollment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> EnrollmentExistsAsync(int id)
        {
            return await _context.Enrollments.AnyAsync(e => e.EnrollmentId == id);
        }
    }
}
