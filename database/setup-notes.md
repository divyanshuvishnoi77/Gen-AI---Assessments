# Database setup — SME ERP

## Provider

- **EF Core 6** with **SQL Server**
- Default connection: LocalDB `(localdb)\mssqllocaldb`, database `SmeErp_Dev`

## Migrations

Migrations live in `src/SmeErp.Infrastructure/Persistence/Migrations/`.

Create or update the database from the repository root:

```bash
dotnet ef database update \
  --project src/SmeErp.Infrastructure/SmeErp.Infrastructure.csproj \
  --startup-project src/SmeErp.Web/SmeErp.Web.csproj
```

Add a new migration after model changes:

```bash
dotnet ef migrations add <MigrationName> \
  --project src/SmeErp.Infrastructure/SmeErp.Infrastructure.csproj \
  --startup-project src/SmeErp.Web/SmeErp.Web.csproj \
  --output-dir Persistence/Migrations
```

Design-time factory: `SmeErpDbContextFactory` (LocalDB connection for `dotnet ef`).

## Seed data

On **Development** startup, `DatabaseInitializer`:

1. Applies pending migrations
2. Creates roles **Administrator** and **Staff**
3. Seeds users when configuration key `Seed:UserPassword` is non-empty (set via User Secrets — see README)
4. Seeds sample **products** and **customers** if tables are empty
5. Seeds default **CompanySettings** row (`Id = 1`) via EF `HasData` in the initial migration

## Schema overview

| Table | Notes |
|-------|--------|
| `Products` | SKU unique, unit price, quantity on hand |
| `Customers` | Billing/contact fields |
| `Quotations` / `QuotationLines` | Header + line items (workflow in upcoming milestones) |
| `CompanySettings` | Singleton company profile, terms, primary color, default tax % |
| ASP.NET Identity tables | `ApplicationUser` extends `IdentityUser` with `DisplayName` |

## Linux / CI

This agent environment generated migrations without applying them to a live SQL Server instance. Use Docker SQL Server or a remote instance by changing `DefaultConnection` before `database update`.