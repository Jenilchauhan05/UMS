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
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseAttendenceDTO>>> GetAttendances([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Attendance, object>>>
            {
                ["AttendanceId"] = a => a.AttendanceId,
                ["PresentLectures"] = a => a.PresentLectures,
                ["TotalLectures"] = a => a.TotalLectures,
                ["StudentName"] = a => a.Enrollment != null && a.Enrollment.Student != null ? a.Enrollment.Student.StudentName : string.Empty,
                ["SubjectName"] = a => a.Subject != null ? a.Subject.SubjectName : string.Empty
            };

            Expression<Func<Attendance, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = a => (a.Enrollment != null && a.Enrollment.Student != null && a.Enrollment.Student.StudentName.ToLower().Contains(search))
                                    || (a.Subject != null && a.Subject.SubjectName.ToLower().Contains(search));
            }

            var result = await _context.Attendances
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(a => a.Subject)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    a => new ResponseAttendenceDTO
                    {
                        AttendanceId = a.AttendanceId,
                        EnrollmentId = a.EnrollmentId,
                        StudentName = a.Enrollment != null && a.Enrollment.Student != null ? a.Enrollment.Student.StudentName : "",
                        SubjectId = a.SubjectId,
                        SubjectName = a.Subject != null ? a.Subject.SubjectName : "",
                        PresentLectures = a.PresentLectures,
                        TotalLectures = a.TotalLectures
                    },
                    defaultSortKey: "AttendanceId");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseAttendenceDTO>> GetAttendance(int id)
        {
            var a = await _context.Attendances
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.AttendanceId == id);

            if (a == null)
            {
                return NotFound();
            }
            var response = new ResponseAttendenceDTO
            {
                AttendanceId = a.AttendanceId,
                EnrollmentId = a.EnrollmentId,
                StudentName = a.Enrollment != null && a.Enrollment.Student != null ? a.Enrollment.Student.StudentName : "",
                SubjectId = a.SubjectId,
                SubjectName = a.Subject != null ? a.Subject.SubjectName : "",
                PresentLectures = a.PresentLectures,
                TotalLectures = a.TotalLectures
            };

            return Ok(response);
        }
        [Authorize(Roles = "Faculty,Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseAttendenceDTO>> PostAttendance(CreateAttendenceDTO dto)
        {
            if (User.IsInRole("Faculty") && !await _context.CanRecordAsync(dto.EnrollmentId, dto.SubjectId))
                return Forbid();
            var enrollmentExists = await _context.Enrollments.AnyAsync(e => e.EnrollmentId == dto.EnrollmentId);
            if (!enrollmentExists)
            {
                return BadRequest("Enrollment does not exist.");
            }
            var subjectExists = await _context.Subjects.AnyAsync(s => s.SubjectId == dto.SubjectId);
            if (!subjectExists)
            {
                return BadRequest("Subject does not exist.");
            }
            var existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EnrollmentId == dto.EnrollmentId && a.SubjectId == dto.SubjectId);
            if (existingAttendance != null)
            {
                return Conflict("Attendance record for this enrollment and subject already exists.");
            }
            if (dto.PresentLectures > dto.TotalLectures)
            {
                return BadRequest("Present lectures cannot be greater than total lectures.");
            }
            var Attendance = new Attendance
            {
                EnrollmentId = dto.EnrollmentId,
                SubjectId = dto.SubjectId,
                PresentLectures = dto.PresentLectures,
                TotalLectures = dto.TotalLectures
            };
            _context.Attendances.Add(Attendance);
            await _context.SaveChangesAsync();

            var savedAttendance = await _context.Attendances
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.AttendanceId == Attendance.AttendanceId);

            var response = new ResponseAttendenceDTO
            {
                AttendanceId = savedAttendance!.AttendanceId,
                EnrollmentId = savedAttendance.EnrollmentId,
                StudentName = savedAttendance.Enrollment != null && savedAttendance.Enrollment.Student != null ? savedAttendance.Enrollment.Student.StudentName : "",
                SubjectId = savedAttendance.SubjectId,
                SubjectName = savedAttendance.Subject != null ? savedAttendance.Subject.SubjectName : "",
                PresentLectures = savedAttendance.PresentLectures,
                TotalLectures = savedAttendance.TotalLectures
            };

            return CreatedAtAction(nameof(GetAttendance), new { id = Attendance.AttendanceId }, response);
        }
        [Authorize(Roles = "Faculty,Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, UpdateAttendenceDTO dto)
        {
            var existingAttendance = await _context.Attendances.FindAsync(id);
            if (existingAttendance == null)
            {
                return NotFound();
            }
            if (User.IsInRole("Faculty") && !await _context.CanRecordAsync(
                dto.EnrollmentId > 0 ? dto.EnrollmentId : existingAttendance.EnrollmentId,
                string.IsNullOrWhiteSpace(dto.SubjectId) ? existingAttendance.SubjectId : dto.SubjectId))
                return Forbid();
            if (!string.IsNullOrWhiteSpace(dto.SubjectId))
            {
                existingAttendance.SubjectId = dto.SubjectId;
            }
            if (dto.EnrollmentId > 0)
            {
                existingAttendance.EnrollmentId = dto.EnrollmentId;
            }
            if (dto.PresentLectures > 0)
            {
                existingAttendance.PresentLectures = dto.PresentLectures;
            }
            if (dto.TotalLectures > 0)
            {
                existingAttendance.TotalLectures = dto.TotalLectures;
            }
            if (existingAttendance.PresentLectures > existingAttendance.TotalLectures)
            {
                return BadRequest("Present lectures cannot be greater than total lectures.");
            }
            try
            {
                await _context.SaveChangesAsync();

                var savedAttendance = await _context.Attendances
                    .Include(a => a.Enrollment)
                        .ThenInclude(e => e!.Student)
                    .Include(a => a.Subject)
                    .FirstOrDefaultAsync(a => a.AttendanceId == existingAttendance.AttendanceId);

                var response = new ResponseAttendenceDTO
                {
                    AttendanceId = savedAttendance!.AttendanceId,
                    EnrollmentId = savedAttendance.EnrollmentId,
                    StudentName = savedAttendance.Enrollment != null && savedAttendance.Enrollment.Student != null ? savedAttendance.Enrollment.Student.StudentName : "",
                    SubjectId = savedAttendance.SubjectId,
                    SubjectName = savedAttendance.Subject != null ? savedAttendance.Subject.SubjectName : "",
                    PresentLectures = savedAttendance.PresentLectures,
                    TotalLectures = savedAttendance.TotalLectures
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Faculty,Admin")]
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
