using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Models;
using UMS.DTOs;
using System.Linq.Expressions;

namespace UMS.Services;

internal static class FeeLedger
{
    // Acquire the same row lock for edits and payments, before reading the balance.
    internal static Task<FeeStructure?> LockAsync(AppDbContext db, int id)
    {
        IQueryable<FeeStructure> rows = db.FeeStructures;
        if (db.Database.IsSqlServer())
            rows = db.FeeStructures.FromSqlInterpolated(
                $"SELECT * FROM [FeeStructure] WITH (UPDLOCK, HOLDLOCK) WHERE [FeeStructureId] = {id}");
        return rows.SingleOrDefaultAsync(f => f.FeeStructureId == id);
    }

    internal static readonly Expression<Func<FeePayment, ResponseFeePaymentDTO>> Payment = p =>
        new(p.PaymentId, p.StudentId, p.Student.StudentName, p.Student.EnrollmentNo,
            p.FeeStructureId, p.FeeStructure.Title, p.FeeStructure.SemesterId, p.AmountPaid,
            p.PaymentDate, p.PaymentMode, p.ReferenceNo, p.ReceiptNumber, p.RecordedByUserId, p.Remarks);
}
