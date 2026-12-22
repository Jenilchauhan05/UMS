using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.DTOs;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Student")]
public class StudentDashboardController(AppDbContext db, PortalService portal) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<StudentDashboardDTO>> Summary()
    {
        var student = (await portal.ProfileAsync())?.Student;
        if (student == null) return NotFound("Student profile not linked.");
        var attendance = await db.Attendances.Where(a => a.EnrollmentId == student.EnrollmentId)
            .GroupBy(a => new { a.SubjectId, a.Subject!.SubjectName }).OrderBy(g => g.Key.SubjectName)
            .Select(g => new SubjectAttendanceDTO(g.Key.SubjectId, g.Key.SubjectName,
                g.Sum(a => a.PresentLectures), g.Sum(a => a.TotalLectures))).ToListAsync();
        var overall = SubjectAttendanceDTO.Rate(attendance.Sum(a => a.PresentLectures), attendance.Sum(a => a.TotalLectures));
        var marks = await db.Marks.Where(m => m.Enrollment!.StudentId == student.StudentId)
            .OrderByDescending(m => m.Exam!.ExamDate).ThenByDescending(m => m.MarksId)
            .Select(m => new ResponseMarksDTO
            {
                MarksId = m.MarksId, EnrollmentId = m.EnrollmentId, StudentName = student.StudentName,
                ExamId = m.ExamId, ExamName = m.Exam!.ExamName, SubjectId = m.SubjectId,
                SubjectName = m.Subject!.SubjectName, InternalMarks = m.InternalMarks, ExternalMarks = m.ExternalMarks
            }).ToListAsync();
        var logs = await db.AttendanceLogs.Where(a => a.Enrollment!.StudentId == student.StudentId)
            .OrderByDescending(a => a.AttendanceDate).ThenByDescending(a => a.AttendanceLogId).Take(10)
            .Select(a => new ResponseAttendanceLogDTO
            {
                AttendanceLogId = a.AttendanceLogId, EnrollmentId = a.EnrollmentId, StudentName = student.StudentName,
                SubjectId = a.SubjectId, SubjectName = a.Subject!.SubjectName, AttendanceDate = a.AttendanceDate,
                IsPresent = a.IsPresent
            }).ToListAsync();
        return Ok(new StudentDashboardDTO(student, overall, attendance,
            await portal.UpcomingAsync(student.SemesterId), marks, logs));
    }
}
