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
    public class AttendanceLogController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AttendanceLogController(AppDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Faculty,Admin")]
        [HttpPost("mark")]
        public async Task<ActionResult> MarkAttendance(MarkAttendanceDTO dto)
        {
            if (dto.Entries == null || dto.Entries.Count == 0)
            {
                return BadRequest("Attendance data is null or empty.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var ids = dto.Entries.Select(e => e.EnrollmentId).ToArray();
            var eligible = await _context.Enrollments.CountAsync(e => ids.Contains(e.EnrollmentId)
                && (!User.IsInRole("Faculty") || e.Status)
                && _context.Subjects.Any(s => s.SubjectId == dto.SubjectId && s.SemesterId == e.SemesterId));
            if (eligible != ids.Length)
                return User.IsInRole("Faculty") ? Forbid() : BadRequest("Check enrollment and subject semester.");

            foreach (var entry in dto.Entries)
            {
                bool alreadyMarked = await _context.AttendanceLogs.AnyAsync(a =>
                    a.EnrollmentId == entry.EnrollmentId &&
                    a.SubjectId == dto.SubjectId &&
                    a.AttendanceDate.Date == dto.AttendanceDate.Date);

                if (alreadyMarked)
                    continue;

                var attendanceLog = new AttendanceLog
                {
                    EnrollmentId = entry.EnrollmentId,
                    SubjectId = dto.SubjectId,
                    AttendanceDate = dto.AttendanceDate.Date,
                    MarkedByUserId = _context.ActorId,
                    IsPresent = entry.IsPresent
                };
                _context.AttendanceLogs.Add(attendanceLog);

                var summary = await _context.Attendances.FirstOrDefaultAsync(a =>
                    a.EnrollmentId == entry.EnrollmentId &&
                    a.SubjectId == dto.SubjectId);

                if (summary == null)
                {
                    summary = new Attendance
                    {
                        EnrollmentId = entry.EnrollmentId,
                        SubjectId = dto.SubjectId,
                        PresentLectures = entry.IsPresent ? 1 : 0,
                        TotalLectures = 1
                    };
                    _context.Attendances.Add(summary);
                }
                else
                {
                    summary.TotalLectures++;
                    if (entry.IsPresent)
                    {
                        summary.PresentLectures++;
                    }
                }
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok("Attendance marked successfully.");
        }
        [HttpGet]
        public Task<ActionResult<PagedResultDTO<ResponseAttendanceLogDTO>>> GetLogs(
            [FromQuery] QueryParamsDTO queryParams, [FromQuery] string? subjectId = null)
            => ReadLogs(null, subjectId, queryParams);

        [HttpGet("enrollment/{enrollmentId}")]
        public Task<ActionResult<PagedResultDTO<ResponseAttendanceLogDTO>>> GetByEnrollment(
            int enrollmentId,
            [FromQuery] string? SubjectId = null,
            [FromQuery] QueryParamsDTO? queryParams = null)
            => ReadLogs(enrollmentId, SubjectId, queryParams ?? new QueryParamsDTO());

        private async Task<ActionResult<PagedResultDTO<ResponseAttendanceLogDTO>>> ReadLogs(
            int? enrollmentId, string? SubjectId, QueryParamsDTO queryParams)
        {

            var query = _context.AttendanceLogs
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(a => a.Subject)
                .Where(a => enrollmentId == null || a.EnrollmentId == enrollmentId);

            if (!string.IsNullOrEmpty(SubjectId))
                query = query.Where(a => a.SubjectId == SubjectId);

            var sortableFields = new Dictionary<string, Expression<Func<AttendanceLog, object>>>
            {
                ["AttendanceDate"] = a => a.AttendanceDate,
                ["SubjectName"] = a => a.Subject != null ? a.Subject.SubjectName : string.Empty,
                ["IsPresent"] = a => a.IsPresent,
                ["AttendanceLogId"] = a => a.AttendanceLogId
            };

            Expression<Func<AttendanceLog, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = a => (a.Subject != null && a.Subject.SubjectName.ToLower().Contains(search))
                                    || (a.Enrollment != null && a.Enrollment.Student != null && a.Enrollment.Student.StudentName.ToLower().Contains(search));
            }

            var result = await query.ToPagedResultAsync(
                queryParams,
                sortableFields,
                searchPredicate,
                a => new ResponseAttendanceLogDTO
                {
                    AttendanceLogId = a.AttendanceLogId,
                    EnrollmentId = a.EnrollmentId,
                    StudentName = a.Enrollment!.Student!.StudentName,
                    SubjectId = a.SubjectId,
                    SubjectName = a.Subject!.SubjectName,
                    AttendanceDate = a.AttendanceDate,
                    IsPresent = a.IsPresent
                },
                defaultSortKey: "AttendanceDate",
                defaultSortDescending: true);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseAttendanceLogDTO>> GetById(int id)
        {
            var attendanceLog = await _context.AttendanceLogs
                .Include(a => a.Enrollment)
                    .ThenInclude(e => e!.Student)
                .Include(a => a.Subject)
                .Where(a => a.AttendanceLogId == id)
                .Select(a => new ResponseAttendanceLogDTO
                {
                    AttendanceLogId = a.AttendanceLogId,
                    EnrollmentId = a.EnrollmentId,
                    StudentName = a.Enrollment!.Student!.StudentName,
                    SubjectId = a.SubjectId,
                    SubjectName = a.Subject!.SubjectName,
                    AttendanceDate = a.AttendanceDate,
                    IsPresent = a.IsPresent
                })
                .FirstOrDefaultAsync();

            if (attendanceLog == null)  
            {
                return NotFound();
            }
            return Ok(attendanceLog);
        }
        [Authorize(Roles = "Faculty,Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAttendance(int id, UpdateAttendanceLogDTO dto)
        {
            var attendanceLog = await _context.AttendanceLogs.FindAsync(id);
            if (attendanceLog == null)
            {
                return NotFound();
            }
            if (attendanceLog.IsPresent != dto.IsPresent)
            {
                var summary = await _context.Attendances.FirstOrDefaultAsync(a =>
                    a.EnrollmentId == attendanceLog.EnrollmentId &&
                    a.SubjectId == attendanceLog.SubjectId);
                if (summary != null)
                {
                    if (dto.IsPresent)
                    {
                        summary.PresentLectures++;
                    }
                    else
                    {
                        summary.PresentLectures--;
                    }
                }
                attendanceLog.IsPresent = dto.IsPresent;
            }
            await _context.SaveChangesAsync();
            return Ok("Attendance updated successfully.");
        }
        [Authorize(Roles = "Faculty,Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAttendance(int id)
        {
            var attendanceLog = await _context.AttendanceLogs.FindAsync(id);
            if (attendanceLog == null)
            {
                return NotFound();
            }
            var summary = await _context.Attendances.FirstOrDefaultAsync(a =>
                a.EnrollmentId == attendanceLog.EnrollmentId &&
                a.SubjectId == attendanceLog.SubjectId);

            if (summary != null)
            {
                summary.TotalLectures -= 1;
                if (attendanceLog.IsPresent)
                {
                    summary.PresentLectures -= 1;
                }
            }
            _context.AttendanceLogs.Remove(attendanceLog);
            await _context.SaveChangesAsync();
            return Ok("Attendance deleted successfully.");
        }
    }
}
