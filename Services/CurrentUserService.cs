using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UMS.Data;

namespace UMS.Services;

public interface ICurrentUserService
{
    int GetUserId();
    string GetRole();
    Task<string?> GetStudentIdAsync();
    Task<string?> GetFacultyIdAsync();
}

public sealed class CurrentUserService(IHttpContextAccessor http, AppDbContext db) : ICurrentUserService
{
    public int GetUserId() => db.ActorId;
    public string GetRole() => http.HttpContext?.User.FindFirstValue(ClaimTypes.Role) ?? "";

    public async Task<string?> GetStudentIdAsync()
    {
        var id = GetUserId();
        if (id <= 0 || GetRole() != "Student") return null;
        return await db.Students.Where(s => s.UserId == id && s.User!.IsActive &&
            s.User.Role!.RoleName == "Student").Select(s => s.StudentId).SingleOrDefaultAsync();
    }

    public async Task<string?> GetFacultyIdAsync()
    {
        var id = GetUserId();
        if (id <= 0 || GetRole() != "Faculty") return null;
        return await db.Faculties.Where(f => f.UserId == id && f.User!.IsActive &&
            f.User.Role!.RoleName == "Faculty").Select(f => f.FacultyId).SingleOrDefaultAsync();
    }
}
