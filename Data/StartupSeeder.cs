using System.Data;
using Microsoft.EntityFrameworkCore;
using UMS.Models;

namespace UMS.Data;

public static class StartupSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration config)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var roles = await db.Roles.ToListAsync();
        foreach (var name in new[] { "Admin", "Faculty", "Student" })
        {
            if (roles.Any(r => string.Equals(r.RoleName, name, StringComparison.OrdinalIgnoreCase)))
                continue;

            var role = new Role { RoleName = name };
            roles.Add(role);
            db.Roles.Add(role);
        }

        const string email = "admin@ums.com";
        if (!await db.Users.AnyAsync(u => u.Email.ToLower() == email))
        {
            var password = config["Seed:AdminPassword"];
            if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
                throw new InvalidOperationException("Set Seed__AdminPassword (at least 12 characters) for initial setup.");

            db.Users.Add(new User
            {
                Email = email, IsActive = true,
                Role = roles.First(r => r.RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase)),
                Password = BCrypt.Net.BCrypt.HashPassword(password, 12)
            });
        }
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
