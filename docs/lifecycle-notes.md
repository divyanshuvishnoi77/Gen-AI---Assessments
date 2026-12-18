# Lifecycle notes — SME ERP (trimmed core)

Evaluator-facing summary of scope, architecture, delivery order, testing, and known gaps.

## Trimmed core vs stretch

| Trimmed core (delivered on `dev`) | Stretch / deferred |
|-----------------------------------|---------------------|
| Clean Architecture scaffold, EF migrations, seed | Separate `Company` + key/value `CompanySetting` entities |
| Auth (login/logout, dev register, seeded users) | Production registration workflows |
| Tenant `CompanyId` + query filters | Multi-company settings UI / per-tenant settings rows |
| Products & customers CRUD + search in catalog | Barcode scanning, inventory movements |
| Quotations create/list/detail + calculator | Quotation edit/delete, approval workflow |
| QuestPDF quotation export (settings branding) | Invoice module, email delivery |
| Settings UI (admin save, staff read-only) | Full audit trail on settings changes |
| Global search (2+ chars, grouped) | Live AJAX autocomplete |
| Dashboard (4 DB-backed KPIs) | Charts, trends, exports |
| Mandatory unit tests + `test-results.md` | Integration test suite, CI on SQL Server |

## Architecture decisions

- **Clean Architecture:** `Domain` → `Application` (contracts, pure logic) → `Infrastructure` (EF, Identity, PDF) → `Web` (MVC, no business rules in views).
- **Tenant isolation:** `ApplicationUser.CompanyId` + claim; EF global query filters on tenant entities; services use `ICurrentUserService`.
- **Company profile:** Singleton `CompanySettings` row (`Id` = demo company `1`), not a normalized `Company` table — acceptable for assessment demo, documented limitation.
- **Quotation KPIs:** No `CreatedAtUtc` on `Quotation`; dashboard “today” / “this month” use **`QuotationDateUtc`** (README + dashboard captions).
- **Application → persistence:** `IApplicationDbContext` exposes `DbSet<>` (pragmatic deviation); future refactor could hide EF behind repositories.
- **PDF:** QuestPDF **2024.10.0**, `LicenseType.Community`; branding only from `CompanySettings`.

## Lifecycle phases (order)

1. Scaffold + README + database setup notes  
2. Auth + dashboard shell  
3. Tenant foundation (claims, filters)  
4. Catalog (products, customers)  
5. Quotations (calculator, services, UI)  
6. Quotation PDF (QuestPDF)  
7. Settings UI + Pan/footer/tagline migration  
8. Global search + dashboard KPIs  
9. **Tests/docs** (mandatory calculator + settings/PDF context tests, `test-results.md`, this file)

## Testing approach

- xUnit in `tests/SmeErp.Application.Tests`.
- Pure logic: `QuotationCalculator`, `SearchQueryRules`, `DashboardKpiPeriods`, `CompanySettingsDefaults` / validator / normaliser.
- PDF smoke: byte generation without database (`QuotationPdfBuilder`).
- See repo-root **`test-results.md`** for last run counts and mandatory test names.

## Challenges and resolutions

| Challenge | Resolution |
|-----------|------------|
| LocalDB not available on Linux agent | Document Windows `sqllocaldb` steps; `dotnet build`/`test` without DB; `dotnet ef database update` on developer machine |
| EF tools not installed on clean VM | `dotnet tool install --global dotnet-ef` when needed |
| Build file locks while app running | Stop `dotnet run` before rebuild |
| QuestPDF licensing API version | Pin 2024.10.0 + `LicenseType.Community` |
| Quotation KPI vs created timestamp | Use `QuotationDateUtc` until migration adds `CreatedAtUtc` |

## Reflection

- **ServiceResult** and thin controllers kept validation and tenant rules testable.
- **Settings-driven branding** (CSS variable + PDF) gives a clear “signature” flow for evaluators.
- **Singleton settings** simplified demo but should be split when multi-tenant production is required.

## Known limitations

- No integration tests against SQL Server in CI.
- Search: `LIKE` contains, 10 results per group, no full-text index.
- Staff cannot edit settings; no granular permissions beyond Administrator/Staff roles.
- `main` may lag `dev`; promotion to `main` is a separate submission step.

## Suggested next steps (stretch)

- Add `Quotation.CreatedAtUtc` migration and align KPI semantics.
- Repository pattern over `IApplicationDbContext`.
- Integration tests with Testcontainers SQL Server.
- Quotation edit/delete and status workflow.