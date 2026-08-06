using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;

namespace UMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.Students.Include(s => s.User).ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(string id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Semester)
                    .ThenInclude(se => se.Course)
                    .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }
            return student;
        }
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            if (await StudentExistsAsync(student.StudentId))
            {
                return Conflict("Student with the same ID already exists.");
            }
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetStudent", new { id = student.StudentId }, student);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(string id, Student student)
        {
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(student.StudentName))
            {
                existingStudent.StudentName = student.StudentName;
            }
            if (!string.IsNullOrWhiteSpace(student.Phone))
            {
                existingStudent.Phone = student.Phone;
            }
            if (!string.IsNullOrWhiteSpace(student.Photo))
            {
                existingStudent.Photo = student.Photo;
            }
            if (student.EnrollmentNo > 0)
            {
                existingStudent.EnrollmentNo = student.EnrollmentNo;
            }
            if (student.UserId > 0)
            {
                existingStudent.UserId = student.UserId;
            }
            try
            {
                await _context.SaveChangesAsync();
                return Ok(existingStudent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> StudentExistsAsync(string id)
        {
            return await _context.Students.AnyAsync(s => s.StudentId == id);
        }
    }
}
