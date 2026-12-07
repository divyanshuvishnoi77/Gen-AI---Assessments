using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmeErp.Application.Abstractions.Persistence;
using SmeErp.Domain.Entities;
using SmeErp.Infrastructure.Identity;
using SmeErp.Shared.Constants;

namespace SmeErp.Infrastructure.Persistence;

public class SmeErpDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public SmeErpDbContext(DbContextOptions<SmeErpDbContext> options)
        : base(options)
    {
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
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2);
            entity.Property(p => p.Name).HasMaxLength(200);
            entity.Property(p => p.Sku).HasMaxLength(50);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(200);
            entity.Property(c => c.Email).HasMaxLength(256);
        });

        builder.Entity<Quotation>(entity =>
        {
            entity.HasIndex(q => q.QuotationNumber).IsUnique();
            entity.Property(q => q.QuotationNumber).HasMaxLength(32);
            entity.Property(q => q.Subtotal).HasPrecision(18, 2);
            entity.Property(q => q.TaxPercent).HasPrecision(5, 2);
            entity.Property(q => q.TaxAmount).HasPrecision(18, 2);
            entity.Property(q => q.Total).HasPrecision(18, 2);
            entity.HasOne(q => q.Customer)
                .WithMany()
                .HasForeignKey(q => q.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<QuotationLine>(entity =>
        {
            entity.Property(l => l.UnitPrice).HasPrecision(18, 2);
            entity.Property(l => l.LineTotal).HasPrecision(18, 2);
            entity.HasOne(l => l.Quotation)
                .WithMany(q => q.Lines)
                .HasForeignKey(l => l.QuotationId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(l => l.Product)
                .WithMany()
                .HasForeignKey(l => l.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CompanySettings>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.CompanyName).HasMaxLength(200);
            entity.Property(s => s.PrimaryColorHex).HasMaxLength(7);
            entity.Property(s => s.DefaultTaxPercent).HasPrecision(5, 2);
            entity.HasData(new CompanySettings
            {
                Id = SeedConstants.CompanySettingsId,
                CompanyName = "SME Corp Pvt Ltd",
                AddressLine1 = "42 Industrial Estate",
                City = "Bengaluru",
                State = "Karnataka",
                PostalCode = "560001",
                Country = "India",
                Gstin = "29ABCDE1234F1Z5",
                Phone = "+91-80-1234-5678",
                Email = "sales@smecorp.local",
                DefaultQuotationTerms =
                    "Prices valid for 15 days. Payment due within 30 days of acceptance.",
                PrimaryColorHex = "#0d6efd",
                DefaultTaxPercent = 18m,
            });
        });
    }
}