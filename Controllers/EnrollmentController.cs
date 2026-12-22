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
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseEnrollmentDTO>>> GetEnrollments([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Enrollment, object>>>
            {
                ["EnrollmentId"] = e => e.EnrollmentId,
                ["RollNo"] = e => e.RollNo,
                ["AcademicYear"] = e => e.AcademicYear,
                ["AdmissionDate"] = e => e.AdmissionDate,
                ["StudentName"] = e => e.Student != null ? e.Student.StudentName : string.Empty
            };

            Expression<Func<Enrollment, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = e => (e.Student != null && e.Student.StudentName.ToLower().Contains(search))
                                    || (e.AcademicYear != null && e.AcademicYear.ToLower().Contains(search))
                                    || (e.Division != null && e.Division.ToLower().Contains(search));
            }

            var result = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Semester)
                    .ThenInclude(s => s!.Course)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    e => new ResponseEnrollmentDTO
                    {
                        EnrollmentId = e.EnrollmentId,
                        StudentId = e.StudentId,
                        StudentName = e.Student != null ? e.Student.StudentName : string.Empty,
                        SemesterId = e.SemesterId,
                        SemesterName = e.Semester != null ? e.Semester.SemesterName : string.Empty,
                        AcademicYear = e.AcademicYear,
                        Status = e.Status,
                        Division = e.Division,
                        RollNo = e.RollNo
                    },
                    defaultSortKey: "EnrollmentId");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseEnrollmentDTO>> GetEnrollment(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Semester)
                    .ThenInclude(s => s!.Course)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);
            if (enrollment == null)
            {
                return NotFound();
            }
            var responseEnrollment = new ResponseEnrollmentDTO
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                StudentName = enrollment.Student != null ? enrollment.Student.StudentName : string.Empty,
                SemesterId = enrollment.SemesterId,
                SemesterName = enrollment.Semester != null ? enrollment.Semester.SemesterName : string.Empty,
                AcademicYear = enrollment.AcademicYear,
                Status = enrollment.Status,
                Division = enrollment.Division,
                RollNo = enrollment.RollNo
            };
            return Ok(responseEnrollment);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseEnrollmentDTO>> CreateEnrollment(CreateEnrollmentDTO dto)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.StudentId == dto.StudentId);
            if (!studentExists)
            {
                return BadRequest("Student with the specified StudentId does not exist.");
            }
            var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
            if (!semesterExists)
            {
                return BadRequest("Semester with the specified SemesterId does not exist.");
            }
            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                SemesterId = dto.SemesterId,
                AcademicYear = dto.AcademicYear,
                Status = true,
                Division = dto.Division,
                RollNo = dto.RollNo
            };
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            var savedEnrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Semester)
                    .ThenInclude(s => s!.Course)
                        .ThenInclude(c => c!.Department)
                .FirstOrDefaultAsync(e => e.EnrollmentId == enrollment.EnrollmentId);
            
            var responseEnrollment = new ResponseEnrollmentDTO
            {
                EnrollmentId = savedEnrollment!.EnrollmentId,
                StudentId = savedEnrollment.StudentId,
                StudentName = savedEnrollment.Student != null ? savedEnrollment.Student.StudentName : string.Empty,
                SemesterId = savedEnrollment.SemesterId,
                SemesterName = savedEnrollment.Semester != null ? savedEnrollment.Semester.SemesterName : string.Empty,
                AcademicYear = savedEnrollment.AcademicYear,
                Status = savedEnrollment.Status,
                Division = savedEnrollment.Division,
                RollNo = savedEnrollment.RollNo
            };
            return CreatedAtAction(nameof(GetEnrollment), new { id = responseEnrollment.EnrollmentId }, responseEnrollment);
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, UpdateEnrollmentDTO dto)
        {
            var existingEnrollment = await _context.Enrollments.FindAsync(id);
            if (existingEnrollment == null)
            {
                return NotFound();
            }
            if (((!string.IsNullOrWhiteSpace(dto.StudentId) && dto.StudentId != existingEnrollment.StudentId) ||
                 (!string.IsNullOrWhiteSpace(dto.SemesterId) && dto.SemesterId != existingEnrollment.SemesterId)) &&
                (await _context.Attendances.AnyAsync(a => a.EnrollmentId == id) ||
                 await _context.AttendanceLogs.AnyAsync(a => a.EnrollmentId == id) ||
                 await _context.Marks.AnyAsync(m => m.EnrollmentId == id)))
                return Conflict("Cannot change student or semester after recording attendance or marks.");

            if (!string.IsNullOrWhiteSpace(dto.StudentId))
            {
                var studentExists = await _context.Students.AnyAsync(s => s.StudentId == dto.StudentId);
                if (!studentExists)
                {
                    return BadRequest("Student with the specified StudentId does not exist.");
                }
                existingEnrollment.StudentId = dto.StudentId;
            }
            if (!string.IsNullOrWhiteSpace(dto.SemesterId))
            {
                var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
                if (!semesterExists)
                {
                    return BadRequest("Semester with the specified SemesterId does not exist.");
                }
                existingEnrollment.SemesterId = dto.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(dto.AcademicYear))
            {
                existingEnrollment.AcademicYear = dto.AcademicYear;
            }
            if (!string.IsNullOrWhiteSpace(dto.Division))
            {
                existingEnrollment.Division = dto.Division;
            }
            if (dto.RollNo > 0)
            {
                existingEnrollment.RollNo = dto.RollNo;
            }
            existingEnrollment.Status = dto.Status;
            try
            {
                await _context.SaveChangesAsync();
                var savedEnrollment = await _context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Semester)
                        .ThenInclude(s => s!.Course)
                            .ThenInclude(c => c!.Department)
                    .FirstOrDefaultAsync(e => e.EnrollmentId == existingEnrollment.EnrollmentId);

                var responseEnrollment = new ResponseEnrollmentDTO
                {
                    EnrollmentId = savedEnrollment!.EnrollmentId,
                    StudentId = savedEnrollment.StudentId,
                    StudentName = savedEnrollment.Student != null ? savedEnrollment.Student.StudentName : string.Empty,
                    SemesterId = savedEnrollment.SemesterId,
                    SemesterName = savedEnrollment.Semester != null ? savedEnrollment.Semester.SemesterName : string.Empty,
                    AcademicYear = savedEnrollment.AcademicYear,
                    Status = savedEnrollment.Status,
                    Division = savedEnrollment.Division,
                    RollNo = savedEnrollment.RollNo
                };
                return Ok(responseEnrollment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            if (await _context.Attendances.AnyAsync(a => a.EnrollmentId == id) ||
                await _context.AttendanceLogs.AnyAsync(a => a.EnrollmentId == id) ||
                await _context.Marks.AnyAsync(m => m.EnrollmentId == id))
                return Conflict("This enrollment has linked records and cannot be deleted.");
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return NoContent();
        }
        private async Task<bool> EnrollmentExistsAsync(int id)
        {
            return await _context.Enrollments.AnyAsync(e => e.EnrollmentId == id);
        }
    }
}
