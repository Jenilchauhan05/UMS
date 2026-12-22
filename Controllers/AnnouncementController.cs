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
public class AnnouncementController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    private const string Writers = "Admin,Faculty";

    private Expression<Func<Announcement, ResponseAnnouncementDTO>> Projection()
    {
        var admin = actor.GetRole() == "Admin";
        var id = actor.GetUserId();
        var faculty = actor.GetRole() == "Faculty";
        return a => new(a.AnnouncementId, a.Title, a.Message, a.Type, a.TargetRole, a.SemesterId,
            a.CreatedByUserId, a.CreatedAt, a.ExpiresAt, a.IsActive, admin || (faculty && a.CreatedByUserId == id));
    }

    private async Task<IQueryable<Announcement>> Visible(string? type)
    {
        var rows = db.Announcements.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(type)) rows = rows.Where(a => a.Type == type);
        var role = actor.GetRole();
        if (role == "Admin") return rows;
        var now = DateTimeOffset.UtcNow;
        rows = rows.Where(a => a.IsActive && (a.ExpiresAt == null || a.ExpiresAt > now)
            && (a.TargetRole == "All" || a.TargetRole == role));
        if (role == "Student")
        {
            var student = await actor.GetStudentIdAsync();
            var semester = await db.Enrollments.Where(e => e.StudentId == student && e.Status)
                .OrderByDescending(e => e.AdmissionDate).ThenByDescending(e => e.EnrollmentId)
                .Select(e => e.SemesterId).FirstOrDefaultAsync();
            rows = rows.Where(a => a.SemesterId == null || a.SemesterId == semester);
        }
        return rows;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] QueryParamsDTO query, string? type) =>
        await Page(await Visible(type), query);

    // Authors need access to their own student-only and unpublished messages outside the feed.
    [HttpGet("manage"), Authorize(Roles = Writers)]
    public async Task<IActionResult> Manage([FromQuery] QueryParamsDTO query, string? type)
    {
        var rows = db.Announcements.AsNoTracking();
        var id = actor.GetUserId();
        if (actor.GetRole() != "Admin") rows = rows.Where(a => a.CreatedByUserId == id);
        if (!string.IsNullOrWhiteSpace(type)) rows = rows.Where(a => a.Type == type);
        return await Page(rows, query);
    }

    private async Task<IActionResult> Page(IQueryable<Announcement> rows, QueryParamsDTO query)
    {
        var term = query.Search?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(query.SortBy)) query.SortOrder = "desc";
        return Ok(await rows.ToPagedResultAsync(query, new()
        {
            ["createdAt"] = a => a.CreatedAt, ["title"] = a => a.Title,
            ["targetRole"] = a => a.TargetRole, ["type"] = a => a.Type
        }, a => a.Title.Contains(term) || a.Message.Contains(term), Projection(), "createdAt", true));
    }

    [HttpGet("latest")]
    public async Task<IActionResult> Latest(string? type, int count = 5) =>
        Ok(await (await Visible(type)).OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.AnnouncementId).Take(Math.Clamp(count, 1, 50)).Select(Projection()).ToListAsync());

    [HttpPost, Authorize(Roles = Writers)]
    public Task<IActionResult> Create(CreateAnnouncementDTO body) => Save(new Announcement
    {
        CreatedByUserId = actor.GetUserId(), CreatedAt = DateTimeOffset.UtcNow
    }, body);

    private bool CanWrite(Announcement row) =>
        actor.GetRole() == "Admin" || row.CreatedByUserId == actor.GetUserId();

    [HttpPut("{id:int}"), Authorize(Roles = Writers)]
    public async Task<IActionResult> Update(int id, UpdateAnnouncementDTO body)
    {
        var row = await db.Announcements.FindAsync(id);
        if (row == null) return NotFound("Announcement not found.");
        if (!CanWrite(row)) return Forbid();
        return await Save(row, body);
    }

    private async Task<IActionResult> Save(Announcement row, AnnouncementDTO body)
    {
        if (body.SemesterId != null && !await db.Semesters.AnyAsync(s => s.SemesterId == body.SemesterId))
            return BadRequest("Semester not found.");
        row.Title = body.Title.Trim();
        row.Message = body.Message.Trim();
        row.Type = body.Type;
        row.TargetRole = body.TargetRole;
        row.SemesterId = body.SemesterId;
        row.IsActive = body.IsActive;
        row.ExpiresAt = body.ExpiresAt;
        if (row.AnnouncementId == 0) db.Announcements.Add(row);
        await db.SaveChangesAsync();
        return Ok(Projection().Compile()(row));
    }

    [HttpDelete("{id:int}"), Authorize(Roles = Writers)]
    public async Task<IActionResult> Delete(int id)
    {
        var row = await db.Announcements.FindAsync(id);
        if (row == null) return NotFound("Announcement not found.");
        if (!CanWrite(row)) return Forbid();
        db.Announcements.Remove(row);
        await db.SaveChangesAsync();
        return Ok(new { id });
    }
}
