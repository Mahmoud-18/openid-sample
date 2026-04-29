using Fabritec.AuthServer.Models;
using Fabritec.AuthServer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Fabritec.AuthServer.Data;

public sealed class ApplicationDbInitializer(IServiceProvider services, ILogger<ApplicationDbInitializer> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            // Trial convenience: when no EF migration exists yet, create the schema.
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }

        await SeedIdentityAsync(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<OpenIddictSeeder>().SeedAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task SeedIdentityAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        const string email = "admin@fabritec.local";
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "Mahmoud",
                LastName = "Hanafy"
            };

            var result = await userManager.CreateAsync(user, "P@ssw0rd123!");
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not seed test user: {errors}");
            }

            logger.LogInformation("Seeded trial user {Email}.", email);
        }

        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}
