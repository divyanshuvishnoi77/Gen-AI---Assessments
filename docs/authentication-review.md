# Authentication implementation review (read-only)

| Field | Value |
|--------|--------|
| **Repository** | https://github.com/divyanshuvishnoi77/Gen-AI---Assessments |
| **Branch reviewed** | `dev` @ `fa1c941` (post `feature/auth` merge) |
| **Review date (UTC)** | 2026-12-07 |
| **Scope** | Auth milestone only — **no source code changed** in this review |

User confirmation: login, register, and Identity flows work in local Development.

---

## Executive summary

| Status | Count |
|--------|------:|
| **PASS** | 5 |
| **PARTIAL** | 1 |
| **NOT CONFIGURED** | 3 |
| **FAIL** | 1 |

**Verdict for trimmed Core auth (login/logout, seeded users, dev registration):** **Acceptable** — Identity is wired correctly, passwords are hashed by the framework, logout is safe, and registration does not grant Administrator.

**Verdict for multi-tenant / company-scoped ERP (checklist items 2–4, 6, 10):** **Not implemented** — the solution uses a **singleton** `CompanySettings` row and has **no per-user company association** or data isolation. Treat as **assessment gaps** until product/catalog modules land; not a regression of the working login UI.

**Blockers before multi-company production use:** items 2, 4, 6, 10 (see recommended fixes).

---

## Checklist

### 1. ApplicationUser correctly integrated with Identity

| | |
|--|--|
| **Status** | **PASS** |
| **Evidence** | `ApplicationUser` extends `IdentityUser` with optional `DisplayName` (`src/SmeErp.Infrastructure/Identity/ApplicationUser.cs` L5–8). `SmeErpDbContext` extends `IdentityDbContext<ApplicationUser>` (`SmeErp.Infrastructure/Persistence/SmeErpDbContext.cs` L10). DI registers `AddIdentity<ApplicationUser, IdentityRole>()` with EF stores (`DependencyInjection.cs` L24–34). Login/Register/Logout page models use `SignInManager<ApplicationUser>` / `UserManager<ApplicationUser>`. Migration snapshot maps `ApplicationUser` to `AspNetUsers` with `PasswordHash`, roles, etc. (`SmeErpDbContextModelSnapshot.cs` L398–464). |

---

### 2. ApplicationUser has CompanyId or appropriate company association

| | |
|--|--|
| **Status** | **NOT CONFIGURED** |
| **Evidence** | `ApplicationUser` contains only `DisplayName` in addition to base `IdentityUser` properties — **no `CompanyId` or tenant FK** (`ApplicationUser.cs` L5–8). Model snapshot lists no company-related columns on `AspNetUsers` (L398–451). |

**Severity:** **Should-fix** before any multi-tenant business data; **nice-to-have** for current Core milestone (single demo company via `CompanySettings`).

---

### 3. Seeded users belong to demo company

| | |
|--|--|
| **Status** | **NOT CONFIGURED** |
| **Evidence** | `DatabaseInitializer.EnsureUserAsync` creates users and assigns roles only; no company link (`DatabaseInitializer.cs` L84–98). Demo company exists as singleton `CompanySettings` seed (`SeedConstants.CompanySettingsId = 1`, `SmeErpDbContext.cs` L75–92), but users are not associated with it. |

**Severity:** **Should-fix** when company scoping is introduced; **not required** for “sign in as admin/staff” Core demo today.

---

### 4. Newly registered users associated with valid company

| | |
|--|--|
| **Status** | **NOT CONFIGURED** |
| **Evidence** | `RegisterModel.OnPostAsync` sets `DisplayName`, email, password via `UserManager.CreateAsync`, then `AddToRoleAsync(Staff)` — **no company assignment** (`Register.cshtml.cs` L89–110). |

**Severity:** **Should-fix** with item 2 when registration remains enabled in any environment.

---

### 5. Password hashing uses ASP.NET Core Identity (not custom plaintext)

| | |
|--|--|
| **Status** | **PASS** |
| **Evidence** | Seed path: `userManager.CreateAsync(user, password)` (`DatabaseInitializer.cs` L91) — Identity hashes via configured `IPasswordHasher<ApplicationUser>`. Register: same API (`Register.cshtml.cs` L99). Login: `PasswordSignInAsync` (`Login.cshtml.cs` L75–79). DB column `PasswordHash` on `AspNetUsers` (snapshot L434–435). No custom password storage in codebase. |

---

### 6. Authenticated users cannot access another company's data (multi-tenant isolation)

| | |
|--|--|
| **Status** | **FAIL** (for multi-tenant goal) / **N/A** (for current single-tenant scaffold) |
| **Evidence** | No `HasQueryFilter`, tenant ID on entities, or company-scoped services (grep: no `HasQueryFilter`, `ICurrentUser`, `Tenant`). `Product`, `Customer`, `Quotation` entities have no `CompanyId` (`src/SmeErp.Domain/Entities/`). All authenticated users share one database catalog. |

**Severity:** **Blocker** for true multi-tenant ERP; **not applicable** until business modules and `CompanyId` exist (trimmed Core has not implemented catalog UI yet).

---

### 7. All business controllers require `[Authorize]`

| | |
|--|--|
| **Status** | **PARTIAL** |
| **Evidence** | Controllers in repo: |

| Controller | File | `[Authorize]` | Notes |
|------------|------|---------------|--------|
| `DashboardController` | `src/SmeErp.Web/Controllers/DashboardController.cs` L6–7 | **Yes** | Class-level `[Authorize]` |
| `HomeController` | `src/SmeErp.Web/Controllers/HomeController.cs` | **No** | Public landing (intentional per auth milestone README) |

No other MVC controllers exist yet. Future Products/Customers/Quotations controllers **must** add `[Authorize]` (or global authorization filter).

**Severity:** **Should-fix** when adding business controllers; use a **global `RequireAuthenticatedUser` policy** with `[AllowAnonymous]` only on Home/Identity.

---

### 8. Logout uses POST + anti-forgery

| | |
|--|--|
| **Status** | **PASS** |
| **Evidence** | Navbar logout: `<form ... method="post">` with Tag Helper `asp-page="/Account/Logout"` (`_LoginPartial.cshtml` L16–18). Razor Pages validate antiforgery on POST by default; form Tag Helpers emit `__RequestVerificationToken`. Handler: `LogoutModel.OnPost` calls `SignOutAsync` (`Logout.cshtml.cs` L19–25). GET `/Logout` redirects to Login (L28–31), avoiding unsafe GET logout. |

---

### 9. Registration cannot create unauthorized privileged users

| | |
|--|--|
| **Status** | **PASS** |
| **Evidence** | `RegisterModel` assigns **only** `SeedConstants.StaffRole` after create (`Register.cshtml.cs` L110). No UI or code path to select Administrator. Registration gated by `Auth:AllowRegistration` (false in `appsettings.json`, true in `appsettings.Development.json`). Seeded Administrator accounts are created only in `DatabaseInitializer`, not via Register. |

**Caveat:** Any Development registrant becomes **Staff** — acceptable for dev; production should keep `AllowRegistration: false`.

**Severity:** **Nice-to-have:** admin approval workflow for new accounts (Stretch).

---

### 10. User identity and company context via reusable service (e.g. ICurrentUserService)

| | |
|--|--|
| **Status** | **NOT CONFIGURED** |
| **Evidence** | No `ICurrentUserService`, `ICurrentCompanyService`, or equivalent in `SmeErp.Application`. Views/pages inject `UserManager` / `SignInManager` directly (`_LoginPartial.cshtml` L3–5; Identity page models). |

**Severity:** **Should-fix** before business services query data — centralize user id, roles, and (future) `CompanyId` for tests and controllers.

---

## What exists today vs assessment gaps

| Area | Implemented today | Gap vs full ERP / review checklist |
|------|-------------------|-------------------------------------|
| Sign-in / sign-out | Branded Login, POST Logout, cookie paths | — |
| Seeded accounts | admin/staff + roles when `Seed:UserPassword` set | No company linkage |
| Registration | Dev-only; Staff role | No company; enabled only via config |
| Authorization | Dashboard protected | Home public; no global filter |
| Company model | Singleton `CompanySettings` (demo profile) | Not multi-tenant; no `Company` entity |
| Business modules | Placeholder dashboard copy only | Products/customers/quotations not built |
| Password security | Identity hasher + policies | — |
| Current user abstraction | Ad hoc `UserManager` in UI | No application-layer service |

**Trimmed Core assessment scope** (from project plan) emphasized **login/logout and seeded users**, not full user CRUD or multi-tenant isolation. This review checklist includes **enterprise patterns** that are **forward-looking** for later milestones.

---

## Recommended fixes (documentation only — do not change working auth UI without approval)

| # | Recommendation | Severity |
|---|----------------|----------|
| R1 | Add `CompanyId` (or tenant id) to `ApplicationUser`, seed/register assignment to demo company `1`, FK to future `Company` table if split from `CompanySettings` | **Blocker** for multi-tenant |
| R2 | Implement `ICurrentUserService` in Application + Infrastructure (user id, email, display name, company id, roles) | **Should-fix** before catalog services |
| R3 | EF global query filters on tenant-scoped entities (`Product`, `Customer`, `Quotation`) | **Blocker** for multi-tenant |
| R4 | `[Authorize]` on all business controllers or `options.FallbackPolicy = RequireAuthenticatedUser` in `Program.cs` / DI | **Should-fix** when adding modules |
| R5 | Keep `Auth:AllowRegistration: false` outside Development; document ops process for new users | **Should-fix** for production |
| R6 | Optional: `[Authorize(Roles = Administrator)]` for settings/admin areas when built | **Nice-to-have** |

---

## Approval

This review branch adds **only** this document. **Do not merge** to `dev` until the user approves. **Do not rewrite** working login/register without explicit request.