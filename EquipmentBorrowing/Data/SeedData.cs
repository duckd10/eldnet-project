using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>(); // Add using Microsoft.AspNetCore.Identity; if missing
        foreach (var role in new[] { "Administrator", "Staff", "Borrower" })
            if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));

        var users = services.GetRequiredService<UserManager<IdentityUser>>(); // Add using Microsoft.AspNetCore.Identity; if missing
        const string email = "admin@school.local";
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await users.CreateAsync(admin, "Admin123!");
            await users.AddToRoleAsync(admin, "Administrator");
        }
    }
}
