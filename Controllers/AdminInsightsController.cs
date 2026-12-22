using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Services;

namespace UMS.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class AdminInsightsController(AppDbContext db, ICurrentUserService actor) : ControllerBase
{
    [HttpGet("pending-actions")]
    public async Task<IActionResult> PendingActions(CancellationToken cancellationToken)
    {
        if (actor.GetUserId() <= 0) return Forbid();
        var pendingRegistrations = await db.SemesterRegistrations.CountAsync(r => r.Status == "Pending", cancellationToken);
        var pendingServiceRequests = await db.ServiceRequests.CountAsync(r => r.Status == "Pending", cancellationToken);
        return Ok(new { pendingRegistrations, pendingServiceRequests });
    }
}
