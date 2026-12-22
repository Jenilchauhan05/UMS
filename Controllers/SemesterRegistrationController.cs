using System.Data;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UMS.Common;
using UMS.Data;
using UMS.DTOs;
using UMS.Models;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class SemesterRegistrationController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    private static readonly Expression<Func<SemesterRegistration, ResponseSemesterRegistrationDTO>> Project =
        r => new(r.RegistrationId, r.StudentId, r.Student.StudentName, r.SemesterId, r.Semester.SemesterName,
            r.AcademicYear, r.Status, r.RequestedAt, r.ReviewedAt, r.ReviewedByUserId, r.Remarks);

    private async Task<(RegistrationTermDTO? Current, RegistrationTermDTO? Next, string? Year)> Terms(string student)
    {
        var term = await db.Enrollments.Where(e => e.StudentId == student && e.Status)
            .OrderByDescending(e => e.AdmissionDate).ThenByDescending(e => e.EnrollmentId)
            .Select(e => new { e.AcademicYear, e.SemesterId, e.Semester!.SemesterName,
                e.Semester.SemesterNumber, e.Semester.CourseId }).FirstOrDefaultAsync();
        if (term == null) return (null, null, null);
        var next = await db.Semesters.Where(s => s.IsActive && s.CourseId == term.CourseId &&
                s.SemesterNumber == term.SemesterNumber + 1)
            .OrderBy(s => s.SemesterId)
            .Select(s => new RegistrationTermDTO(s.SemesterId, s.SemesterName, s.SemesterNumber, s.CourseId))
            .FirstOrDefaultAsync();
        return (new(term.SemesterId, term.SemesterName, term.SemesterNumber, term.CourseId), next, term.AcademicYear);
    }

    private Task<bool> Enrolled(string student, string semester, string year) =>
        db.Enrollments.AnyAsync(e => e.StudentId == student && e.SemesterId == semester && e.AcademicYear == year);

    [HttpGet("my-status"), Authorize(Roles = "Student")]
    public async Task<IActionResult> MyStatus([FromQuery] string? academicYear = null)
    {
        var student = await actor.GetStudentIdAsync();
        if (student == null) return NotFound("Student profile not linked.");
        var (current, next, year) = await Terms(student);
        var requests = await db.SemesterRegistrations.Where(r => r.StudentId == student)
            .OrderByDescending(r => r.RequestedAt).ThenByDescending(r => r.RegistrationId)
            .Select(Project).ToListAsync();
        var targetYear = string.IsNullOrWhiteSpace(academicYear) ? year : academicYear.Trim();
        var canRegister = next != null && targetYear != null &&
            !requests.Any(r => r.SemesterId == next.SemesterId && r.AcademicYear == targetYear) &&
            !await Enrolled(student, next.SemesterId, targetYear);
        return Ok(new RegistrationStatusDTO(current, next, year, canRegister, requests));
    }

    [HttpPost, Authorize(Roles = "Student")]
    public async Task<IActionResult> Create(CreateSemesterRegistrationDTO body)
    {
        var student = await actor.GetStudentIdAsync();
        if (student == null) return NotFound("Student profile not linked.");
        var (_, next, _) = await Terms(student);
        if (next == null || next.SemesterId != body.SemesterId)
            return BadRequest("Only the next active semester in your course is available.");
        if (await Enrolled(student, body.SemesterId, body.AcademicYear))
            return Conflict("You are already enrolled for this semester and year.");
        const string duplicate = "A request already exists for this semester and year.";
        if (await db.SemesterRegistrations.AnyAsync(r => r.StudentId == student &&
            r.SemesterId == body.SemesterId && r.AcademicYear == body.AcademicYear))
            return Conflict(duplicate);

        var row = new SemesterRegistration { StudentId = student, SemesterId = next.SemesterId,
            AcademicYear = body.AcademicYear };
        db.SemesterRegistrations.Add(row);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(duplicate);
        }
        return Ok(await db.SemesterRegistrations.Where(r => r.RegistrationId == row.RegistrationId)
            .Select(Project).SingleAsync());
    }

    [HttpGet, Authorize(Roles = "Admin")]
    public async Task<IActionResult> List([FromQuery] QueryParamsDTO query, string? status,
        string? semesterId, string? academicYear)
    {
        var rows = db.SemesterRegistrations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status)) rows = rows.Where(r => r.Status == status);
        if (!string.IsNullOrWhiteSpace(semesterId)) rows = rows.Where(r => r.SemesterId == semesterId);
        if (!string.IsNullOrWhiteSpace(academicYear)) rows = rows.Where(r => r.AcademicYear == academicYear.Trim());
        var search = query.Search?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(query.SortBy)) query.SortOrder = "desc";
        return Ok(await rows.ToPagedResultAsync(query, new()
        {
            ["registrationId"] = r => r.RegistrationId, ["studentName"] = r => r.Student.StudentName,
            ["semesterName"] = r => r.Semester.SemesterName, ["academicYear"] = r => r.AcademicYear,
            ["status"] = r => r.Status, ["requestedAt"] = r => r.RequestedAt
        }, r => r.Student.StudentName.Contains(search), Project, "registrationId", true));
    }

    [HttpPatch("{id:int}/review"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(int id, UpdateSemesterRegistrationDTO body)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        // Serialize competing reviews before reading pending state and allocating roll numbers.
        if (db.Database.IsSqlServer())
        {
            var result = new SqlParameter("@result", SqlDbType.Int) { Direction = ParameterDirection.Output };
            await db.Database.ExecuteSqlRawAsync("""
                EXEC @result = sp_getapplock @Resource='UMS.SemesterRegistration.Review',
                    @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=5000
                """, result);
            if ((int)result.Value < 0) return Conflict("Another review is in progress. Try again.");
        }
        var row = await db.SemesterRegistrations.SingleOrDefaultAsync(r => r.RegistrationId == id);
        if (row == null) return NotFound("Registration not found.");
        if (row.Status != "Pending") return Conflict("This request has already been reviewed.");
        if (body.Status == "Approved" && !await Enrolled(row.StudentId, row.SemesterId, row.AcademicYear))
        {
            var division = body.Division!.Trim().ToUpperInvariant();
            var last = await db.Enrollments.Where(e => e.SemesterId == row.SemesterId &&
                e.Division.Trim().ToUpper() == division).MaxAsync(e => (int?)e.RollNo) ?? 0;
            if (last == int.MaxValue) return Conflict("No roll numbers remain in this division.");
            db.Enrollments.Add(new Enrollment
            {
                StudentId = row.StudentId, SemesterId = row.SemesterId, AcademicYear = row.AcademicYear,
                Division = division, RollNo = last + 1, Status = true
            });
        }
        row.Status = body.Status;
        row.ReviewedAt = DateTimeOffset.UtcNow;
        row.ReviewedByUserId = actor.GetUserId();
        row.Remarks = string.IsNullOrWhiteSpace(body.Remarks) ? null : body.Remarks.Trim();
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict("Request changed. Refresh and try again."); }
        var response = await db.SemesterRegistrations.Where(r => r.RegistrationId == id).Select(Project).SingleAsync();
        await tx.CommitAsync();
        return Ok(response);
    }
}
