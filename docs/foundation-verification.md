# Foundation verification — SME ERP (read-only audit)

| Field | Value |
|--------|--------|
| **Audited branch** | `dev` @ `4a91ff299067407a9dc841295f75acb7e9ed7b25` |
| **Audit date (UTC)** | 2026-12-07 |
| **Auditor** | Cloud agent (foundation verification) |
| **Scope** | Solution scaffold only — no code changes in this audit |

## Executive summary

| Status | Count | Meaning |
|--------|------:|---------|
| **PASS** | 22 | Meets foundation intent |
| **FAIL** | 2 | Deviations or environment blockers requiring attention |
| **NOT CONFIGURED** | 6 | Not present yet or environment-specific (expected at this stage) |

**Overall:** The foundation is **sound for continuing feature work** after user approval. Build and tests succeed on the audit VM. Two items stand out: (1) **Application** references **EF Core** directly (common scaffold shortcut vs strict Clean Architecture); (2) **SQL connectivity** cannot be validated on the Linux agent VM (LocalDB is Windows-only). The user’s Windows + LocalDB environment is the authoritative runtime for database apply/seed.

---

## 1. Solution structure

| Check | Status | Evidence / notes |
|--------|--------|------------------|
| All projects present (Domain, Application, Infrastructure, Shared, Web, Tests) | **PASS** | `SmeErp.sln` lists six projects under `src/` and `tests/SmeErp.Application.Tests/`. |
| Solution folders (`src`, `tests`) | **PASS** | Solution nesting in `.sln` GlobalSection `NestedProjects`. |
| Domain → no upstream refs | **PASS** | `SmeErp.Domain.csproj` has no `ProjectReference` or `PackageReference`. |
| Application → Domain only (project refs) | **PASS** | `SmeErp.Application.csproj` references `SmeErp.Domain` only. |
| Application → no Infrastructure / Web | **PASS** | No references to outer layers. |
| Application → no direct EF Core package | **FAIL** | `PackageReference Include="Microsoft.EntityFrameworkCore" Version="6.0.36"` in `SmeErp.Application.csproj`; `IApplicationDbContext` uses `DbSet<T>` and `using Microsoft.EntityFrameworkCore`. |
| Infrastructure → Application (+ Shared) | **PASS** | `SmeErp.Infrastructure.csproj` project references. |
| Infrastructure → Domain (explicit) | **NOT CONFIGURED** | No direct `ProjectReference` to Domain; `SmeErpDbContext` uses `SmeErp.Domain.Entities` (compile works via SDK transitive reference Application→Domain). Explicit Infrastructure→Domain is recommended for clarity. |
| Web → Application + Infrastructure (+ Shared) | **PASS** | `SmeErp.Web.csproj` references; **no** direct Web→Domain (good). |
| Web does not reference Domain directly | **PASS** | Confirmed in `.csproj`. |
| Controllers free of DbContext | **PASS** | `HomeController` only injects `ILogger<HomeController>`. |
| Clean Architecture dependency direction (overall) | **PASS** | Dependency flow is inward; only exception is Application’s EF abstraction leakage (see FAIL above). |
| `AddApplication()` / Application DI extension | **NOT CONFIGURED** | Only `Infrastructure/DependencyInjection.cs` exists; `Program.cs` calls `AddInfrastructure` only. Acceptable at scaffold; add when application services appear. |

### Reference graph (actual)

```text
Tests → Application → Domain
Web → Application, Infrastructure, Shared
Infrastructure → Application, Shared  (Domain types via transitive Application→Domain)
Shared → (none)
Domain → (none)
```

---

## 2. .NET configuration

| Check | Status | Evidence / notes |
|--------|--------|------------------|
| Target framework `net6.0` (all projects) | **PASS** | All six `.csproj` files use `net6.0`. |
| Nullable reference types | **PASS** | `<Nullable>enable</Nullable>` on all application projects. |
| Implicit usings | **PASS** | Enabled on class libraries and tests. |
| EF Core 6 package alignment | **PASS** | Infrastructure + Web tooling: `6.0.36`; Application: `Microsoft.EntityFrameworkCore` `6.0.36`. |
| ASP.NET Identity / diagnostics alignment | **PASS** | `Microsoft.AspNetCore.Identity.*` and `Diagnostics.EntityFrameworkCore` `6.0.36` on Infrastructure/Web. |
| Test package versions | **PASS** | xUnit `2.4.1`, Test SDK `17.1.0` (compatible with SDK 6.0.428 used in audit). |
| `FrameworkReference` Microsoft.AspNetCore.App (Infrastructure) | **PASS** | Present for Identity/DI extensions. |
| DI: DbContext + `IApplicationDbContext` | **PASS** | `DependencyInjection.AddInfrastructure` registers `SmeErpDbContext` and scoped `IApplicationDbContext`. |
| DI: Identity | **PASS** | `AddIdentity<ApplicationUser, IdentityRole>()` + EF stores. |
| `Program.cs` service registration | **PASS** | Infrastructure, developer page filter, MVC, Razor Pages. |
| HTTP pipeline order | **PASS** | HTTPS → static files → routing → authentication → authorization → endpoints. |
| Dev-only database initializer | **PASS** | `DatabaseInitializer.InitializeAsync` gated on `IsDevelopment()`. |
| Production migration strategy | **NOT CONFIGURED** | No documented/deploy path for non-Development hosts (expected later). |
| `UserSecretsId` on Web project | **PASS** | `SmeErp.Web.csproj` — supports `Seed:UserPassword` without committing secrets. |

---

## 3. Database connectivity

| Check | Status | Evidence / notes |
|--------|--------|------------------|
| Connection string in `appsettings.json` | **PASS** | `ConnectionStrings:DefaultConnection` → LocalDB, database `SmeErp_Dev`, Windows auth. |
| Secrets override path documented | **PASS** | README + `Seed:UserPassword` in config; initializer reads `configuration["Seed:UserPassword"]`. |
| `DbContext` type and location | **PASS** | `SmeErp.Infrastructure.Persistence.SmeErpDbContext` extends `IdentityDbContext<ApplicationUser>`. |
| SQL Server provider registration | **PASS** | `UseSqlServer(connectionString)` in DI. |
| Migrations project / folder | **PASS** | `src/SmeErp.Infrastructure/Persistence/Migrations/` — `InitialCreate` + snapshot present. |
| Design-time factory | **PASS** | `SmeErpDbContextFactory` with LocalDB connection for `dotnet ef`. |
| Live connectivity (audit Linux VM) | **FAIL** | `dotnet ef database update` ends with **`LocalDB is not supported on this platform.`** |
| Live connectivity (user Windows + LocalDB) | **NOT CONFIGURED** | Not executed in this audit; user reports LocalDB working locally — treat as **expected PASS** on developer machine when `sqllocaldb start MSSQLLocalDB` and `database update` are run. |

See `database/setup-notes.md` (including Troubleshooting) for SSMS/ADS and Docker alternatives.

---

## 4. Build verification

| Check | Status | Evidence / notes |
|--------|--------|------------------|
| `dotnet restore` | **PASS** | All projects up-to-date; no errors. |
| `dotnet build` | **PASS** | 6 projects built, 0 warnings, 0 errors (SDK 6.0.428). |
| `dotnet test` | **PASS** | 1 test passed (`PlaceholderTests.ServiceResult_Success_HasNoErrors`). |

---

## 5. Security

| Check | Status | Evidence / notes |
|--------|--------|------------------|
| No database passwords in repository | **PASS** | Connection string uses Trusted_Connection / Integrated Security pattern only. |
| Seed password not committed | **PASS** | `Seed:UserPassword` is empty string in `appsettings.json`; seed skipped when unset. |
| `.gitignore` — build artifacts | **PASS** | `bin/`, `obj/`, `*.db`, etc. |
| `.gitignore` — local app settings | **PASS** | `appsettings.*.local.json`, `secrets.json`. |
| `.gitignore` — env / user-secrets store | **NOT CONFIGURED** | No `.env` / `*.env` entries; dotnet user-secrets files live outside repo by default (acceptable). |
| Environment-specific config split | **PASS** | `appsettings.Development.json` only adjusts logging; no secrets committed. |
| Identity password policy | **PASS** | Length 8+, digit, upper, lower required in `AddIdentity` options. |

---

## Recommended fixes (documentation only — no changes made in this audit)

1. **Application EF dependency (FAIL):** Replace `DbSet<T>` on `IApplicationDbContext` with persistence-agnostic abstractions (repositories/unit of work), or move the interface to Infrastructure and expose only domain-facing ports in Application — restores strict “Application has no EF package reference.”
2. **Explicit Infrastructure → Domain reference (NOT CONFIGURED):** Add `ProjectReference` to `SmeErp.Domain` in Infrastructure for an explicit Clean Architecture graph (optional if transitive reference is intentional).
3. **`AddApplication()` extension (NOT CONFIGURED):** Introduce `SmeErp.Application/DependencyInjection.cs` when registering handlers/validators; keep `Program.cs` thin.
4. **Linux/CI database (FAIL on VM):** Use Docker SQL Server or document that CI skips `database update` until a SQL endpoint exists (already noted in `database/setup-notes.md`).
5. **`.gitignore` hardening (optional):** Add `.env`, `*.pfx`, and team-specific secret patterns if introduced later.
6. **Production migrations (NOT CONFIGURED):** Plan scripted `dotnet ef database update` or idempotent migrate at deploy — avoid relying on dev-only `DatabaseInitializer` in Production.

---

## Appendix — command output (audit VM)

Environment: Linux agent, .NET SDK **6.0.428**, branch basis **`dev`** @ `4a91ff299067407a9dc841295f75acb7e9ed7b25`.

### `dotnet restore`

```text
Determining projects to restore...
All projects are up-to-date for restore.
```

### `dotnet build`

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
Time Elapsed 00:00:03.31
```

Projects built: `SmeErp.Shared`, `SmeErp.Domain`, `SmeErp.Application`, `SmeErp.Application.Tests`, `SmeErp.Infrastructure`, `SmeErp.Web`.

### `dotnet test`

```text
Passed!  - Failed: 0, Passed: 1, Skipped: 0, Total: 1, Duration: < 1 ms
```

### `dotnet ef database update` (connectivity probe)

```text
...
LocalDB is not supported on this platform.
```

(Full stack trace omitted; failure is platform-specific, not a missing migration.)

---

## Approval gate

This document is **read-only verification**. **Do not begin feature modules** until the user explicitly approves proceeding on this foundation (including acceptance of Application EF reference and LocalDB-only default).