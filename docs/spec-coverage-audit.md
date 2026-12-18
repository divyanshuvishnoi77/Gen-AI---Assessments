# Spec coverage audit — Option 3 SME ERP (Trimmed Core)

| Field | Value |
|--------|--------|
| **Repository** | https://github.com/divyanshuvishnoi77/Gen-AI---Assessments |
| **Branch audited** | `origin/dev` |
| **Dev SHA** | `81a2640761d8fc92d8254a1626e70745b3794f01` |
| **Dev tip date** | 2026-12-07 09:21:33 UTC (14:51 IST) — merge: `feature/tenant-foundation (R1-R4)` |
| **Audit date (UTC)** | 2026-12-18 |
| **Spec sources** | Project store `docs/sme-erp-assessment-spec.md`, `plans/sme-erp.plan.md`; full Option 3 spec referenced in parent Project chat (Dec 18) — **not stored verbatim in repo** |
| **Method** | Read-only code and artifact review; **no source files modified** in this audit |

### `main` vs `dev`

| Ref | SHA | Note |
|-----|-----|------|
| `origin/dev` | `81a2640` | Active integration line (audited) |
| `origin/main` | `65fa3fae` | Merge pull request #1 from `dev` (2026-12-07) |
| **Relationship** | `merge-base(main, dev) = 81a2640` | `dev` is tip of shared history; `main` adds **1** merge commit on top (`git rev-list --left-right --count main...dev` → `1` / `0`) |

Promotion: run a fresh PR or merge when `dev` is submission-ready; **do not assume `main` tracks latest feature work without checking SHA**.

---

## Executive summary

| Area | Status | Evidence (short) |
|------|--------|------------------|
| **1. Auth** (login/logout, seeded, register) | **DONE** | `Areas/Identity/Pages/Account/*`, `DatabaseInitializer`, `Seed:UserPassword`, branded layout |
| **2. Products** (list + search name/SKU/barcode, create) | **NOT DONE** | Domain + seed only; no `ProductsController`, views, or search |
| **3. Customers** (list + create) | **NOT DONE** | Domain + seed only; no MVC module |
| **4. Quotations** (create/list/detail/PDF) | **NOT DONE** | Entities + migrations; no services, UI, or PDF library |
| **5. Settings UI** (company, GSTIN/PAN, terms, color → PDF/UI) | **NOT DONE** | `CompanySettings` entity + seed; no settings controller/views |
| **6. Global search** (2+ chars, products/customers/quotations) | **NOT DONE** | No search endpoint or UI |
| **7. Dashboard** (4 real KPI cards) | **PARTIAL** | `DashboardController` + placeholder cards in `Views/Dashboard/Index.cshtml` — no live metrics |
| **Common tech / architecture** | **PARTIAL** | Clean Architecture scaffold, EF 6, migrations, seed, `ServiceResult`, tenant filters, README — gaps: business **application services**, mandatory tests, `test-results.md`, Application EF ref (see foundation doc) |
| **Mandatory tests** (quotation calc + settings defaults) | **NOT DONE** | 1 placeholder test only |
| **Docs / lifecycle artifacts** | **PARTIAL** | README, `database/setup-notes.md`, `docs/authentication-review.md` on dev; **no** `test-results.md`, lifecycle notes, **`docs/foundation-verification.md` on dev** (exists only on `origin/feature/foundation-verification`) |

### Overall Trimmed Core completion (weighted)

| Bucket | Weight | Completion | Weighted |
|--------|-------:|------------|---------:|
| Foundation (solution, DB, Identity, tenant R1–R4) | 30% | ~90% | 27% |
| Core feature 1 — Auth | 10% | 100% | 10% |
| Core feature 2 — Products | 15% | 0% | 0% |
| Core feature 3 — Customers | 10% | 0% | 0% |
| Core feature 4 — Quotations + PDF | 20% | ~5% (domain only) | 1% |
| Core feature 5 — Settings | 10% | ~10% (data model/seed) | 1% |
| Core feature 6 — Global search | 5% | 0% | 0% |
| Core feature 7 — Dashboard KPIs | 5% | ~25% (shell only) | 1.25% |
| Tests + `test-results.md` + lifecycle docs | 5% | ~15% | 0.75% |

**Estimated overall: ~41%** of Trimmed Core (foundation strong; **user-facing business modules largely pending**).

Weights reflect assessment plan todos (`catalog`, `quotations`, `settings-pdf`, `search-dashboard`, `tests-docs` still pending in `plans/sme-erp.plan.md`).

---

## 1. Core features (detailed)

| # | Spec item | Status | Evidence / gaps |
|---|-----------|--------|------------------|
| 1 | **Auth** — login/logout, seeded credentials, register | **DONE** | Login/Register/Logout: `src/SmeErp.Web/Areas/Identity/Pages/Account/` (`Login.cshtml.cs`, `Register.cshtml.cs`, `Logout.cshtml.cs`). Seed: `DatabaseInitializer.cs` + `SeedConstants.AdminEmail` / `StaffEmail`. Register dev-gated: `Auth:AllowRegistration` in `appsettings.json` / `appsettings.Development.json`. Logout POST: `Views/Shared/_LoginPartial.cshtml` L16–18. |
| 2 | **Products** — list, search (name/SKU/**barcode**), create | **NOT DONE** | Entity: `Product.cs` (Sku, Name, no **Barcode** field). Seed: `DatabaseInitializer.SeedCatalogAsync`. **No** `ProductsController`, application service, or views. |
| 3 | **Customers** — list (+ create) | **NOT DONE** | Entity: `Customer.cs`; seed data only. **No** customer MVC or services. |
| 4 | **Quotations** — create, list, detail, **PDF** | **NOT DONE** | Entities: `Quotation.cs`, `QuotationLine.cs`, `QuotationStatus.cs`. **No** quotation services, controllers, views, or **QuestPDF** (or other) package in solution. |
| 5 | **Settings** — company info, GSTIN/**PAN**, terms/footer, primary color → PDF + UI | **NOT DONE** | `CompanySettings.cs` has `Gstin`, terms, `PrimaryColorHex`; **no PAN** field. Seeded in `SmeErpDbContext` `HasData`. **No** settings UI; color not wired to layout/CSS variables beyond default Bootstrap primary navbar. |
| 6 | **Global search** — min 2 characters; products, customers, quotations | **NOT DONE** | No `SearchController`, query service, or nav search box. |
| 7 | **Dashboard** — **4 real** KPI cards | **PARTIAL** | `DashboardController.cs` `[Authorize]`; `Views/Dashboard/Index.cshtml` — three static “coming soon” cards (not four; **no** DB-backed KPIs). |

---

## 2. Common technical requirements

| Requirement | Status | Evidence / notes |
|-------------|--------|------------------|
| Razor MVC UI | **DONE** | `SmeErp.Web` MVC + Razor Pages Identity |
| Controllers + **application services** for business | **PARTIAL** | Controllers: `HomeController`, `DashboardController` only. **No** `*AppService` / handlers in `SmeErp.Application` beyond abstractions (`IApplicationDbContext`, `ICurrentUserService`) |
| SQL Server + EF Core 6 | **DONE** | `UseSqlServer`, packages `6.0.36` |
| Migrations checked in | **DONE** | `Persistence/Migrations/` — `InitialCreate`, `AddTenantCompanyId` |
| Seed data | **DONE** | `DatabaseInitializer`, `CompanySettings` HasData, sample products/customers |
| Validation / error UI | **PARTIAL** | Identity + `_ValidationScriptsPartial`; **no** business form validation yet |
| README setup | **DONE** | Root `README.md` |
| No secrets in repo | **DONE** | Empty `Seed:UserPassword`; User Secrets documented |
| No DbContext in controllers | **DONE** | Controllers inject loggers only |
| No business logic in views | **DONE** | Dashboard/Home views presentational |
| `ServiceResult<T>` | **PARTIAL** | `Application/Common/ServiceResult.cs` — **not used** by business flows yet |
| `CompanyId` tenant isolation | **DONE** | `ApplicationUser.CompanyId`, entity `CompanyId`, query filters in `SmeErpDbContext`, `ICurrentUserService` |
| End-to-end DB on Linux VM | **NOT VERIFIABLE** | LocalDB unsupported on audit VM; build/test only |

---

## 3. Entities vs full Option 3 spec

Legend: **Present** | **Missing** | **Design difference**

| Spec concept | Implementation | Fields present | Missing vs typical full spec |
|--------------|----------------|----------------|------------------------------|
| **Company** | **Missing as entity** | — | Uses **`CompanySettings` singleton** (`Id = 1`) instead of separate `Company` table |
| **CompanySetting** (key/value per company) | **Merged into `CompanySettings`** | Flat columns on one row | Not key/value rows; no separate `CompanySetting` entity |
| **Product** | `Product` | `CompanyId`, `Sku`, `Name`, `Description`, `UnitPrice`, `QuantityOnHand`, `IsActive`, `CreatedAtUtc` | **Barcode**; spec may include SKU+barcode search |
| **Customer** | `Customer` | `CompanyId`, `Name`, `Email`, `Phone`, `BillingAddress`, `Gstin`, `IsActive`, `CreatedAtUtc` | — |
| **Quotation** | `Quotation` | `CompanyId`, `QuotationNumber`, `CustomerId`, dates, `Status`, `Subtotal`, `TaxPercent`, `TaxAmount`, `Total`, `Notes`, `Lines` | Workflow/UI not built |
| **QuotationLine** | `QuotationLine` | `QuotationId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal` | — |
| **ApplicationUser** | `Infrastructure/Identity/ApplicationUser` | Extends `IdentityUser`; `DisplayName`, **`CompanyId`** | In Infrastructure (not Domain) — acceptable pattern |

---

## 4. Fifteen Core acceptance criteria

Criteria text is aligned to **Trimmed Core** in `sme-erp-assessment-spec.md` and standard Option 3 deliverables. Where the full Dec 18 checklist wording differs, status below reflects **observable repo evidence**.

| # | Criterion | Status | Evidence |
|---|-----------|--------|----------|
| 1 | Clean Architecture solution (Domain, Application, Infrastructure, Web, Tests) | **DONE** | `SmeErp.sln`, six projects under `src/` + `tests/` |
| 2 | EF Core 6 + SQL Server; migrations in source control | **DONE** | `SmeErp.Infrastructure/Persistence/Migrations/` |
| 3 | Seed data for demo company and catalog | **DONE** | `DatabaseInitializer`, `CompanySettings` HasData, products/customers |
| 4 | Seeded users can sign in (admin/staff) | **DONE** | `SeedConstants`, Identity seed when `Seed:UserPassword` set |
| 5 | Sign out works securely (POST, antiforgery) | **DONE** | `_LoginPartial.cshtml`, `Logout.cshtml.cs` |
| 6 | Products: list and search (name/SKU/barcode) | **NOT DONE** | No UI/API; no barcode field |
| 7 | Customers: list (and create per Core) | **NOT DONE** | No customer module |
| 8 | Quotations: create with lines and correct calculations | **NOT DONE** | No `QuotationService` / calculation tests |
| 9 | Quotations: list and detail views | **NOT DONE** | No controllers/views |
| 10 | Quotation PDF export with company branding (logo/address/terms/color) | **NOT DONE** | No PDF package or export action |
| 11 | Settings UI: edit company profile, terms, primary color | **NOT DONE** | No settings MVC |
| 12 | Primary color drives UI accent and PDF styling | **NOT DONE** | `PrimaryColorHex` in DB only; navbar uses fixed `bg-primary` |
| 13 | Global search (≥2 chars) across products, customers, quotations | **NOT DONE** | Not implemented |
| 14 | Dashboard shows meaningful KPIs (spec: minimal / 4 cards) | **PARTIAL** | Placeholder dashboard only |
| 15 | xUnit: quotation calculation + settings defaults; `test-results.md` | **NOT DONE** | `PlaceholderTests.ServiceResult_Success_HasNoErrors` only; **no** `test-results.md` |

**Criteria score:** DONE **5** | PARTIAL **1** | NOT DONE **9**

---

## 5. Tests and build (audit VM)

Commands run at audit time from repo root (.NET SDK **6.0.428**, Linux):

| Command | Result |
|---------|--------|
| `dotnet build` | **Succeeded** — 0 warnings, 0 errors (~6.5s) |
| `dotnet test` | **Passed** — Total **1** test |

| Test name | File | Matches mandatory spec? |
|-----------|------|-------------------------|
| `PlaceholderTests.ServiceResult_Success_HasNoErrors` | `tests/SmeErp.Application.Tests/PlaceholderTests.cs` | No — not quotation calc or settings defaults |

**`test-results.md`:** **NOT DONE** — file absent from repo.

---

## 6. Documentation and artifacts

| Artifact | On `dev`? | Location / note |
|----------|-----------|-----------------|
| `README.md` | **Yes** | Root — setup, auth, status checklist (partially stale vs plan) |
| `database/setup-notes.md` | **Yes** | Migrations, troubleshooting, tenant filter notes |
| `docs/authentication-review.md` | **Yes** | Read-only auth audit |
| `docs/foundation-verification.md` | **No** | On `origin/feature/foundation-verification` only — **merge or cherry-pick if required for submission** |
| `docs/spec-coverage-audit.md` | **No** | This file — on `feature/spec-coverage-audit` until merged |
| `test-results.md` | **No** | Required by spec — pending |
| `requirements-notes.md` / `testing-notes.md` (lifecycle) | **No** | Optional per plan — not present |

---

## 7. Git state (remote)

**Remote branches** (`origin/*`): `main`, `dev`, `cursor/c1-sme-erp`, `feature/auth`, `feature/auth-review`, `feature/docs-db-troubleshooting-4d8b`, `feature/foundation-verification`, `feature/scaffold`, `feature/tenant-foundation`

**Recent `dev` history (newest first):**

1. `81a2640` — merge: feature/tenant-foundation (R1–R4)  
2. `4743ad0` — docs: tenant foundation  
3. `3f46f16` — feat(auth): fallback authorization policy  
4. `dbb6026` — feat(tenant): query filters + migration  
5. `d59e25d` — feat(tenant): ICurrentUserService  
6. `62afc13` — feat(tenant): CompanyId entities  
7. `587a25d` — merge: authentication review doc  
8. `517d8de` — docs: authentication-review  
9. `fa1c941` — merge: feature/auth  
10. … scaffold + auth feature commits  

**Rubric alignment:** Meaningful feature branches merged to `dev`; **`main` not automatically equal to latest `dev`** — verify SHA before submission.

---

## Recommended next slices (order)

1. **`feature/catalog`** — Products list/search (+ optional create); Customers list (+ optional create); application services + `ServiceResult`; `[Authorize]` controllers; barcode field if spec requires.  
2. **`feature/quotations`** — Quotation CRUD, calculation service, validation, list/detail views.  
3. **`feature/quotations-pdf`** — QuestPDF (or spec library); branding from `CompanySettings`.  
4. **`feature/settings`** — Settings MVC; GSTIN/PAN if required; primary color → CSS + PDF.  
5. **`feature/search-dashboard`** — Global search (2+ chars); replace dashboard placeholders with **4** KPI queries.  
6. **`feature/tests-docs`** — `QuotationCalculationTests`, `CompanySettingsDefaultsTests`, `test-results.md`, lifecycle markdown; merge `foundation-verification.md` if needed.  
7. **Promote `dev` → `main`** — PR when acceptance criteria largely DONE.

---

## Approval

Read-only audit. Merge `feature/spec-coverage-audit` into `dev` when the user approves this report.