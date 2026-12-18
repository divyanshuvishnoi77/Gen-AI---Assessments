# SME ERP — Inventory Management (Assessment)

Trimmed **Core** implementation of a small-business ERP focused on products, customers, quotations, and company settings. Built with **Clean Architecture** on **ASP.NET Core 6**, **EF Core 6**, and **SQL Server** (LocalDB).

## Repository structure

| Path | Purpose |
|------|---------|
| `src/SmeErp.Domain` | Entities and domain enums |
| `src/SmeErp.Application` | Application contracts, `ServiceResult<T>`, pure calculators |
| `src/SmeErp.Infrastructure` | EF Core, Identity, migrations, seed, PDF |
| `src/SmeErp.Shared` | Shared constants |
| `src/SmeErp.Web` | Razor MVC + Identity UI |
| `tests/SmeErp.Application.Tests` | xUnit unit tests |
| `database/setup-notes.md` | Database setup and migrations |
| `docs/lifecycle-notes.md` | Requirements, phases, decisions, limitations |
| `test-results.md` | Latest `dotnet test` summary (mandatory tests named) |

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) (install **side-by-side** with .NET 8 if you already have it — this solution targets **net6.0** only)
- SQL Server **LocalDB** (Visual Studio on Windows) or SQL Server Express / Docker
- Windows: **sqllocaldb** for local database (see below)

## Quick start (clean machine)

1. Clone and restore:

   ```bash
   git clone https://github.com/divyanshuvishnoi77/Gen-AI---Assessments.git
   cd Gen-AI---Assessments
   dotnet restore
   ```

2. **LocalDB (Windows)** — create/start instance if needed:

   ```cmd
   sqllocaldb create MSSQLLocalDB
   sqllocaldb start MSSQLLocalDB
   ```

3. Connection string in `src/SmeErp.Web/appsettings.json` (default):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SmeErp_Dev;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

4. **User Secrets** — seed passwords (never commit a real password):

   ```bash
   cd src/SmeErp.Web
   dotnet user-secrets set "Seed:UserPassword" "<choose-a-strong-dev-password>"
   ```

   Use a password that meets policy: 8+ chars, upper, lower, digit. Sign in with the **same** value.

5. Apply migrations and run:

   ```bash
   dotnet ef database update --project src/SmeErp.Infrastructure --startup-project src/SmeErp.Web
   dotnet run --project src/SmeErp.Web
   ```

   Development startup also runs migrations + catalog seed when the database is empty.

6. Sign in:

   | Email | Role |
   |-------|------|
   | `admin@smecorp.local` | Administrator |
   | `staff@smecorp.local` | Staff |

7. **Verify tests** (no database required):

   ```bash
   dotnet test
   ```

   See **`test-results.md`** for the latest pass count and mandatory test names.

## Feature walkthrough (trimmed core)

| Feature | URL / action |
|---------|----------------|
| Login | `/Identity/Account/Login` |
| Dashboard (4 KPIs) | `/Dashboard` |
| Products | `/Products` |
| Customers | `/Customers` |
| Quotations + PDF | `/Quotations`, `/Quotations/DownloadPdf/{id}` |
| Settings | `/Settings` — **admin:** change address + **primary colour** → Save → reload (navbar/buttons) → download quotation PDF (branding updated) |
| Global search | Navbar or `/Search?q=` (min **2** characters) |

**Settings → PDF acceptance:** As **admin**, open Settings, set a new `PrimaryColorHex` (e.g. `#AA5500`) and address line → Save → reload → confirm navbar accent changed → open any quotation **Download PDF** and confirm new colour/address (and PAN/footer/GSTIN if set).

Data is scoped to the signed-in user's `CompanyId` (EF global query filters + services).

## Catalog

| Area | URLs |
|------|------|
| Products list / search | `/Products` — filter by name, SKU, or barcode |
| Product create / edit | `/Products/Create`, `/Products/Edit/{id}` |
| Customers list | `/Customers` |
| Customer create / edit | `/Customers/Create`, `/Customers/Edit/{id}` |

## Quotations

| URL | Purpose |
|-----|---------|
| `/Quotations` | List |
| `/Quotations/Create` | Create with customer + line items |
| `/Quotations/Details/{id}` | Detail view |
| `/Quotations/DownloadPdf/{id}` | Branded PDF (`application/pdf`) |

**PDF (QuestPDF 2024.10.0):** `QuestPDF.Settings.License = LicenseType.Community` in `QuotationPdfService`. Branding from `CompanySettings` — company name, tagline, address, GSTIN, PAN, phone, email, terms, footer text, `PrimaryColorHex` (no hardcoded company data in the PDF layer).

**Numbering:** `QTN-{yyyy}-{0000}` per company per year.

**Calculation** (`QuotationCalculator`): discount on line gross, GST on taxable amount, 2dp `AwayFromZero`. Header `Subtotal` = sum of line **taxable** amounts (not pre-discount gross). Mandatory tests: `QuotationCalculation_*` in `test-results.md`.

## Global search

Navbar or **`/Search?q=`** — minimum **2** characters (client + server). Up to 10 hits per group (products, customers, quotations) with match counts.

## Dashboard

**`/Dashboard`** — four KPIs for current company: total products; **active** customers (`IsActive`); quotations **today**; quotation **value this month** (sum of `TotalAmount`). Uses **`QuotationDateUtc`** in **UTC** (no `CreatedAtUtc` on quotations yet).

## Company settings

**`/Settings`** — any signed-in user can view; **Administrator** only can save. Staff sees read-only fields.

## Authentication

| Page | URL |
|------|-----|
| Login | `/Identity/Account/Login` |
| Register | `/Identity/Account/Register` (Development only) |

Fallback policy requires authentication; Home and Identity pages are `[AllowAnonymous]`. Tenant claim: sign out/in after tenant migrations.

## Branch workflow

- `main` — stable submission line  
- `dev` — integration branch (active development)  
- `feature/*` — short-lived slices merged into `dev`

## Trimmed-core status checklist

- [x] Login / logout / Register (dev) + seeded users  
- [x] Products & customers catalog  
- [x] Quotations create / list / detail + PDF export  
- [x] Settings (profile, GSTIN/PAN, terms/footer, colour → UI + PDF)  
- [x] Global search (2+ characters)  
- [x] Dashboard (4 live KPI cards)  
- [x] Two mandatory unit test areas (`QuotationCalculation_*`, `SettingsDefaults_PdfContext_*`) + `test-results.md`  

## License

Assessment submission — see course instructions.