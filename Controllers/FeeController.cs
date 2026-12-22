using System.Text;
using System.Globalization;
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
public class FeeController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    private IQueryable<FeeBalanceDTO> Balances(string? student)
    {
        var terms = db.Enrollments.Where(e => e.Status && (student == null || student == e.StudentId))
            .Select(e => new { e.StudentId, e.SemesterId }).Distinct();
        return from e in terms
               join s in db.Students on e.StudentId equals s.StudentId
               join f in db.FeeStructures on e.SemesterId equals f.SemesterId
               where f.IsActive
               select new FeeBalanceDTO
               {
                   StudentId = s.StudentId, StudentName = s.StudentName, EnrollmentNo = s.EnrollmentNo,
                   FeeStructureId = f.FeeStructureId, Title = f.Title, SemesterId = f.SemesterId,
                   DueDate = f.DueDate, Amount = f.Amount,
                   TotalPaid = db.FeePayments.Where(p => p.StudentId == s.StudentId && p.FeeStructureId == f.FeeStructureId)
                       .Sum(p => p.AmountPaid)
               };
    }

    [HttpGet("my"), Authorize(Roles = "Student")]
    public async Task<IActionResult> My()
    {
        var id = await actor.GetStudentIdAsync();
        if (id == null) return NotFound("Student profile not linked.");
        var fees = await Balances(id).ToListAsync();
        var payments = await db.FeePayments.Where(p => p.StudentId == id).OrderByDescending(p => p.PaymentId)
            .Select(FeeLedger.Payment).ToListAsync();
        return Ok(new { fees = fees.OrderBy(x => x.DueDate), payments });
    }

    [HttpGet("student/{studentId}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> StudentFees(string studentId) => Ok(await Balances(studentId).ToListAsync());

    [HttpGet("receipt/{paymentId:int}"), Authorize(Roles = "Admin,Student")]
    public async Task<IActionResult> Receipt(int paymentId)
    {
        var rows = db.FeePayments.Where(p => p.PaymentId == paymentId);
        if (actor.GetRole() != "Admin")
        {
            var id = await actor.GetStudentIdAsync();
            if (id == null || !await rows.AnyAsync(p => p.StudentId == id)) return Forbid();
        }
        var receipt = await rows.Select(FeeLedger.Payment).SingleOrDefaultAsync();
        return receipt == null ? NotFound("Receipt not found.") : Ok(receipt);
    }

    [HttpGet("defaulters"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Defaulters([FromQuery] QueryParamsDTO q, string? semesterId, int? feeStructureId, string? format)
    {
        var search = q.Search?.Trim() ?? "";
        var rows = Balances(null).Where(x => x.Amount > x.TotalPaid);
        if (semesterId != null) rows = rows.Where(x => x.SemesterId == semesterId);
        if (feeStructureId != null) rows = rows.Where(x => x.FeeStructureId == feeStructureId);
        if (search.Length > 0) rows = rows.Where(x => x.StudentName.Contains(search) || x.Title.Contains(search)
            || x.EnrollmentNo.ToString().Contains(search));
        if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
        {
            var csv = new StringBuilder("Enrollment,Student,Semester,Fee,Due date,Amount,Paid,Due,Status\r\n");
            foreach (var x in await rows.OrderBy(x => x.EnrollmentNo).ToListAsync())
                csv.AppendLine(FormattableString.Invariant($"{x.EnrollmentNo},{Cell(x.StudentName)},{Cell(x.SemesterId)},{Cell(x.Title)},{x.DueDate:yyyy-MM-dd},{x.Amount:F2},{x.TotalPaid:F2},{x.Due:F2},{x.Status}"));
            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", "outstanding-fees.csv");
        }
        return Ok(await rows.ToPagedResultAsync(q, new()
        {
            ["studentName"] = x => x.StudentName, ["title"] = x => x.Title, ["dueDate"] = x => x.DueDate,
            ["due"] = x => x.Amount - x.TotalPaid, ["enrollmentNo"] = x => x.EnrollmentNo,
            ["amount"] = x => x.Amount, ["totalPaid"] = x => x.TotalPaid
        }, null, x => x, "enrollmentNo"));
    }

    private static string Cell(string value)
    {
        var text = value.TrimStart();
        if (text.Length > 0 && "=+-@".Contains(text[0])) text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}

