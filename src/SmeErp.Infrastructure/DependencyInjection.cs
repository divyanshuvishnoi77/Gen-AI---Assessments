using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Application.Catalog.Customers;
using SmeErp.Application.Dashboard;
using SmeErp.Application.Search;
using SmeErp.Application.Catalog.Products;
using SmeErp.Application.Quotations;
using SmeErp.Application.Settings;
using SmeErp.Infrastructure.Catalog;
using SmeErp.Infrastructure.Dashboard;
using SmeErp.Infrastructure.Search;
using SmeErp.Infrastructure.Pdf;
using SmeErp.Infrastructure.Quotations;
using SmeErp.Infrastructure.Settings;
using SmeErp.Infrastructure.Identity;
using SmeErp.Infrastructure.Persistence;

namespace SmeErp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IQuotationService, QuotationService>();
        services.AddScoped<IQuotationPdfService, QuotationPdfService>();
        services.AddScoped<ICompanySettingsService, CompanySettingsService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddDbContext<SmeErpDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SmeErpDbContext>());

        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
            })
            .AddEntityFrameworkStores<SmeErpDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ApplicationUserClaimsPrincipalFactory>();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Identity/Account/Login";
            options.LogoutPath = "/Identity/Account/Logout";
            options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        });

        return services;
    }
}