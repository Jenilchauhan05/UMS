using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Attendance>>> GetAttendances ()
        {
            return await _context.Attendances
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e.Semester)       
                    .ThenInclude(s => s.Course)
                    .ThenInclude(c => c.Department)
                .Include(a => a.Subject)
            .ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Attendance>> GetAttendance(int id)
        {
            var Attendance = await _context.Attendances
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.AttendanceId == id);

            if (Attendance == null)
            {
                return NotFound();
            }

            return Attendance;
        }
        [HttpPost]
        public async Task<ActionResult<Attendance>> PostAttendance(Attendance Attendance)
        {
            if (await AttendanceExists(Attendance.AttendanceId))
            {
                return Conflict("Attendance with this ID already exists.");
            }
            bool exists = await _context.Attendances.AnyAsync(a =>
            a.EnrollmentId == Attendance.EnrollmentId &&
            a.SubjectId == Attendance.SubjectId);
            if (exists)
            {
                return Conflict("Attendance already exists for this student and subject.");
            }
            _context.Attendances.Add(Attendance);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAttendance", new { id = Attendance.AttendanceId }, Attendance);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, Attendance Attendance)
        {
            var existingAttendance = await _context.Attendances.FindAsync(id);
            if (existingAttendance == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(Attendance.SubjectId))
            {
                existingAttendance.SubjectId = Attendance.SubjectId;
            }
            if (Attendance.EnrollmentId > 0)
            {
                existingAttendance.EnrollmentId = Attendance.EnrollmentId;
            }
            if (Attendance.PresentLectures > 0)
            {
                existingAttendance.PresentLectures = Attendance.PresentLectures;
            }
            if (Attendance.TotalLectures > 0)
            {
                existingAttendance.TotalLectures = Attendance.TotalLectures;
            }
            if (Attendance.PresentLectures > Attendance.TotalLectures)
            {
                return BadRequest("Present lectures cannot be greater than total lectures.");
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingAttendance);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var Attendance = await _context.Attendances.FindAsync(id);
            if (Attendance == null)
            {
                return NotFound();
            }
            _context.Attendances.Remove(Attendance);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> AttendanceExists(int id)
        {
            return await _context.Attendances.AnyAsync(e => e.AttendanceId == id);
        }
    }
}
