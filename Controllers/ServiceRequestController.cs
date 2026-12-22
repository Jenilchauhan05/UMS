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
public class ServiceRequestController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    [HttpPost, Authorize(Roles = "Student")]
    public async Task<IActionResult> Create(CreateServiceRequestDTO body)
    {
        var student = await actor.GetStudentIdAsync();
        if (student == null) return NotFound("Student profile not linked.");
        var row = new ServiceRequest { StudentId = student, RequestType = body.RequestType, Reason = body.Reason.Trim() };
        db.ServiceRequests.Add(row);
        await db.SaveChangesAsync();
        return Ok(new { row.RequestId, row.Status, row.CreatedAt });
    }

    [HttpGet("my"), Authorize(Roles = "Student")]
    public async Task<IActionResult> My([FromQuery] QueryParamsDTO query, string? status, string? requestType)
    {
        var student = await actor.GetStudentIdAsync();
        if (student == null) return NotFound("Student profile not linked.");
        return await Page(db.ServiceRequests.Where(x => x.StudentId == student), query, status, requestType);
    }

    [HttpGet, Authorize(Roles = "Admin")]
    public Task<IActionResult> List([FromQuery] QueryParamsDTO query, string? status, string? requestType, string? studentId)
    {
        var rows = db.ServiceRequests.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(studentId)) rows = rows.Where(x => x.StudentId == studentId);
        return Page(rows, query, status, requestType);
    }

    private async Task<IActionResult> Page(IQueryable<ServiceRequest> rows, QueryParamsDTO query,
        string? status, string? requestType)
    {
        if (!string.IsNullOrWhiteSpace(status)) rows = rows.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(requestType)) rows = rows.Where(x => x.RequestType == requestType);
        var term = query.Search?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(query.SortBy)) query.SortOrder = "desc";
        return Ok(await rows.ToPagedResultAsync(query, new()
        {
            ["requestId"] = x => x.RequestId, ["studentName"] = x => x.Student.StudentName,
            ["requestType"] = x => x.RequestType, ["status"] = x => x.Status, ["createdAt"] = x => x.CreatedAt
        }, x => x.Student.StudentName.Contains(term) || x.RequestType.Contains(term) || x.Reason.Contains(term),
            x => new ResponseServiceRequestDTO(x.RequestId, x.StudentId, x.Student.StudentName,
                x.RequestType, x.Reason, x.Status, x.Remarks, x.CreatedAt, x.ReviewedAt, x.ReviewedByUserId),
            "requestId", true));
    }

    [HttpPatch("{id:int}/review"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(int id, UpdateServiceRequestDTO body)
    {
        var row = await db.ServiceRequests.SingleOrDefaultAsync(x => x.RequestId == id);
        if (row == null) return NotFound("Service request not found.");
        if (row.Status is "Completed" or "Rejected" || row.Status == body.Status)
            return Conflict("The request status has changed. Refresh the list before reviewing.");
        row.Status = body.Status;
        row.ReviewedAt = DateTimeOffset.UtcNow;
        row.ReviewedByUserId = actor.GetUserId();
        row.Remarks = string.IsNullOrWhiteSpace(body.Remarks) ? null : body.Remarks.Trim();
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Conflict("Another reviewer updated this request. Refresh the list."); }
        return Ok(new { row.RequestId, row.Status, row.Remarks, row.ReviewedAt, row.ReviewedByUserId });
    }
}
