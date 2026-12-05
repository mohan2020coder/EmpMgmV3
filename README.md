# Employee Management System

A production-oriented Employee Management System built with **ASP.NET Core MVC (.NET 10)**, **C#**, **PostgreSQL**, and **Entity Framework Core**. This repository is also a structured learning project: every phase is explained, implemented, verified, and approved before the next phase begins.

> **Current status: Phase 2 (core domain and database foundation) is complete, awaiting approval for Phase 3. The solution builds and runs, the `employee_management_db` schema is applied, and `/health` reports `"database":"connected"`. No business modules exist yet.**

## Technology Stack

| Area | Technology |
|---|---|
| Runtime | .NET 10 / ASP.NET Core MVC |
| Language | C# (latest supported by .NET 10) |
| Database | PostgreSQL 14+ |
| ORM | EF Core 10 + `Npgsql.EntityFrameworkCore.PostgreSQL` |
| Authentication | ASP.NET Core Identity |
| UI | Razor Views, Bootstrap 5, HTML5, CSS3, JavaScript, jQuery, AJAX |
| Logging | `Microsoft.Extensions.Logging` (structured); Serilog considered for production |
| Testing | xUnit, `WebApplicationFactory`; Moq/NSubstitute added in Phase 15 |
| Exports | CSV, Excel (ClosedXML), PDF (QuestPDF, pending license confirmation) |

## Architecture at a Glance

```text
EmployeeManagement.Web  ---->  EmployeeManagement.Application  ---->  EmployeeManagement.Core
          |                                    ^
          |                                    |
          +---->  EmployeeManagement.Infrastructure  ---------------->  EmployeeManagement.Core
```

- **EmployeeManagement.Core** — domain entities, enums, constants, core abstractions, base types, domain exceptions. No project dependencies.
- **EmployeeManagement.Application** — use cases, DTOs, service interfaces and implementations, validation, mapping, pagination/filter models. Depends on Core only.
- **EmployeeManagement.Infrastructure** — EF Core `DbContext`, entity configurations, repositories, unit of work, Identity, migrations, local file storage, query services. Depends on Application and Core.
- **EmployeeManagement.Web** — MVC controllers, Razor views, view models, middleware, filters, extensions, `Program.cs`, configuration. Depends on Application, Infrastructure, and Core.
- **EmployeeManagement.Tests** — unit and integration tests.

Dependency rule: `Web -> Application -> Core` and `Web -> Infrastructure -> Application -> Core`. **Core never references another project.** Infrastructure may depend on Application (never the reverse).

## Documentation

| Document | Purpose |
|---|---|
| [docs/PROJECT_OVERVIEW.md](docs/PROJECT_OVERVIEW.md) | Scope, modules, requirements, success criteria |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | Architecture, project structure, request flow, design decisions |
| [docs/DATABASE_DESIGN.md](docs/DATABASE_DESIGN.md) | Tables, relationships, constraints, migration strategy |
| [docs/PHASE_TRACKER.md](docs/PHASE_TRACKER.md) | Phase-by-phase progress and definition of done |
| [docs/API_AND_ROUTES.md](docs/API_AND_ROUTES.md) | Planned MVC routes and AJAX endpoints |
| [docs/RUNNING_THE_APPLICATION.md](docs/RUNNING_THE_APPLICATION.md) | Prerequisites, setup, commands |
| [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md) | Common errors and fixes |

## Prerequisites (verified on this machine)

- .NET SDK **10.0.404** (runtime **10.0.15**)
- PostgreSQL **14.7** (service `postgresql-x64-14`, running); PostgreSQL 15 also installed
- `dotnet-ef` global tool **10.0.15**
- `psql` is not on `PATH`; use `C:\Program Files\PostgreSQL\14\bin\psql.exe`

Full instructions: [docs/RUNNING_THE_APPLICATION.md](docs/RUNNING_THE_APPLICATION.md).

## Quick Start

```powershell
dotnet build EmployeeManagementSystem.sln
dotnet test EmployeeManagementSystem.sln
dotnet run --project EmployeeManagement.Web
```

Open the HTTPS URL printed by the app (the `https` profile uses `https://localhost:7159`). Phase 2 provides:

- `/` — temporary setup status page (environment, .NET version, PostgreSQL status `Connected`)
- `/health` — JSON health endpoint returning `{"status":"ok","database":"connected"}`

The database role and schema are already initialized. To recreate the role/database on a fresh machine, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\Initialize-Phase2Database.ps1
```

To apply pending migrations manually:

```powershell
dotnet ef database update --project EmployeeManagement.Infrastructure --startup-project EmployeeManagement.Web
```

## Solution and Package Management

- Solution: `EmployeeManagementSystem.sln` (classic `.sln`)
- Shared compiler settings: `Directory.Build.props`
- Central Package Management: `Directory.Packages.props`
- SDK pinning/roll-forward: `global.json`

## Current Implementation (Phase 2)

| Area | Status |
|---|---|
| Solution and five projects | Created |
| Project references | Configured in the planned direction |
| Central Package Management | Configured |
| EF Core `AppDbContext` + Npgsql + snake_case naming | Registered |
| PostgreSQL role/database | `emp_app` / `employee_management_db` created |
| Connection string | Stored in Web user secrets |
| Domain entities and EF configurations | Department, Designation, Employee, AuditLog + base types/enums |
| Migration | `20261205100135_Phase02_InitialDomain` applied |
| Applied schema | `departments`, `designations`, `employees`, `audit_logs`, `employee_code_seq` |
| Status page and `/health` | Working; `/health` reports `connected` |
| Tests | 4 passing (2 smoke + 2 model) |
| Business modules | Not started (Phase 3+) |

## Repository Conventions

- One phase at a time; a phase starts only after explicit approval.
- Every schema change is an EF Core migration. `EnsureCreated()` is never used.
- Timestamps are stored in UTC (`timestamptz`); display time zone is configured in System Settings.
- No secrets in source control; development secrets use .NET user secrets or environment variables.
- The build must pass before a phase is marked complete.
- Production readiness is not claimed until Phase 16.

## Phase Status

| Phase | Status |
|---|---|
| 0 — Planning and architecture | Complete |
| 1 — Environment and solution setup | Complete |
| 2 — Core domain and database foundation | Complete |
| 3 — Application architecture | Awaiting approval |
| 4–16 | Not started |

See [docs/PHASE_TRACKER.md](docs/PHASE_TRACKER.md).

## License

Not specified yet.
