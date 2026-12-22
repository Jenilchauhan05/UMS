using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Common;
using UMS.Data;
using UMS.DTOs;
using UMS.Models;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class FeePaymentController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] QueryParamsDTO q, string? studentId, int? feeStructureId,
        DateOnly? fromDate, DateOnly? toDate)
    {
        if (fromDate > toDate) return BadRequest("Invalid payment date range.");
        var rows = db.FeePayments.AsNoTracking();
        if (studentId != null) rows = rows.Where(p => p.StudentId == studentId);
        if (feeStructureId != null) rows = rows.Where(p => p.FeeStructureId == feeStructureId);
        if (fromDate != null) rows = rows.Where(p => p.PaymentDate >= fromDate);
        if (toDate != null) rows = rows.Where(p => p.PaymentDate <= toDate);
        var search = q.Search?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(q.SortBy)) q.SortOrder = "desc";
        return Ok(await rows.ToPagedResultAsync(q, new()
        {
            ["paymentId"] = p => p.PaymentId, ["receiptNumber"] = p => p.ReceiptNumber,
            ["paymentDate"] = p => p.PaymentDate, ["studentName"] = p => p.Student.StudentName,
            ["title"] = p => p.FeeStructure.Title, ["amountPaid"] = p => p.AmountPaid, ["paymentMode"] = p => p.PaymentMode
        }, p => p.Student.StudentName.Contains(search) || p.ReceiptNumber.Contains(search) ||
            p.FeeStructure.Title.Contains(search), FeeLedger.Payment, "paymentId", true));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFeePaymentDTO body)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var fee = await FeeLedger.LockAsync(db, body.FeeStructureId);
        if (fee == null || !fee.IsActive) return BadRequest("Select an active fee.");
        if (!await db.Enrollments.AnyAsync(e => e.StudentId == body.StudentId && e.Status && e.SemesterId == fee.SemesterId))
            return BadRequest("Student is not enrolled in this semester.");
        var paid = await db.FeePayments.Where(p => p.StudentId == body.StudentId && p.FeeStructureId == fee.FeeStructureId)
            .SumAsync(p => p.AmountPaid);
        if (body.AmountPaid <= 0 || body.AmountPaid > fee.Amount - paid)
            return BadRequest($"Payment must be positive and cannot exceed the balance of {fee.Amount - paid:F2}.");
        var row = new FeePayment
        {
            StudentId = body.StudentId, FeeStructureId = fee.FeeStructureId, AmountPaid = body.AmountPaid,
            PaymentDate = body.PaymentDate, PaymentMode = body.PaymentMode, ReferenceNo = body.ReferenceNo?.Trim(),
            Remarks = body.Remarks?.Trim(), RecordedByUserId = actor.GetUserId(),
            ReceiptNumber = Guid.NewGuid().ToString("N")
        };
        db.FeePayments.Add(row);
        await db.SaveChangesAsync();
        // Use the database identity so independent fee structures never allocate the same receipt.
        row.ReceiptNumber = $"RCPT-{row.PaymentDate:yyyyMMdd}-{row.PaymentId:D4}";
        await db.SaveChangesAsync();
        var receipt = await db.FeePayments.Where(p => p.PaymentId == row.PaymentId).Select(FeeLedger.Payment).SingleAsync();
        await tx.CommitAsync();
        return Ok(receipt);
    }
}
