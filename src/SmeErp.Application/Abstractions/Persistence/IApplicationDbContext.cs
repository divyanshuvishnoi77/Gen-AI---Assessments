using Microsoft.EntityFrameworkCore;
using SmeErp.Domain.Entities;

namespace SmeErp.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Quotation> Quotations { get; }
    DbSet<QuotationLine> QuotationLines { get; }
    DbSet<CompanySettings> CompanySettings { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}