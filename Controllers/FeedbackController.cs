using Microsoft.Data.SqlClient;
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
public class FeedbackController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    // The general faculty directory is hidden from students. Only expose eligible names and IDs.
    private async Task<IQueryable<FeedbackOptionDTO>> OptionsFor(string student)
    {
        var term = await db.Enrollments.Where(e => e.StudentId == student && e.Status)
            .OrderByDescending(e => e.AdmissionDate).ThenByDescending(e => e.EnrollmentId)
            .Select(e => new { e.SemesterId, e.Division }).FirstOrDefaultAsync();
        var semester = term?.SemesterId;
        var division = term?.Division.Trim().ToUpperInvariant();
        var schedule = db.Timetables.Where(t => t.SemesterId == semester);
        return from s in db.Subjects
               join f in db.Faculties.IgnoreQueryFilters() on s.SemesterId equals f.SemesterId
               where semester != null && s.SemesterId == semester && s.IsActive && f.User!.IsActive
                   && (!schedule.Any(t => t.SubjectId == s.SubjectId) ||
                       schedule.Any(t => t.SubjectId == s.SubjectId && t.Division == division && t.FacultyId == f.FacultyId))
               select new FeedbackOptionDTO(s.SemesterId, f.FacultyId, f.FacultyName, s.SubjectId, s.SubjectName);
    }

    [HttpGet("options"), Authorize(Roles = "Student")]
    public async Task<IActionResult> Options()
    {
        var id = await actor.GetStudentIdAsync();
        if (id == null) return NotFound("Student profile not linked.");
        var pairs = await (await OptionsFor(id)).ToListAsync();
        return Ok(pairs.OrderBy(p => p.SubjectName).ThenBy(p => p.FacultyName));
    }

    [HttpPost, Authorize(Roles = "Student")]
    public async Task<IActionResult> Create(CreateFeedbackDTO body)
    {
        var id = await actor.GetStudentIdAsync();
        if (id == null) return NotFound("Student profile not linked.");
        var pairs = await (await OptionsFor(id)).ToListAsync();
        var pair = pairs.SingleOrDefault(p => p.FacultyId == body.FacultyId && p.SubjectId == body.SubjectId);
        if (pair == null || (body.SemesterId != null && body.SemesterId != pair.SemesterId))
            return BadRequest("Choose a subject and faculty member from your current semester and division.");
        const string duplicate = "You already submitted feedback for this subject and faculty member this semester.";
        if (await db.Feedbacks.AnyAsync(x => x.StudentId == id && x.SemesterId == pair.SemesterId &&
            x.FacultyId == pair.FacultyId && x.SubjectId == pair.SubjectId)) return Conflict(duplicate);

        var row = new Feedback
        {
            StudentId = id, SemesterId = pair.SemesterId, FacultyId = pair.FacultyId,
            SubjectId = pair.SubjectId, Rating = body.Rating,
            Comment = string.IsNullOrWhiteSpace(body.Comment) ? null : body.Comment.Trim()
        };
        db.Feedbacks.Add(row);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(duplicate);
        }
        return Ok(new { row.FeedbackId, row.CreatedAt });
    }

    [HttpGet("my"), Authorize(Roles = "Student")]
    public async Task<IActionResult> My([FromQuery] QueryParamsDTO query)
    {
        var id = await actor.GetStudentIdAsync();
        if (id == null) return NotFound("Student profile not linked.");
        // Include the instructor name despite the directory filter, only on this student's rows.
        return await Page(db.Feedbacks.IgnoreQueryFilters().Where(x => x.StudentId == id), query);
    }

    [HttpGet, Authorize(Roles = "Admin")]
    public Task<IActionResult> List([FromQuery] QueryParamsDTO query, string? facultyId, string? subjectId,
        string? semesterId, int? rating)
    {
        var rows = Filter(facultyId, subjectId, semesterId);
        if (rating.HasValue) rows = rows.Where(x => x.Rating == rating);
        return Page(rows, query);
    }

    private IQueryable<Feedback> Filter(string? faculty, string? subject, string? semester)
    {
        var rows = db.Feedbacks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(faculty)) rows = rows.Where(x => x.FacultyId == faculty);
        if (!string.IsNullOrWhiteSpace(subject)) rows = rows.Where(x => x.SubjectId == subject);
        if (!string.IsNullOrWhiteSpace(semester)) rows = rows.Where(x => x.SemesterId == semester);
        return rows;
    }

    private async Task<IActionResult> Page(IQueryable<Feedback> rows, QueryParamsDTO query)
    {
        var term = query.Search?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(query.SortBy)) query.SortOrder = "desc";
        return Ok(await rows.ToPagedResultAsync(query, new()
        {
            ["feedbackId"] = x => x.FeedbackId, ["studentName"] = x => x.Student.StudentName,
            ["facultyName"] = x => x.Faculty.FacultyName, ["subjectName"] = x => x.Subject.SubjectName,
            ["rating"] = x => x.Rating, ["createdAt"] = x => x.CreatedAt, ["semesterId"] = x => x.SemesterId
        }, x => x.Student.StudentName.Contains(term) || x.Subject.SubjectName.Contains(term) ||
            x.Faculty.FacultyName.Contains(term) || (x.Comment != null && x.Comment.Contains(term)),
            x => new ResponseFeedbackDTO(x.FeedbackId, x.StudentId, x.Student.StudentName,
                x.FacultyId, x.Faculty.FacultyName, x.SubjectId, x.Subject.SubjectName, x.SemesterId,
                x.Rating, x.Comment, x.CreatedAt), "feedbackId", true));
    }

    [HttpGet("summary"), Authorize(Roles = "Admin")]
    public Task<IActionResult> Summary([FromQuery] QueryParamsDTO query, string? facultyId,
        string? subjectId, string? semesterId) => Aggregate(Filter(facultyId, subjectId, semesterId), query, false);

    [HttpGet("my-summary"), Authorize(Roles = "Faculty")]
    public async Task<IActionResult> MySummary([FromQuery] QueryParamsDTO query)
    {
        var id = await actor.GetFacultyIdAsync();
        if (string.IsNullOrWhiteSpace(id)) return NotFound("Faculty profile not linked.");
        return await Aggregate(Filter(id, null, null), query, true);
    }

    private async Task<IActionResult> Aggregate(IQueryable<Feedback> rows, QueryParamsDTO query, bool comments)
    {
        var term = query.Search?.Trim() ?? "";
        var groups = rows.GroupBy(x => new { x.FacultyId, x.Faculty.FacultyName, x.SubjectId, x.Subject.SubjectName })
            .Select(g => new { g.Key.FacultyId, g.Key.FacultyName, g.Key.SubjectId, g.Key.SubjectName,
                AverageRating = g.Average(x => (double)x.Rating), Count = g.Count() });
        var page = await groups.ToPagedResultAsync(query, new()
        {
            ["subjectName"] = x => x.SubjectName, ["facultyName"] = x => x.FacultyName,
            ["averageRating"] = x => x.AverageRating, ["count"] = x => x.Count
        }, x => x.FacultyName.Contains(term) || x.SubjectName.Contains(term),
            x => new FeedbackSummaryDTO(x.FacultyId, x.FacultyName, x.SubjectId, x.SubjectName,
                x.AverageRating, x.Count), "subjectName");
        if (comments && page.Items.Count > 0)
        {
            var subjects = page.Items.Select(x => x.SubjectId).ToArray();
            var notes = await rows.Where(x => subjects.Contains(x.SubjectId) && x.Comment != null)
                .OrderBy(x => x.Comment).Select(x => new { x.SubjectId, x.Comment }).ToListAsync();
            var bySubject = notes.ToLookup(x => x.SubjectId, x => x.Comment!);
            foreach (var item in page.Items) item.Comments = bySubject[item.SubjectId].ToList();
        }
        return Ok(page);
    }
}
