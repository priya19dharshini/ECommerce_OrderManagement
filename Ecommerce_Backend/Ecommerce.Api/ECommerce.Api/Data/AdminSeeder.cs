
using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(
        AppDbContext context,
        IConfiguration configuration)
    {
        var adminName = configuration["AdminSeed:Name"];
        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(adminName) ||
            string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "Admin seed credentials are missing from User Secrets.");
        }

        if (adminPassword.Length < 8)
        {
            throw new InvalidOperationException(
                "Admin seed password must contain at least 8 characters.");
        }

        var existingAdmin = await context.Users
            .AnyAsync(user => user.Role == "Admin");

        if (existingAdmin)
        {
            return;
        }

        var normalizedEmail = adminEmail.Trim().ToLowerInvariant();

        var existingUser = await context.Users
            .AnyAsync(user => user.Email.ToLower() == normalizedEmail);

        if (existingUser)
        {
            throw new InvalidOperationException(
                "The Admin seed email already belongs to an existing user.");
        }

        var admin = new User
        {
            Name = adminName.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword),
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Users.AddAsync(admin);
        await context.SaveChangesAsync();
    }
}
