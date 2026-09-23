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
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseStudentDTO>>> GetStudents([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Student, object>>>
            {
                ["StudentName"] = s => s.StudentName,
                ["EnrollmentNumber"] = s => s.EnrollmentNo,
                ["EnrollmentNo"] = s => s.EnrollmentNo,
                ["CreatedAt"] = s => s.CreatedAt,
                ["StudentId"] = s => s.StudentId
            };

            Expression<Func<Student, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = s => (s.StudentName != null && s.StudentName.ToLower().Contains(search))
                                    || (s.User != null && s.User.Email.ToLower().Contains(search))
                                    || (s.Phone != null && s.Phone.ToLower().Contains(search));
            }

            var result = await _context.Students
                .Include(s => s.User)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    s => new ResponseStudentDTO
                    {
                        StudentId = s.StudentId,
                        UserId = s.UserId,
                        UserEmail = s.User != null ? s.User.Email : string.Empty,
                        EnrollmentNumber = s.EnrollmentNo,
                        StudentName = s.StudentName,
                        Phone = s.Phone,
                        Photo = s.Photo
                    },
                    defaultSortKey: "StudentName");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseStudentDTO>> GetStudent(string id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }
            var responseStudent = new ResponseStudentDTO
            {
                StudentId = student.StudentId,
                UserId = student.UserId,
                UserEmail = student.User?.Email ?? string.Empty,
                EnrollmentNumber = student.EnrollmentNo,
                StudentName = student.StudentName,
                Phone = student.Phone,
                Photo = student.Photo
            };
            return Ok(responseStudent);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseStudentDTO>> CreateStudent(CreateStudentDTO dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId);
            if (!userExists)
            {
                return BadRequest("User with the specified UserId does not exist.");
            }
            var userAlreadyHasStudent = await _context.Students.AnyAsync(s => s.UserId == dto.UserId);
            if (userAlreadyHasStudent)
            {
                return Conflict("A student with the specified UserId already exists.");
            }
            var enrollmentExists = await _context.Students.AnyAsync(s => s.EnrollmentNo == dto.EnrollmentNumber);
            if (enrollmentExists)
            {
                return Conflict("A student with the specified EnrollmentNumber already exists.");
            }
            var student = new Student
            {
                StudentId = Guid.NewGuid().ToString(),
                UserId = dto.UserId,
                EnrollmentNo = dto.EnrollmentNumber,
                StudentName = dto.StudentName,
                Phone = dto.Phone,
                Photo = dto.Photo
            };
            
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FindAsync(student.UserId);
            var responseStudent = new ResponseStudentDTO
            {
                StudentId = student.StudentId,
                UserId = student.UserId,
                UserEmail = user?.Email ?? string.Empty,
                EnrollmentNumber = student.EnrollmentNo,
                StudentName = student.StudentName,
                Phone = student.Phone,
                Photo = student.Photo
            };
            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, responseStudent);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(string id, UpdateStudentDTO dto)
        {
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.StudentName))
            {
                existingStudent.StudentName = dto.StudentName;
            }
            if (!string.IsNullOrWhiteSpace(dto.Phone))
            {
                existingStudent.Phone = dto.Phone;
            }
            if (!string.IsNullOrWhiteSpace(dto.Photo))
            {
                existingStudent.Photo = dto.Photo;
            }
            if (dto.EnrollmentNumber != 0 && dto.EnrollmentNumber != existingStudent.EnrollmentNo)
            {
                var enrollmentExists = await _context.Students.AnyAsync(s => s.EnrollmentNo == dto.EnrollmentNumber && s.StudentId != id);
                if (enrollmentExists)
                {
                    return BadRequest("A student with the specified EnrollmentNumber already exists.");
                }
                existingStudent.EnrollmentNo = dto.EnrollmentNumber;
            }
            if (dto.UserId != 0 && dto.UserId != existingStudent.UserId)
            {
                var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId);
                if (!userExists)
                {
                    return BadRequest("User with the specified UserId does not exist.");
                }
                var userAlreadyHasStudent = await _context.Students.AnyAsync(s => s.UserId == dto.UserId && s.StudentId != id);
                if (userAlreadyHasStudent)
                {
                    return BadRequest("The specified user already has a student assigned.");
                }
                existingStudent.UserId = dto.UserId;
            }
            try
            {
                await _context.SaveChangesAsync();
                var user = await _context.Users.FindAsync(existingStudent.UserId);
                var responseStudent = new ResponseStudentDTO
                {
                    StudentId = existingStudent.StudentId,
                    UserId = existingStudent.UserId,
                    UserEmail = user?.Email ?? string.Empty,
                    EnrollmentNumber = existingStudent.EnrollmentNo,
                    StudentName = existingStudent.StudentName,
                    Phone = existingStudent.Phone,
                    Photo = existingStudent.Photo
                };
                return Ok(responseStudent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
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
