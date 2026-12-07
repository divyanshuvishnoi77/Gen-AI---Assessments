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

## Multi-tenant query filters

`SmeErpDbContext` applies **global query filters** on `Product`, `Customer`, `Quotation`, and `QuotationLine` scoped to the signed-in user's `company_id` claim (from `ApplicationUser.CompanyId`).

- When **no** company is resolved (`ICurrentUserService.CompanyId` is null), filters are **disabled** so design-time tools and startup seeding can see all rows. `DatabaseInitializer` still uses `IgnoreQueryFilters()` when checking seed state.
- Design-time migrations use `SmeErpDbContextFactory` with `DesignTimeCurrentUserService` (no tenant).
- After deploying this migration, users should **sign out and sign in again** so `company_id` claims are refreshed on the cookie.

## Schema overview

| Table | Notes |
|-------|--------|
| `Products` | SKU unique, unit price, quantity on hand |
| `Customers` | Billing/contact fields |
| `Quotations` / `QuotationLines` | Header + line items (workflow in upcoming milestones) |
| `CompanySettings` | Singleton company profile, terms, primary color, default tax % |
| ASP.NET Identity tables | `ApplicationUser` extends `IdentityUser` with `DisplayName` |

## Troubleshooting

### "Connection refused: getsockopt" or "Communications link failure"

These messages usually mean the **client is talking to the wrong database engine or port**, not that the app is broken.

- This project uses **SQL Server** (EF Core 6 + LocalDB). It does **not** use MySQL, MariaDB, or PostgreSQL.
- Connecting with a **MySQL** driver (common default port **3306**), wrong host, or a generic "SME ERP" data source without SQL Server will produce connection refused / communications link failures.
- Use a **SQL Server** client (SSMS, Azure Data Studio with SQL Server, or `sqlcmd`). Do not point MySQL Workbench or a MySQL JDBC/ODBC driver at this app.

### Verify LocalDB (Windows)

From **Developer PowerShell** or **cmd**:

```text
sqllocaldb info
sqllocaldb start MSSQLLocalDB
sqllocaldb info MSSQLLocalDB
```

Install LocalDB via the [SQL Server Express LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) workload (Visual Studio **ASP.NET and web development** workload includes it).

### SSMS / Azure Data Studio

After you create the database with EF (see below):

| Setting | Value |
|--------|--------|
| Server | `(localdb)\MSSQLLocalDB` |
| Authentication | Windows |
| Database | `SmeErp_Dev` |

`appsettings.json` uses `(localdb)\mssqllocaldb`; that is the same LocalDB instance (name is case-insensitive).

### Recommended path (no external DB tool required)

1. Set `Seed:UserPassword` via User Secrets (see root `README.md`).
2. From the repo root:

   ```bash
   dotnet ef database update --project src/SmeErp.Infrastructure --startup-project src/SmeErp.Web
   dotnet run --project src/SmeErp.Web
   ```

3. In **Development**, startup also runs migrations and seed via `DatabaseInitializer` — step 2 is enough if LocalDB is running.

### Optional: Docker SQL Server instead of LocalDB

Override `ConnectionStrings:DefaultConnection` (User Secrets or `appsettings.Development.json`):

```json
"Server=localhost,1433;Database=SmeErp_Dev;User Id=sa;Password=YOUR_SA_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Run a container (example):

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YOUR_SA_PASSWORD" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

Then run `dotnet ef database update` with the updated connection string. Never commit real passwords.

## Linux / CI

This agent environment generated migrations without applying them to a live SQL Server instance. Use Docker SQL Server or a remote instance by changing `DefaultConnection` before `database update`.