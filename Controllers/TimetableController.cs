using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Common;
using UMS.Data;
using UMS.DTOs;
using UMS.Models;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class TimetableController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    private static readonly Expression<Func<Timetable, ResponseTimetableDTO>> Project = t =>
        new(t.TimetableId, t.SemesterId, t.Division, t.SubjectId, t.Subject.SubjectName,
            t.FacultyId, t.Faculty.FacultyName, t.DayOfWeek, t.StartTime, t.EndTime, t.Room);

    private async Task<IQueryable<Timetable>> Scoped()
    {
        // The global Faculty filter hides even the instructor name from students.
        // Scope slots explicitly before projecting the two display names.
        var rows = db.Timetables.IgnoreQueryFilters().AsNoTracking();
        switch (actor.GetRole())
        {
            case "Admin": return rows;
            case "Faculty":
                var faculty = await actor.GetFacultyIdAsync();
                return rows.Where(t => t.FacultyId == faculty);
            case "Student":
                var student = await actor.GetStudentIdAsync();
                var term = await db.Enrollments.Where(e => e.StudentId == student && e.Status)
                    .OrderByDescending(e => e.AdmissionDate).ThenByDescending(e => e.EnrollmentId)
                    .Select(e => new { e.SemesterId, e.Division }).FirstOrDefaultAsync();
                if (term != null)
                {
                    var division = term.Division.Trim().ToUpperInvariant();
                    return rows.Where(t => t.SemesterId == term.SemesterId && t.Division == division);
                }
                break;
        }
        return rows.Where(t => false);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] QueryParamsDTO query, string? semesterId, string? division)
    {
        var rows = await Scoped();
        if (!string.IsNullOrWhiteSpace(semesterId)) rows = rows.Where(t => t.SemesterId == semesterId);
        if (!string.IsNullOrWhiteSpace(division))
        {
            var group = division.Trim().ToUpperInvariant();
            rows = rows.Where(t => t.Division == group);
        }
        var term = query.Search?.Trim() ?? "";
        return Ok(await rows.ToPagedResultAsync(query, new()
        {
            ["timetableId"] = t => t.TimetableId, ["dayOfWeek"] = t => t.DayOfWeek,
            ["startTime"] = t => t.StartTime, ["subjectName"] = t => t.Subject.SubjectName,
            ["facultyName"] = t => t.Faculty.FacultyName, ["room"] = t => t.Room,
            ["division"] = t => t.Division, ["semesterId"] = t => t.SemesterId
        }, t => t.Subject.SubjectName.Contains(term) || t.Faculty.FacultyName.Contains(term)
            || t.Room.Contains(term) || t.Division.Contains(term), Project, "timetableId"));
    }

    [HttpGet("my"), Authorize(Roles = "Student,Faculty")]
    public async Task<IActionResult> My()
    {
        var slots = await (await Scoped()).OrderBy(t => t.StartTime).Select(Project).ToListAsync();
        var week = slots.ToLookup(t => t.DayOfWeek);
        return Ok(Enumerable.Range(1, 7).Select(day => new { dayOfWeek = day, slots = week[day] }));
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public Task<IActionResult> Create(CreateTimetableDTO body) => Save(null, body);

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public Task<IActionResult> Update(int id, UpdateTimetableDTO body) => Save(id, body);

    private async Task<IActionResult> Save(int? id, TimetableDTO body)
    {
        var start = body.StartTime!.Value;
        var end = body.EndTime!.Value;
        var division = body.Division.Trim().ToUpperInvariant();
        // Serialize schedule changes so two concurrent requests cannot both pass the overlap check.
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("""
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource='UMS.Timetable', @LockMode='Exclusive',
                @LockOwner='Transaction', @LockTimeout=5000;
            IF @result < 0 THROW 50001, 'Timetable busy. Retry the change.', 1;
            """);
        var row = id.HasValue ? await db.Timetables.FindAsync(id.Value) : new Timetable();
        if (row == null) return NotFound("Slot not found.");
        if (!await db.Subjects.AnyAsync(s => s.SubjectId == body.SubjectId && s.SemesterId == body.SemesterId))
            return BadRequest("Choose a subject from this semester.");
        if (!await db.Faculties.AnyAsync(f => f.FacultyId == body.FacultyId && f.SemesterId == body.SemesterId))
            return BadRequest("Choose a faculty member assigned to this semester.");

        var conflicts = db.Timetables.Where(t => t.TimetableId != row.TimetableId &&
            t.DayOfWeek == body.DayOfWeek && t.StartTime < end && start < t.EndTime);
        var teacher = await conflicts.FirstOrDefaultAsync(t => t.FacultyId == body.FacultyId);
        if (teacher != null)
            return BadRequest($"Faculty conflict with slot {teacher.TimetableId} ({teacher.StartTime} to {teacher.EndTime}).");
        var group = await conflicts.FirstOrDefaultAsync(t => t.SemesterId == body.SemesterId && t.Division == division);
        if (group != null)
            return BadRequest($"Semester {group.SemesterId}, division {division} conflicts with slot {group.TimetableId} ({group.StartTime} to {group.EndTime}).");

        row.SemesterId = body.SemesterId;
        row.Division = division;
        row.SubjectId = body.SubjectId;
        row.FacultyId = body.FacultyId;
        row.DayOfWeek = body.DayOfWeek;
        row.StartTime = start;
        row.EndTime = end;
        row.Room = body.Room.Trim();
        if (id == null) db.Timetables.Add(row);
        await db.SaveChangesAsync();
        var result = await db.Timetables.Where(t => t.TimetableId == row.TimetableId).Select(Project).SingleAsync();
        await transaction.CommitAsync();
        return Ok(result);
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var row = await db.Timetables.FindAsync(id);
        if (row == null) return NotFound("Slot not found.");
        db.Timetables.Remove(row);
        await db.SaveChangesAsync();
        return Ok(new { id });
    }
}
