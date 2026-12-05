# Phase Tracker

**Current phase:** Phase 1 — complete, awaiting approval for Phase 2.
**Rule:** Only one phase is in progress at a time. The next phase starts only after the user writes: `PHASE X COMPLETED. PROCEED TO NEXT PHASE.`

## Status Legend

| Status | Meaning |
|---|---|
| Not started | No work done |
| In progress | Currently being implemented |
| Blocked | Waiting on a decision or external fix |
| Complete | Implemented, build verified, documented, awaiting/after user approval |
| Approved | User confirmed the phase and approved the next phase |

## Phase Board

| Phase | Name | Status | Started | Completed | Notes |
|---|---|---|---|---|---|
| 0 | Project planning and architecture | Complete | 2026-12-05 | 2026-12-05 | Documentation and design only; no application code |
| 1 | Environment and solution setup | Complete | 2026-12-05 | 2026-12-05 | Solution, projects, CPM, DI, Npgsql, status page, health endpoint, 2 passing tests |
| 2 | Core domain and database foundation | Not started | — | — | `InitialDomain` migration; database/role creation |
| 3 | Application architecture | Not started | — | — | Repositories, services, DTOs, logging |
| 4 | Frontend foundation | Not started | — | — | Layout, sidebar, shared components |
| 5 | Authentication and authorization | Not started | — | — | Identity, roles, permissions, seed admin |
| 6 | Department management | Not started | — | — | CRUD + validation |
| 7 | Designation management | Not started | — | — | CRUD + hierarchy |
| 8 | Employee management | Not started | — | — | CRUD, search, photo, documents |
| 9 | Dashboard | Not started | — | — | Statistics and charts |
| 10 | Attendance management | Not started | — | — | Check-in/out, corrections, reports |
| 11 | Leave management | Not started | — | — | Types, requests, balances, approvals |
| 12 | Payroll management | Not started | — | — | Components, structures, runs, payslips |
| 13 | Reporting and exports | Not started | — | — | CSV, Excel, PDF |
| 14 | Audit logs and system settings | Not started | — | — | Audit UI, login history, settings |
| 15 | Testing and quality assurance | Not started | — | — | Unit, integration, security tests |
| 16 | Production readiness | Not started | — | — | Deployment, backups, performance, security |

## Definition of Done (per phase)

A phase is complete only when all of the following are true:

1. Objectives were explained before implementation.
2. All planned files were created or modified.
3. `dotnet build` succeeds with no errors.
4. The phase was run against PostgreSQL (runtime verified), where applicable.
5. Manual test steps were executed and results recorded honestly.
6. Database changes are applied through an EF Core migration (if any).
7. No secrets were added to source control.
8. Documentation was updated:
   - `docs/PHASE_TRACKER.md`
   - `docs/PROJECT_OVERVIEW.md` (if scope changed)
   - `docs/ARCHITECTURE.md` (if architecture changed)
   - `docs/DATABASE_DESIGN.md` (if schema changed)
   - `docs/RUNNING_THE_APPLICATION.md` (if commands changed)
9. The completion report lists: implemented, build verified, runtime verified, manually tested, not yet tested.
10. The phase stops and waits for approval.

## Phase 0 Deliverables

- [x] Inspected the working directory and environment.
- [x] Verified .NET SDK 10, PostgreSQL service, EF tool status.
- [x] Chose the layered architecture and dependency rules.
- [x] Planned the solution and project structure.
- [x] Planned the database schema, relationships, constraints, and indexes.
- [x] Planned the module dependency order.
- [x] Planned routes and AJAX endpoints.
- [x] Created initial documentation.
- [x] Created this phase tracker.
- [ ] Phase 1 approval (waiting for the user).

## Phase 1 Deliverables

- [x] Verified .NET SDK 10.0.404 and runtime 10.0.15.
- [x] Verified PostgreSQL 14.7 server is accepting connections on `localhost:5432`.
- [x] Installed `dotnet-ef` 10.0.15 to match EF Core 10.
- [x] Created `EmployeeManagementSystem.sln` and five projects.
- [x] Configured project references and dependency direction.
- [x] Added `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `.gitignore`, `.editorconfig`.
- [x] Configured `AppDbContext`, Npgsql, snake_case naming, `DatabaseOptions`, `AddInfrastructure`, `AddApplication`.
- [x] Initialized user secrets for the Web project (connection string not set until Phase 2 credentials exist).
- [x] Built the solution with 0 warnings and 0 errors.
- [x] Ran the application and verified the Phase 1 status page and `/health`.
- [x] Added and passed two integration smoke tests.
- [x] Verified EF tooling resolves the Npgsql provider and migrations assembly.
- [ ] Authenticated app-level PostgreSQL connection (pending the Phase 2 role/database and password).
- [ ] Phase 2 approval (waiting for the user).

## Environment Snapshot (2026-12-05)

| Item | Value |
|---|---|
| .NET SDK | 10.0.404 (resolved through `global.json` 10.0.100 + `latestFeature`) |
| .NET runtimes | 6.0.35, 7.0.20, 8.0.10, 10.0.15 |
| PostgreSQL | 14.7 (`postgresql-x64-14`, running); 15 installed but not running |
| `psql` | Not on PATH; `C:\Program Files\PostgreSQL\14\bin\psql.exe` |
| `dotnet-ef` | 10.0.15 |
| Solution | `EmployeeManagementSystem.sln` (classic format) |
| Package management | Central Package Management in `Directory.Packages.props` |
| Repository | `main`; Phase 1 files uncommitted, no secrets committed |

## Confirmed Decisions (Phase 0)

The user approved Phase 0 without changes, so these decisions are confirmed for Phase 2:

1. Domain primary keys use `int` identity, with unique business codes. (Alternative: UUID/UUIDv7.)
2. Designations are global with a self-referencing hierarchy; department association is through employees.
3. Enums are stored as strings with check constraints.
4. Manager role is added alongside Administrator and Employee.
5. Manual mapping and DataAnnotations are used initially (no AutoMapper, no FluentValidation).
6. PDF export uses QuestPDF only after license confirmation in Phase 13; otherwise browser print-to-PDF.

## Changelog

| Date | Phase | Change |
|---|---|---|
| 2026-12-05 | 0 | Created project overview, architecture, database design, route plan, run guide, troubleshooting, phase tracker, and README |
| 2026-12-05 | 1 | Created solution/projects, CPM, DI/Npgsql foundation, status page, health endpoint, and smoke tests |
