using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pharmacy.Infrastructure.Identity;

namespace Pharmacy.Infrastructure.Data;

public static class DbInitializer
{
    private static readonly string[] RequiredRoles = ["Admin", "User", "PharmacyOwner"];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILogger<PharmacyDbContext>>();

        await SeedRoles(sp, logger);
        await SeedDefaultAdmin(sp, logger);
    }

    private static async Task SeedRoles(IServiceProvider sp, ILogger logger)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var role in RequiredRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid> { Name = role });
                logger.LogInformation("Seeded role: {Role}", role);
            }
        }
    }

    private static async Task SeedDefaultAdmin(IServiceProvider sp, ILogger logger)
    {
        var config = sp.GetRequiredService<IConfiguration>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        var email = config["DefaultAdmin:Email"];
        var password = config["DefaultAdmin:Password"];
        var fullName = config["DefaultAdmin:FullName"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("DefaultAdmin config missing — skipping admin seed");
            return;
        }

        var existingAdmin = await userManager.FindByEmailAsync(email);
        if (existingAdmin is not null)
        {
            if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
            {
                await userManager.AddToRoleAsync(existingAdmin, "Admin");
                logger.LogInformation("Existing user {Email} promoted to Admin", email);
            }
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            logger.LogError("Failed to seed admin user: {Errors}", errors);
            return;
        }

        await userManager.AddToRoleAsync(admin, "Admin");
        logger.LogInformation("Default admin seeded: {Email}", email);
    }
}
