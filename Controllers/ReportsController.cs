using System.Globalization;
using System.Linq.Expressions;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Common;
using UMS.Data;
using UMS.DTOs;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin,Faculty")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpGet("students")]
    public Task<IActionResult> Students([FromQuery] ReportQuery q)
    {
        var rows = db.Enrollments.AsQueryable();
        if (q.SemesterId != null) rows = rows.Where(e => e.SemesterId == q.SemesterId);
        if (q.Division != null) rows = rows.Where(e => e.Division == q.Division);
        var term = q.Search?.Trim() ?? "";
        return Report(rows.Select(e => new StudentReportDTO
        {
            EnrollmentId = e.EnrollmentId, StudentId = e.StudentId, StudentName = e.Student!.StudentName,
            EnrollmentNumber = e.Student.EnrollmentNo, SemesterId = e.SemesterId,
            SemesterName = e.Semester!.SemesterName, Division = e.Division, RollNo = e.RollNo
        }), q, r => r.StudentName.Contains(term) || r.EnrollmentNumber.ToString().Contains(term),
            "EnrollmentId", "students");
    }

    [HttpGet("results")]
    public Task<IActionResult> Results([FromQuery] ReportQuery q)
    {
        var rows = db.Marks.AsQueryable();
        if (q.SemesterId != null) rows = rows.Where(m => m.Enrollment!.SemesterId == q.SemesterId);
        if (q.ExamId != null) rows = rows.Where(m => m.ExamId == q.ExamId);
        var term = q.Search?.Trim() ?? "";
        return Report(rows.Select(m => new ResultReportDTO
        {
            MarksId = m.MarksId, EnrollmentId = m.EnrollmentId, SemesterId = m.Enrollment!.SemesterId,
            StudentName = m.Enrollment.Student!.StudentName, SubjectName = m.Subject!.SubjectName,
            ExamId = m.ExamId, ExamName = m.Exam!.ExamName, InternalMarks = m.InternalMarks,
            ExternalMarks = m.ExternalMarks, TotalMarks = m.InternalMarks + m.ExternalMarks,
            Percentage = m.InternalMarks + m.ExternalMarks,
            ExamPercentage = Math.Round(db.Marks
                .Where(other => other.EnrollmentId == m.EnrollmentId && other.ExamId == m.ExamId)
                .Average(other => (decimal)(other.InternalMarks + other.ExternalMarks)), 2)
        }), q, r => r.StudentName.Contains(term) || r.SubjectName.Contains(term) || r.ExamName.Contains(term),
            "MarksId", "results");
    }

    [HttpGet("attendance")]
    public Task<IActionResult> Attendance([FromQuery] ReportQuery q)
    {
        if (q.FromDate > q.ToDate)
            return Task.FromResult<IActionResult>(BadRequest("fromDate must be on or before toDate."));

        IQueryable<AttendanceReportDTO> rows;
        if (q.FromDate.HasValue || q.ToDate.HasValue)
        {
            var from = q.FromDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.MinValue;
            var to = q.ToDate?.ToDateTime(TimeOnly.MaxValue) ?? DateTime.MaxValue;
            var logs = db.AttendanceLogs.Where(a => a.AttendanceDate >= from && a.AttendanceDate <= to);
            if (q.SemesterId != null) logs = logs.Where(a => a.Enrollment!.SemesterId == q.SemesterId);
            if (q.SubjectId != null) logs = logs.Where(a => a.SubjectId == q.SubjectId);
            rows = logs.GroupBy(a => new { a.EnrollmentId, a.Enrollment!.Student!.StudentName,
                    a.Enrollment.SemesterId, a.SubjectId, a.Subject!.SubjectName })
                .Select(g => new AttendanceReportDTO
                {
                    EnrollmentId = g.Key.EnrollmentId, StudentName = g.Key.StudentName,
                    SemesterId = g.Key.SemesterId, SubjectId = g.Key.SubjectId, SubjectName = g.Key.SubjectName,
                    PresentLectures = g.Count(a => a.IsPresent), TotalLectures = g.Count(),
                    Percentage = Math.Round(100m * g.Count(a => a.IsPresent) / g.Count(), 2)
                });
        }
        else
        {
            var summaries = db.Attendances.AsQueryable();
            if (q.SemesterId != null) summaries = summaries.Where(a => a.Enrollment!.SemesterId == q.SemesterId);
            if (q.SubjectId != null) summaries = summaries.Where(a => a.SubjectId == q.SubjectId);
            rows = summaries.Select(a => new AttendanceReportDTO
            {
                EnrollmentId = a.EnrollmentId, StudentName = a.Enrollment!.Student!.StudentName,
                SemesterId = a.Enrollment.SemesterId, SubjectId = a.SubjectId, SubjectName = a.Subject!.SubjectName,
                PresentLectures = a.PresentLectures, TotalLectures = a.TotalLectures,
                Percentage = a.TotalLectures == 0 ? 0 : Math.Round(100m * a.PresentLectures / a.TotalLectures, 2)
            });
        }
        if (q.BelowThreshold.HasValue) rows = rows.Where(r => r.Percentage < q.BelowThreshold.Value);
        var term = q.Search?.Trim() ?? "";
        return Report(rows, q, r => r.StudentName.Contains(term) || r.SubjectName.Contains(term),
            "EnrollmentId", "attendance");
    }

    private async Task<IActionResult> Report<T>(IQueryable<T> rows, ReportQuery q,
        Expression<Func<T, bool>> search, string defaultKey, string name)
    {
        // Only the public report DTO fields are exposed for sorting and export.
        var columns = typeof(T).GetProperties();
        var item = Expression.Parameter(typeof(T), "row");
        var fields = columns.ToDictionary(p => p.Name, p => Expression.Lambda<Func<T, object>>(
            Expression.Convert(Expression.Property(item, p), typeof(object)), item));
        if (!string.Equals(q.Format, "csv", StringComparison.OrdinalIgnoreCase))
            return Ok(await rows.ToPagedResultAsync(q, fields, search, row => row, defaultKey));

        if (!string.IsNullOrWhiteSpace(q.Search)) rows = rows.Where(search);
        rows = QueryableExtensions.ApplySorting(rows, q.SortBy, q.SortOrder, fields, defaultKey, false);
        var csv = new StringBuilder().AppendLine(string.Join(",", columns.Select(p => p.Name)));
        await foreach (var row in rows.AsAsyncEnumerable().WithCancellation(HttpContext.RequestAborted))
            csv.AppendLine(string.Join(",", columns.Select(p => CsvCell(p.GetValue(row)))));
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", name + ".csv");
    }

    private static string CsvCell(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        if (text.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@') text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
