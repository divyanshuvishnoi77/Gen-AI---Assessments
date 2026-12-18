# SME ERP — Inventory Management (Assessment)

Trimmed **Core** implementation of a small-business ERP focused on products, customers, quotations, and company settings. Built with **Clean Architecture** on **ASP.NET Core 6**, **EF Core 6**, and **SQL Server** (LocalDB).

## Repository structure

| Path | Purpose |
|------|---------|
| `src/SmeErp.Domain` | Entities and domain enums |
| `src/SmeErp.Application` | Application contracts, `ServiceResult<T>` |
| `src/SmeErp.Infrastructure` | EF Core, Identity, migrations, seed |
| `src/SmeErp.Shared` | Shared constants |
| `src/SmeErp.Web` | Razor MVC + Identity UI |
| `tests/SmeErp.Application.Tests` | xUnit tests (expanded in later milestones) |
| `database/setup-notes.md` | Database setup and migrations |

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- SQL Server **LocalDB** (included with Visual Studio on Windows) or SQL Server Express / Docker

## Quick start

1. Clone and restore:

   ```bash
   git clone https://github.com/divyanshuvishnoi77/Gen-AI---Assessments.git
   cd Gen-AI---Assessments
   dotnet restore
   ```

2. Configure the connection string in `src/SmeErp.Web/appsettings.json` (default uses LocalDB):

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SmeErp_Dev;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **User Secrets** (recommended for seed passwords — never commit real passwords):

   ```bash
   cd src/SmeErp.Web
   dotnet user-secrets set "Seed:UserPassword" "<your-dev-password>"
   ```

   Optional override for the same key in `appsettings.Development.json` (gitignored patterns apply to local overrides).

4. Apply migrations and run (Development applies migrations and seed on startup):

   ```bash
   dotnet ef database update --project src/SmeErp.Infrastructure --startup-project src/SmeErp.Web
   dotnet run --project src/SmeErp.Web
   ```

5. Sign in with seeded users (after `Seed:UserPassword` is set):

   | Email | Role |
   |-------|------|
   | `admin@smecorp.local` | Administrator |
   | `staff@smecorp.local` | Staff |

   Use the same value for `Seed:UserPassword` as the password when signing in (password policy: 8+ chars, upper, lower, digit).

## Catalog

| Area | URLs |
|------|------|
| Products list / search | `/Products` — filter by name, SKU, or barcode |
| Product create / edit | `/Products/Create`, `/Products/Edit/{id}` |
| Customers list | `/Customers` |
| Customer create / edit | `/Customers/Create`, `/Customers/Edit/{id}` |

**Product field mapping (spec → model):**

| Spec | Domain field |
|------|----------------|
| Stock / current quantity | `Product.QuantityOnHand` |
| GST % on product | `Product.GstPercent` (default 18 for seeded rows) |
| Barcode | `Product.Barcode` (optional, unique per company when set) |

Data is scoped to the signed-in user's `CompanyId` (EF global query filters + service layer).

## Quotations

| URL | Purpose |
|-----|---------|
| `/Quotations` | List |
| `/Quotations/Create` | Create with customer + line items |
| `/Quotations/Details/{id}` | Detail view |
| `/Quotations/DownloadPdf/{id}` | Branded PDF download (`application/pdf`) |

**PDF export (QuestPDF):** Implemented in `Infrastructure/Pdf/` via `IQuotationPdfService`. Package **[QuestPDF 2024.10.0](https://www.nuget.org/packages/QuestPDF/)** targets `net6.0`. The library requires a license flag for non-production use: `QuestPDF.Settings.License = LicenseType.Community` is set in `QuotationPdfService` (Community tier per [QuestPDF licensing](https://www.questpdf.com/license.html) for organizations under the revenue threshold).

Branding is loaded from the signed-in tenant’s `CompanySettings` row (`ICurrentUserService.CompanyId`) — no hardcoded company name or colors in the PDF layer:

| Setting field | PDF usage |
|---------------|-----------|
| `CompanyName` | Header band, “From” block, page footer |
| `AddressLine1`, `AddressLine2`, `City`, `State`, `PostalCode`, `Country` | Company address |
| `Gstin`, `Phone`, `Email` | Company tax / contact |
| `DefaultQuotationTerms` | Terms & conditions section |
| `PrimaryColorHex` | Header band, table header row, totals box border (invalid/missing hex → Bootstrap-style blue fallback) |

Customer billing (`Customer.BillingAddress`, `Customer.Gstin`) appears in the “Bill to” block. Company tagline, PAN, and separate invoice footer text are not on `CompanySettings` yet and are omitted until the Settings slice adds them.

**Numbering:** `QTN-{yyyy}-{0000}` sequential per company and calendar year (e.g. `QTN-2026-0001`).

**Field mapping (legacy → current):**

| Spec | Entity |
|------|--------|
| `QuotationDate` | `Quotation.QuotationDateUtc` |
| `SubTotal` | `Quotation.Subtotal` |
| `TotalAmount` | `Quotation.TotalAmount` (was `Total`) |
| Line `TotalAmount` | `QuotationLine.TotalAmount` (was `LineTotal`) |
| Header `TaxPercent` | removed — tax is sum of line taxes |

## Global search

Authenticated users can search from the **navbar** or **`/Search?q=`** (GET). Queries must be **at least 2 characters** after trimming (enforced in the browser and on the server). Results are grouped (**products**, **customers**, **quotations**) with up to **10 matches per group** and total counts per group. Tenant data is scoped via existing `CompanyId` query filters.

## Dashboard

**`/Dashboard`** shows four KPI cards for the signed-in company:

| Card | Definition |
|------|------------|
| Total products | Count of all products |
| Active customers | Count where `Customer.IsActive` is true |
| Quotations today | Quotations whose **`QuotationDateUtc`** falls on the current **UTC** calendar day |
| Quotation value this month | Sum of `TotalAmount` for quotations with **`QuotationDateUtc`** in the current **UTC** month |

> **Note:** `Quotation` has no `CreatedAtUtc` column yet; today/month KPIs use **`QuotationDateUtc`** until a future migration adds a created timestamp.

## Company settings

| URL | Purpose |
|-----|---------|
| `/Settings` | Company profile, tax ids, terms, brand color |

**Access:** Any signed-in user can open **Settings**. Only the **Administrator** role can save changes (`admin@smecorp.local` after seed). **Staff** sees the same form **read-only** (fields disabled; POST is denied).

**Fields:** Company name, tagline, address, GSTIN, PAN, phone, email, website, default quotation terms, PDF footer text, and `PrimaryColorHex`. Validation runs in `CompanySettingsValidator` (service layer); errors are shown on the form.

**Branding:** `PrimaryColorHex` is exposed as CSS variable `--primary-color` via the `CompanyBranding` view component in `_Layout` (navbar, `.btn-primary`, `.text-accent`). Quotation PDFs use the same settings row (GSTIN, PAN, address, terms, footer, accent color).

**Acceptance check (admin):** Sign in → **Settings** → change address and primary color → **Save** → reload any page (navbar/buttons match new color) → open a quotation **PDF** (address, color, PAN/footer if set).

**Database:** Apply migration `AddCompanySettingsPanAndFooter` after pulling `dev`:

```bash
dotnet ef database update --project src/SmeErp.Infrastructure --startup-project src/SmeErp.Web
```

**Calculation** (`Application/Quotations/QuotationCalculator.cs`): per line — gross = qty × unit price; discount = gross × discount%; taxable = gross − discount; tax = taxable × GST%; line total = taxable + tax. Header — discount = Σ line discounts; subtotal = Σ taxable; tax = Σ line tax; total = subtotal + tax. Amounts rounded to **2 decimal places**, `MidpointRounding.AwayFromZero`. Create page JS preview uses the same rules.

## Authentication

| Page | URL |
|------|-----|
| Login | `/Identity/Account/Login` |
| Register | `/Identity/Account/Register` (Development only) |
| Dashboard (signed-in) | `/Dashboard` |

- **Login / logout:** Branded Razor Pages integrated with the site layout; successful login redirects to **Dashboard**.
- **Seeded users:** Created on startup when `Seed:UserPassword` is configured (see step 3 above).
- **Register:** `Auth:AllowRegistration` is `true` in Development (`appsettings.Development.json`) and `false` in base `appsettings.json` for production-style configs. New accounts receive the **Staff** role automatically in Development.
- **Authorization:** Fallback policy requires an authenticated user; **`[AllowAnonymous]`** on **Home** and Identity account pages (Login/Register). **Dashboard** and future business modules require sign-in.
- **Tenant foundation:** Users and catalog entities carry **`CompanyId`** (demo company `1`). `ICurrentUserService` exposes user id, email, display name, company, and roles. EF **query filters** scope tenant data when `company_id` is on the auth cookie (sign in again after migrating).

## Branch workflow (assessment rubric)

- `main` — stable submission line
- `dev` — integration branch
- `feature/*` — short-lived feature work merged into `dev`, then promoted to `main`

Active agent branch: `cursor/c1-sme-erp`.

## Status (session 1)

- [x] Solution scaffold (Clean Architecture)
- [x] Domain entities (products, customers, quotations, settings)
- [x] EF Core migration + seed data (catalog + default company settings)
- [x] ASP.NET Identity wiring (users seeded when `Seed:UserPassword` is configured)
- [x] Login / logout / Register (dev) + Dashboard placeholder
- [x] Products / customers catalog (list, search, create/edit)
- [x] Quotations create / list / detail
- [x] Quotation PDF export (QuestPDF, settings-driven branding)
- [x] Settings UI (company profile, GSTIN/PAN, terms/footer, brand color → UI + PDF)
- [x] Global search (2+ chars, grouped results) + dashboard KPIs
- [ ] Two xUnit tests + `test-results.md`

## License

Assessment submission — see course instructions.