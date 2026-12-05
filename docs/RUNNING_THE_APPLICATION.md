# Running the Application

> **Phase 4 status:** the solution builds and runs. The Phase 4 dashboard renders inside the admin shell at `/`, and a machine-readable health endpoint is at `/health`. The `emp_app` role and `employee_management_db` exist, migration `20261205100135_Phase02_InitialDomain` is applied, and authenticated PostgreSQL connectivity is verified (`/health` reports `"database":"connected"`). Phase 4 adds the admin layout, responsive sidebar, header/footer, breadcrumb, notifications, and pagination. No business modules, authentication, or CRUD screens exist yet.

## 1. Verified Environment (2026-12-05)

| Item | Value |
|---|---|
| OS | Windows 11 |
| Shell | Windows PowerShell 5.1 |
| .NET SDK | 10.0.404 (resolved through `global.json`) |
| ASP.NET Core runtime | 10.0.15 |
| PostgreSQL | 14.7 installed and service `postgresql-x64-14` running; PostgreSQL 15 also installed |
| `psql` location | `C:\Program Files\PostgreSQL\14\bin\psql.exe` (not on PATH) |
| `dotnet-ef` | 10.0.15 (installed in Phase 1) |
| Solution | `EmployeeManagementSystem.sln` (classic `.sln`, not `.slnx`) |
| Package versions | Pinned in `Directory.Packages.props` (Central Package Management) |

## 2. One-Time Prerequisites

### 2.1 Verify the .NET SDK

Run from any directory:

```powershell
dotnet --version
dotnet --list-sdks
```

Expected: `10.0.404` is listed (or a newer 10.x SDK).

### 2.2 Make PostgreSQL tools available for the current terminal

The PostgreSQL binaries are not on PATH. Use the full path, or add them for the current PowerShell session only:

```powershell
$env:Path += ";C:\Program Files\PostgreSQL\14\bin"
psql --version
pg_isready -h localhost -p 5432
```

Expected:

```text
psql (PostgreSQL) 14.x
localhost:5432 - accepting connections
```

If the service is not running:

```powershell
Get-Service -Name "postgresql*"
Start-Service -Name "postgresql-x64-14"
```

### 2.3 EF Core CLI tool (completed in Phase 1)

The global tool is **10.0.15**, matching EF Core 10:

```powershell
dotnet ef --version
# Entity Framework Core .NET Command-line Tools
# 10.0.15
```

If the machine has a newer major version (for example 11.x), `dotnet tool update` will not downgrade it. Uninstall and install the matching 10.x version:

```powershell
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef --version 10.0.15
```

> Keep the global EF tool on the same major version as the EF Core packages. NuGet package versions are pinned centrally in `Directory.Packages.props`.

### 2.4 Create the application database and role (completed in Phase 2)

The supported path is the idempotent setup script. Run it from the repository root:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Initialize-Phase2Database.ps1
```

The script:

1. Prompts for the PostgreSQL `postgres` superuser password without echoing it.
2. Generates a strong random password for `emp_app`.
3. Creates or updates the `emp_app` login role.
4. Creates `employee_management_db` if it does not exist (it never drops the database).
5. Stores the connection string in **Web** user secrets.
6. Applies the EF Core migration and verifies connectivity plus the expected tables.

No password is printed or written to the repository.

<details>
<summary>Manual fallback (only if the script cannot be used)</summary>

Connect as the PostgreSQL superuser (you will be prompted for the `postgres` password):

```powershell
& "C:\Program Files\PostgreSQL\14\bin\psql.exe" -h localhost -U postgres -d postgres
```

Create or update the role. Replace the placeholder with a strong password:

```sql
DO $$
BEGIN
  IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'emp_app') THEN
    CREATE ROLE emp_app LOGIN PASSWORD 'REPLACE_WITH_A_STRONG_PASSWORD';
  ELSE
    ALTER ROLE emp_app WITH LOGIN PASSWORD 'REPLACE_WITH_A_STRONG_PASSWORD';
  END IF;
END
$$;
```

`CREATE DATABASE` cannot run inside a `DO` block or transaction, so run it as its own statement:

```sql
CREATE DATABASE employee_management_db OWNER emp_app;
```

Verify and exit:

```sql
\l employee_management_db
\du emp_app
\q
```

Then set the connection string in user secrets (see section 4.2) and apply the migration (see section 6).

</details>

> The password is never written to source control. It goes into user secrets in development and environment variables in production.

## 3. Solution Setup (executed in Phase 1)

Run from the repository root: `C:\Users\KERC\Documents\CSharpLearning\EmpMgmV3`.

.NET 10 defaults `dotnet new sln` to the XML `.slnx` format. This project uses the classic `.sln` format for broad tooling support, so the command includes `-f sln`.

```powershell
dotnet new sln -n EmployeeManagementSystem -f sln

dotnet new classlib -n EmployeeManagement.Core -f net10.0
dotnet new classlib -n EmployeeManagement.Application -f net10.0
dotnet new classlib -n EmployeeManagement.Infrastructure -f net10.0
dotnet new mvc -n EmployeeManagement.Web -f net10.0
dotnet new xunit -n EmployeeManagement.Tests -f net10.0

dotnet sln EmployeeManagementSystem.sln add `
  EmployeeManagement.Core/EmployeeManagement.Core.csproj `
  EmployeeManagement.Application/EmployeeManagement.Application.csproj `
  EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj `
  EmployeeManagement.Web/EmployeeManagement.Web.csproj `
  EmployeeManagement.Tests/EmployeeManagement.Tests.csproj

dotnet add EmployeeManagement.Application/EmployeeManagement.Application.csproj reference EmployeeManagement.Core/EmployeeManagement.Core.csproj
dotnet add EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj reference EmployeeManagement.Core/EmployeeManagement.Core.csproj
dotnet add EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj reference EmployeeManagement.Application/EmployeeManagement.Application.csproj
dotnet add EmployeeManagement.Web/EmployeeManagement.Web.csproj reference EmployeeManagement.Core/EmployeeManagement.Core.csproj
dotnet add EmployeeManagement.Web/EmployeeManagement.Web.csproj reference EmployeeManagement.Application/EmployeeManagement.Application.csproj
dotnet add EmployeeManagement.Web/EmployeeManagement.Web.csproj reference EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj
dotnet add EmployeeManagement.Tests/EmployeeManagement.Tests.csproj reference EmployeeManagement.Core/EmployeeManagement.Core.csproj
dotnet add EmployeeManagement.Tests/EmployeeManagement.Tests.csproj reference EmployeeManagement.Application/EmployeeManagement.Application.csproj
dotnet add EmployeeManagement.Tests/EmployeeManagement.Tests.csproj reference EmployeeManagement.Infrastructure/EmployeeManagement.Infrastructure.csproj
dotnet add EmployeeManagement.Tests/EmployeeManagement.Tests.csproj reference EmployeeManagement.Web/EmployeeManagement.Web.csproj
```

Additional Phase 1 setup commands:

```powershell
dotnet new gitignore
dotnet new editorconfig
dotnet user-secrets init --project EmployeeManagement.Web
```

### 3.1 Installed NuGet packages

Versions are pinned centrally in `Directory.Packages.props` and verified with `dotnet list EmployeeManagementSystem.sln package`.

| Project | Packages (resolved versions) |
|---|---|
| Infrastructure | `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4; `EFCore.NamingConventions` 10.0.1; ASP.NET Core framework reference (for `IHttpContextAccessor`) |
| Application | `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.15; `Microsoft.Extensions.Logging.Abstractions` 10.0.15 |
| Web | `Microsoft.EntityFrameworkCore.Design` 10.0.15 (`PrivateAssets=all`; required by `dotnet ef` in the startup project) |
| Tests | `Microsoft.AspNetCore.Mvc.Testing` 10.0.15; `Microsoft.NET.Test.Sdk` 17.14.1; `xunit` 2.9.3; `xunit.runner.visualstudio` 3.1.4; `coverlet.collector` 6.0.4 |

Add later, when the phase starts:

| Phase | Package |
|---|---|
| 5 | `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (Infrastructure) |
| 13 | `ClosedXML` (Excel); `QuestPDF` (PDF, pending license decision) |
| 15 | `Moq` or `NSubstitute`; `Testcontainers.PostgreSql` (optional, requires Docker) |

## 4. Configuration and Secrets

### 4.1 User secrets (initialized in Phase 1)

```powershell
dotnet user-secrets init --project EmployeeManagement.Web
```

This adds a `UserSecretsId` to `EmployeeManagement.Web.csproj` and stores secrets outside the repository. The Phase 2 setup script sets `ConnectionStrings:DefaultConnection`; the value is not stored in the repository.

### 4.2 Set the connection string (Phase 2)

The setup script normally does this. To set or change it manually, replace `YOUR_PASSWORD` with the password chosen for `emp_app`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" `
  "Host=localhost;Port=5432;Database=employee_management_db;Username=emp_app;Password=YOUR_PASSWORD" `
  --project EmployeeManagement.Web
```

Other development secrets (names finalized in Phase 5):

```powershell
dotnet user-secrets set "Seed:AdminEmail" "admin@example.com" --project EmployeeManagement.Web
dotnet user-secrets set "Seed:AdminPassword" "A-strong-initial-password" --project EmployeeManagement.Web
```

List configured secrets (values are shown; do not share the output):

```powershell
dotnet user-secrets list --project EmployeeManagement.Web
```

> `appsettings.json` contains only non-secret defaults. It must not contain passwords or connection strings with passwords.

## 5. Build

From the repository root:

```powershell
dotnet restore EmployeeManagementSystem.sln
dotnet build EmployeeManagementSystem.sln -c Debug
```

Verified in Phase 4: `Build succeeded` with **0 warnings** and **0 errors**.

```powershell
dotnet test EmployeeManagementSystem.sln
```

Verified in Phase 4: **25 passed**, 0 failed (2 application smoke tests, 2 EF model tests, and 21 Phase 3 unit tests).

## 6. Database Migrations

> **Phase 2 status:** migration `20261205100135_Phase02_InitialDomain` is created and applied. The role, database, schema, and authenticated connectivity check are verified.

All commands are run from the repository root. The **startup project is Web** because it builds the host/DI container; migrations live in **Infrastructure**.

```powershell
# Create a migration (example: Phase 2)
dotnet ef migrations add Phase02_InitialDomain `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web `
  --output-dir Data/Migrations

# Apply migrations
dotnet ef database update `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web

# List migrations and their applied status
dotnet ef migrations list `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web

# Remove the last migration ONLY if it was not applied to a shared database
dotnet ef migrations remove `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web
```

Verify tables:

```powershell
& "C:\Program Files\PostgreSQL\14\bin\psql.exe" -h localhost -U emp_app -d employee_management_db -c "\dt"
```

Expected after Phase 2: `departments`, `designations`, `employees`, `audit_logs`, `__EFMigrationsHistory`, and the sequences (`employee_code_seq`, `departments_id_seq`, `designations_id_seq`, `employees_id_seq`, `audit_logs_id_seq`). The EF history table name is mixed case, so quote it in raw SQL: `SELECT * FROM "__EFMigrationsHistory";`.

> Never use `EnsureCreated()`. Never drop the database to fix a migration. Diagnose the migration and create a corrective migration.

## 7. Run the Application

From the repository root:

```powershell
dotnet run --project EmployeeManagement.Web
```

The `https` launch profile uses:

- `https://localhost:7159`
- `http://localhost:5154`

Open the HTTPS URL. The Phase 4 dashboard is at `/`, and the machine-readable health endpoint is at `/health`.

Expected Phase 4 results:

| URL | Expected |
|---|---|
| `/` | 200; renders the admin shell with sidebar, header, breadcrumb, notifications, status cards, and footer |
| `/health` | 200 JSON: `{"status":"ok","database":"connected"}` |
| Any response | Includes an `X-Correlation-ID` header; a valid incoming value is reused |

Check the correlation header from PowerShell:

```powershell
$response = Invoke-WebRequest -Uri "http://localhost:5154/health" `
  -Headers @{ "X-Correlation-ID" = "manual-check" }
$response.Headers["X-Correlation-ID"]
```

Expected: `manual-check`. A missing or invalid header falls back to the ASP.NET Core trace identifier. Startup logs `PostgreSQL connection verified.` If `/health` reports `not-configured`, set the connection-string secret (section 4.2). If it reports `unavailable`, see [TROUBLESHOOTING.md](TROUBLESHOOTING.md).

Useful variants:

```powershell
# Specific environment
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project EmployeeManagement.Web

# Watch mode (development)
dotnet watch --project EmployeeManagement.Web

# Specific URLs
dotnet run --project EmployeeManagement.Web --urls "https://localhost:5001;http://localhost:5000"
```

### 7.1 Development HTTPS certificate

If the browser warns about the certificate:

```powershell
dotnet dev-certs https --trust
```

Restart the browser after trusting the certificate.

## 8. Tests

```powershell
dotnet test EmployeeManagementSystem.sln
```

Phase 1 added two integration smoke tests (`EmployeeManagement.Tests/Integration/ApplicationSmokeTests.cs`) that start the app with `WebApplicationFactory`, disable the startup database check, assert that `/` renders, and assert that `/health` reports `not-configured`.

Phase 2 added two model tests (`EmployeeManagement.Tests/Integration/AppDbContextModelTests.cs`) that inspect the EF Core design-time model for snake_case table/column names, check constraints, indexes, the `employee_code_seq` sequence, the `xmin` concurrency token, and soft-delete query filters. They do not require a live database.

Phase 3 added 21 unit tests: paging normalization (2), department service behavior (5), employee service behavior (5), correlation/exception middleware (7), and current-user claims (2). Service tests use `Fakes/InMemoryRepository` and `Fakes/InMemoryUnitOfWork`; they do not require a live database.

Phase 4 updated the `/` smoke test to assert the Phase 4 dashboard shell (title, "Phase 4", "Dashboard"). It adds no new test projects and does not require a live database.

Future database integration tests will use a separate database, `employee_management_test_db`, with migrations applied and data reset between tests. Tests never run against the development database.

## 9. Login (available from Phase 5)

- The initial administrator is created only if no administrator exists.
- Credentials come from `Seed:AdminEmail` and `Seed:AdminPassword` user secrets.
- The seeded account is marked `must_change_password = true`; the first login redirects to Change Password.
- There is no default password in source code or documentation.

## 10. Phase-Specific Run Notes

| After phase | What you can run |
|---|---|
| 0 | Nothing (documentation only) |
| 1 | Temporary setup status page at `/`, health endpoint at `/health`, solution builds, 2 smoke tests pass |
| 2 | Database role/database, first migration, authenticated connectivity; still no business modules |
| 3 | Paging/DTO/mapping/read-only services, repository/unit of work, correlation and problem-details middleware; no routes or CRUD yet |
| 4 | Admin shell, responsive sidebar, header/footer, breadcrumb, notifications, pagination, and Phase 4 dashboard; no business modules yet |
| 5 | Login, logout, user/role/permission management |
| 6–8 | Departments, designations, employees, documents |
| 9 | Dashboard |
| 10–12 | Attendance, leave, payroll |
| 13–14 | Reports/exports, audit logs, settings |
| 15–16 | Tests and production configuration |
