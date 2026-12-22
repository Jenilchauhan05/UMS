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
        private IQueryable<Student> VisibleStudents => User.IsInRole("Faculty")
            ? _context.Students.Where(s => s.Enrollments!.Any())
            : _context.Students;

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

            var includePrivate = !User.IsInRole("Faculty");
            var result = await VisibleStudents
                .Include(s => s.User)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    s => new ResponseStudentDTO
                    {
                        StudentId = s.StudentId,
                        OverallPercentage = _context.Marks.Where(m => m.Enrollment!.StudentId == s.StudentId)
                            .Average(m => (decimal?)(m.InternalMarks + m.ExternalMarks)),
                        UserId = s.UserId,
                        UserEmail = s.User != null ? s.User.Email : string.Empty,
                        EnrollmentNumber = s.EnrollmentNo,
                        StudentName = s.StudentName,
                        Phone = s.Phone,
                        DateOfBirth = includePrivate ? s.DateOfBirth : null,
                        Gender = includePrivate ? s.Gender : null,
                        BloodGroup = includePrivate ? s.BloodGroup : null,
                        Address = includePrivate ? s.Address : null,
                        FatherName = includePrivate ? s.FatherName : null,
                        FatherPhone = includePrivate ? s.FatherPhone : null,
                        MotherName = includePrivate ? s.MotherName : null,
                        MotherPhone = includePrivate ? s.MotherPhone : null,
                        Status = includePrivate ? s.Status : null,
                        Photo = s.Photo
                    },
                    defaultSortKey: "StudentName");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseStudentDTO>> GetStudent(string id)
        {
            var student = await VisibleStudents
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }
            var responseStudent = new ResponseStudentDTO
            {
                StudentId = student.StudentId,
                OverallPercentage = await _context.Marks.Where(m => m.Enrollment!.StudentId == student.StudentId)
                    .AverageAsync(m => (decimal?)(m.InternalMarks + m.ExternalMarks)),
                UserId = student.UserId,
                UserEmail = student.User?.Email ?? string.Empty,
                EnrollmentNumber = student.EnrollmentNo,
                StudentName = student.StudentName,
                Phone = student.Phone,
                DateOfBirth = !User.IsInRole("Faculty") ? student.DateOfBirth : null,
                Gender = !User.IsInRole("Faculty") ? student.Gender : null,
                BloodGroup = !User.IsInRole("Faculty") ? student.BloodGroup : null,
                Address = !User.IsInRole("Faculty") ? student.Address : null,
                FatherName = !User.IsInRole("Faculty") ? student.FatherName : null,
                FatherPhone = !User.IsInRole("Faculty") ? student.FatherPhone : null,
                MotherName = !User.IsInRole("Faculty") ? student.MotherName : null,
                MotherPhone = !User.IsInRole("Faculty") ? student.MotherPhone : null,
                Status = !User.IsInRole("Faculty") ? student.Status : null,
                Photo = student.Photo
            };
            return Ok(responseStudent);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseStudentDTO>> CreateStudent(CreateStudentDTO dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId && u.Role!.RoleName == "Student");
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
            if (!string.IsNullOrWhiteSpace(dto.Photo)) return Forbid();
            var student = new Student
            {
                StudentId = Guid.NewGuid().ToString(),
                UserId = dto.UserId,
                EnrollmentNo = dto.EnrollmentNumber,
                StudentName = dto.StudentName,
                Phone = dto.Phone,
                Photo = string.Empty
            };
            
            dto.ApplyProfile(student);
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
                DateOfBirth = !User.IsInRole("Faculty") ? student.DateOfBirth : null,
                Gender = !User.IsInRole("Faculty") ? student.Gender : null,
                BloodGroup = !User.IsInRole("Faculty") ? student.BloodGroup : null,
                Address = !User.IsInRole("Faculty") ? student.Address : null,
                FatherName = !User.IsInRole("Faculty") ? student.FatherName : null,
                FatherPhone = !User.IsInRole("Faculty") ? student.FatherPhone : null,
                MotherName = !User.IsInRole("Faculty") ? student.MotherName : null,
                MotherPhone = !User.IsInRole("Faculty") ? student.MotherPhone : null,
                Status = !User.IsInRole("Faculty") ? student.Status : null,
                Photo = student.Photo
            };
            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, responseStudent);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(string id, UpdateStudentDTO dto, [FromQuery] bool clearPhoto = false)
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
            dto.ApplyProfile(existingStudent);
            if (clearPhoto || (!string.IsNullOrWhiteSpace(dto.Photo) && dto.Photo != existingStudent.Photo))
                return Forbid();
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
                var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId && u.Role!.RoleName == "Student");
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
                    DateOfBirth = existingStudent.DateOfBirth,
                    Gender = existingStudent.Gender,
                    BloodGroup = existingStudent.BloodGroup,
                    Address = existingStudent.Address,
                    FatherName = existingStudent.FatherName,
                    FatherPhone = existingStudent.FatherPhone,
                    MotherName = existingStudent.MotherName,
                    MotherPhone = existingStudent.MotherPhone,
                    Status = existingStudent.Status,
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
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            if (await _context.Enrollments.AnyAsync(e => e.StudentId == id))
                return Conflict("This student has linked records and cannot be deleted.");
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }
        private async Task<bool> StudentExistsAsync(string id)
        {
            return await _context.Students.AnyAsync(s => s.StudentId == id);
        }
    }
}
