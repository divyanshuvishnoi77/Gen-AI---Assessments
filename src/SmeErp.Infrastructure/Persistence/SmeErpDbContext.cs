using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Identity;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Domain.Entities;
using SmeErp.Infrastructure.Identity;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Persistence;

public class SmeErpDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUser;

    public SmeErpDbContext(
        DbContextOptions<SmeErpDbContext> options,
        ICurrentUserService currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<QuotationLine> QuotationLines => Set<QuotationLine>();
    public DbSet<CompanySettings> CompanySettings => Set<CompanySettings>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>(entity =>
        {
            entity.HasIndex(p => new { p.CompanyId, p.Sku }).IsUnique();
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2);
            entity.Property(p => p.Name).HasMaxLength(200);
            entity.Property(p => p.Sku).HasMaxLength(50);
            entity.Property(p => p.Barcode).HasMaxLength(64);
            entity.Property(p => p.GstPercent).HasPrecision(5, 2);
            entity.HasIndex(p => new { p.CompanyId, p.Barcode })
                .IsUnique()
                .HasFilter("[Barcode] IS NOT NULL");
            entity.HasQueryFilter(p => !_currentUser.CompanyId.HasValue || p.CompanyId == _currentUser.CompanyId);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(200);
            entity.Property(c => c.Email).HasMaxLength(256);
            entity.HasQueryFilter(c => !_currentUser.CompanyId.HasValue || c.CompanyId == _currentUser.CompanyId);
        });

        builder.Entity<Quotation>(entity =>
        {
            entity.HasIndex(q => new { q.CompanyId, q.QuotationNumber }).IsUnique();
            entity.Property(q => q.QuotationNumber).HasMaxLength(32);
            entity.Property(q => q.Subtotal).HasPrecision(18, 2);
            entity.Property(q => q.DiscountAmount).HasPrecision(18, 2);
            entity.Property(q => q.TaxAmount).HasPrecision(18, 2);
            entity.Property(q => q.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(q => q.Customer)
                .WithMany()
                .HasForeignKey(q => q.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(q => !_currentUser.CompanyId.HasValue || q.CompanyId == _currentUser.CompanyId);
        });

        builder.Entity<QuotationLine>(entity =>
        {
            entity.Property(l => l.UnitPrice).HasPrecision(18, 2);
            entity.Property(l => l.DiscountPercent).HasPrecision(5, 2);
            entity.Property(l => l.GstPercent).HasPrecision(5, 2);
            entity.Property(l => l.TaxAmount).HasPrecision(18, 2);
            entity.Property(l => l.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(l => l.Quotation)
                .WithMany(q => q.Lines)
                .HasForeignKey(l => l.QuotationId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(l => l.Product)
                .WithMany()
                .HasForeignKey(l => l.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(l =>
                !_currentUser.CompanyId.HasValue || l.Quotation.CompanyId == _currentUser.CompanyId);
        });

        builder.Entity<CompanySettings>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.CompanyName).HasMaxLength(200);
            entity.Property(s => s.Tagline).HasMaxLength(200);
            entity.Property(s => s.Gstin).HasMaxLength(15);
            entity.Property(s => s.Pan).HasMaxLength(10);
            entity.Property(s => s.FooterText).HasMaxLength(2000);
            entity.Property(s => s.Website).HasMaxLength(500);
            entity.Property(s => s.PrimaryColorHex).HasMaxLength(7);
            entity.Property(s => s.DefaultTaxPercent).HasPrecision(5, 2);
            entity.HasData(new CompanySettings
            {
                Id = SeedConstants.CompanySettingsId,
                CompanyName = "SME Corp Pvt Ltd",
                Tagline = "Inventory & quotations for growing SMEs",
                AddressLine1 = "42 Industrial Estate",
                City = "Bengaluru",
                State = "Karnataka",
                PostalCode = "560001",
                Country = "India",
                Gstin = "29ABCDE1234F1Z5",
                Pan = null,
                Phone = "+91-80-1234-5678",
                Email = "sales@smecorp.local",
                Website = "https://www.smecorp.local",
                DefaultQuotationTerms =
                    "Prices valid for 15 days. Payment due within 30 days of acceptance.",
                FooterText = "Thank you for your business.",
                PrimaryColorHex = "#0D6EFD",
                DefaultTaxPercent = 18m,
            });
        });
    }
}