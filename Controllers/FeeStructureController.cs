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
public class FeeStructureController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    private async Task<IQueryable<FeeStructure>> Visible()
    {
        var rows = db.FeeStructures.AsNoTracking();
        if (actor.GetRole() == "Admin") return rows;
        if (actor.GetRole() == "Faculty")
        {
            var faculty = await actor.GetFacultyIdAsync();
            return rows.Where(f => f.IsActive && db.Faculties.Any(t => t.FacultyId == faculty && t.SemesterId == f.SemesterId));
        }
        var id = await actor.GetStudentIdAsync();
        return rows.Where(f => f.IsActive && db.Enrollments.Any(e => e.StudentId == id && e.Status && e.SemesterId == f.SemesterId));
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] QueryParamsDTO q, string? semesterId, bool? isActive)
    {
        var rows = await Visible();
        if (semesterId != null) rows = rows.Where(f => f.SemesterId == semesterId);
        if (isActive != null) rows = rows.Where(f => f.IsActive == isActive);
        var search = q.Search?.Trim() ?? "";
        return Ok(await rows.ToPagedResultAsync(q, new()
        {
            ["feeStructureId"] = f => f.FeeStructureId, ["title"] = f => f.Title,
            ["amount"] = f => f.Amount, ["semesterId"] = f => f.SemesterId, ["dueDate"] = f => f.DueDate
        }, f => f.Title.Contains(search) || f.SemesterId.Contains(search),
            f => new ResponseFeeStructureDTO(f.FeeStructureId, f.SemesterId, f.Title, f.Amount, f.DueDate, f.IsActive),
            "feeStructureId"));
    }

    [HttpGet("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Get(int id) =>
        await db.FeeStructures.FindAsync(id) is FeeStructure f ? Ok(f) : NotFound("Fee not found.");

    [HttpPost, Authorize(Roles = "Admin")]
    public Task<IActionResult> Create(CreateFeeStructureDTO body) => Save(null, body);

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public Task<IActionResult> Update(int id, UpdateFeeStructureDTO body) => Save(id, body);

    private async Task<IActionResult> Save(int? id, CreateFeeStructureDTO body)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var fee = id.HasValue ? await FeeLedger.LockAsync(db, id.Value) : new FeeStructure();
        if (fee == null) return NotFound("Fee not found.");
        if (!await db.Semesters.AnyAsync(s => s.SemesterId == body.SemesterId))
            return BadRequest("Select a valid semester.");
        if (id.HasValue && await db.FeePayments.AnyAsync(p => p.FeeStructureId == id) &&
            (fee.SemesterId != body.SemesterId || fee.Amount != body.Amount || fee.Title != body.Title.Trim()))
            return Conflict("The semester, title and amount are locked after the first payment.");
        fee.Title = body.Title.Trim();
        fee.Amount = body.Amount;
        fee.SemesterId = body.SemesterId;
        fee.DueDate = body.DueDate;
        fee.IsActive = body.IsActive;
        if (!id.HasValue) db.FeeStructures.Add(fee);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(fee);
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var fee = await FeeLedger.LockAsync(db, id);
        if (fee == null) return NotFound("Fee not found.");
        if (await db.FeePayments.AnyAsync(p => p.FeeStructureId == id))
            return Conflict("This fee has payment records. Deactivate it to retain receipts.");
        db.FeeStructures.Remove(fee);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { id });
    }
}
