using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.DTOs;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Faculty")]
public class FacultyDashboardController(AppDbContext db, PortalService portal) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<FacultyDashboardDTO>> Summary()
    {
        var faculty = (await portal.ProfileAsync())?.Faculty;
        if (faculty == null) return NotFound("Faculty profile not linked.");
        var semester = faculty.SemesterId;
        var subjects = await db.Subjects.Where(s => s.SemesterId == semester && s.IsActive)
            .OrderBy(s => s.SubjectName).Select(s => new AssignedSubjectDTO(s.SubjectId, s.SubjectCode, s.SubjectName) { Credits = s.Credits })
            .ToListAsync();
        var count = await db.Enrollments.Where(e => e.SemesterId == semester && e.Status)
            .Select(e => e.StudentId).Distinct().CountAsync();
        var sessions = await db.AttendanceLogs.Where(a => a.MarkedByUserId == db.ActorId &&
                a.Enrollment!.SemesterId == semester)
            .GroupBy(a => new { a.AttendanceDate, a.SubjectId, a.Subject!.SubjectName })
            .OrderByDescending(g => g.Key.AttendanceDate).ThenBy(g => g.Key.SubjectId).Take(10)
            .Select(g => new SessionDTO(g.Key.AttendanceDate, g.Key.SubjectId, g.Key.SubjectName,
                g.Count(a => a.IsPresent), g.Count())).ToListAsync();
        var totals = await db.Attendances.Where(a => a.Enrollment!.SemesterId == semester && a.Enrollment.Status)
            .GroupBy(a => a.Enrollment!.SemesterId)
            .Select(g => new { Present = g.Sum(a => a.PresentLectures), Total = g.Sum(a => a.TotalLectures) })
            .FirstOrDefaultAsync();
        return Ok(new FacultyDashboardDTO(subjects, count, await portal.UpcomingAsync(semester), sessions,
            SubjectAttendanceDTO.Rate(totals?.Present ?? 0, totals?.Total ?? 0)));
    }
}
