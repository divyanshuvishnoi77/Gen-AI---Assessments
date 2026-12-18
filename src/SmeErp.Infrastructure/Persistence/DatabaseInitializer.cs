using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmeErp.Domain.Entities;
using SmeErp.Infrastructure.Identity;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var scoped = scope.ServiceProvider;
        var logger = scoped.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
        var configuration = scoped.GetRequiredService<IConfiguration>();
        var context = scoped.GetRequiredService<SmeErpDbContext>();

        await context.Database.MigrateAsync(cancellationToken);

        await SeedIdentityAsync(scoped, configuration, logger, cancellationToken);
        await SeedCatalogAsync(context, logger, cancellationToken);
    }

    private static async Task SeedIdentityAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in new[] { SeedConstants.AdminRole, SeedConstants.StaffRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var seedPassword = configuration["Seed:UserPassword"];
        if (string.IsNullOrWhiteSpace(seedPassword))
        {
            logger.LogWarning(
                "Seed:UserPassword is not configured. Skipping default user seed. " +
                "Set via User Secrets (see README) then restart.");
            return;
        }

        await EnsureUserAsync(
            userManager,
            SeedConstants.AdminEmail,
            seedPassword,
            "System Administrator",
            SeedConstants.AdminRole,
            cancellationToken);
        await EnsureUserAsync(
            userManager,
            SeedConstants.StaffEmail,
            seedPassword,
            "Sales Staff",
            SeedConstants.StaffRole,
            cancellationToken);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string displayName,
        string role,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName,
            CompanyId = SeedConstants.CompanySettingsId,
        };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to seed user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(user, role);
        _ = cancellationToken;
    }

    private static async Task SeedCatalogAsync(
        SmeErpDbContext context,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        if (await context.Products.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        logger.LogInformation("Seeding sample products and customers.");

        var companyId = SeedConstants.CompanySettingsId;
        var now = DateTime.UtcNow;
        var products = new[]
        {
            new Product
            {
                CompanyId = companyId,
                Sku = "SKU-1001",
                Barcode = "8901001001001",
                Name = "Industrial Bolt M12",
                UnitPrice = 12.50m,
                QuantityOnHand = 500,
                GstPercent = 18m,
                CreatedAtUtc = now,
            },
            new Product
            {
                CompanyId = companyId,
                Sku = "SKU-1002",
                Barcode = "8901001001002",
                Name = "Steel Plate 2mm",
                UnitPrice = 89.00m,
                QuantityOnHand = 120,
                GstPercent = 18m,
                CreatedAtUtc = now,
            },
            new Product
            {
                CompanyId = companyId,
                Sku = "SKU-1003",
                Barcode = "8901001001003",
                Name = "Hydraulic Pump 5HP",
                UnitPrice = 14500.00m,
                QuantityOnHand = 8,
                GstPercent = 18m,
                CreatedAtUtc = now,
            },
        };
        context.Products.AddRange(products);

        context.Customers.AddRange(
            new Customer
            {
                CompanyId = companyId,
                Name = "Acme Manufacturing",
                Email = "procurement@acme.example",
                Phone = "+91-98-7654-3210",
                BillingAddress = "Plot 7, MIDC, Pune",
                Gstin = "27AACCA1234A1Z1",
                CreatedAtUtc = now,
            },
            new Customer
            {
                CompanyId = companyId,
                Name = "Bright Retailers",
                Email = "orders@bright.example",
                Phone = "+91-99-1122-3344",
                BillingAddress = "MG Road, Bengaluru",
                CreatedAtUtc = now,
            });

        await context.SaveChangesAsync(cancellationToken);
    }
}