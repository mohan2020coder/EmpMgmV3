# Phase Tracker

**Current phase:** Phase 4 — complete, awaiting approval for Phase 5.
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
| 2 | Core domain and database foundation | Complete | 2026-12-05 | 2026-12-05 | Entities, EF configurations, `Phase02_InitialDomain`, role/database created, schema and runtime connection verified |
| 3 | Application architecture | Complete | 2026-12-05 | 2026-12-05 | Paging/exceptions, DTOs/mapping, read-only services, EF repository/UoW, correlation and problem-details middleware, 25 passing tests |
| 4 | Frontend foundation | Complete | 2026-12-05 | 2026-12-05 | Admin shell, responsive sidebar, header/footer, breadcrumb, notifications, pagination partial, 25 passing tests |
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
- [x] Phase 1 approval received.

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
- [x] Authenticated app-level PostgreSQL connection verified in Phase 2 (role/database created, `/health` connected).
- [x] Phase 2 approval received.

## Phase 2 Deliverables

- [x] Added shared base types: `BaseEntity`, `AuditableEntity`, `ISoftDeletable`, `SoftDeletableEntity`.
- [x] Added `Gender`, `EmploymentType`, `EmploymentStatus`, and `AuditActionType` enums.
- [x] Added `Department`, `Designation`, `Employee`, and `AuditLog` entities.
- [x] Added EF Core configurations for all Phase 2 entities.
- [x] Added `DbSet` properties and the `employee_code_seq` sequence to `AppDbContext`.
- [x] Enforced snake_case naming, enum-to-string conversion, check constraints, indexes, partial unique indexes, soft-delete query filters, and `xmin` concurrency tokens.
- [x] Generated and reviewed migration `20261205100135_Phase02_InitialDomain`.
- [x] Created role `emp_app` and database `employee_management_db` without dropping existing objects.
- [x] Applied the migration successfully.
- [x] Verified tables, indexes, check constraints, and sequences through `psql`.
- [x] Verified authenticated application connectivity: `/health` returns `"database":"connected"` and `/` shows `Connected`.
- [x] Added two model-level integration tests; total test count is now 4 passing.
- [x] Phase 3 approval received.

## Phase 3 Deliverables

- [x] Added `PagedResult` and the shared exception hierarchy (`AppException`, `NotFoundException`, `ValidationException`, `ConflictException`, `ForbiddenException`).
- [x] Added repository, unit-of-work, transaction, current-user, and date/time abstractions to Core.
- [x] Added `PagedQuery`, feature query models, DTOs, and manual mapping extensions.
- [x] Added read-only department, designation, and employee services with search, filtering, paging, lookups, and not-found handling.
- [x] Added EF Core `EfRepository<T>`, `UnitOfWork`, `EfUnitOfWorkTransaction`, `CurrentUserService`, and `SystemDateTimeProvider`.
- [x] Registered application/infrastructure services and added the ASP.NET Core framework reference to Infrastructure.
- [x] Added correlation-ID and exception-handling middleware; registered `AddProblemDetails()`.
- [x] Added service, paging, middleware, and current-user tests; total test count is now 25 passing.
- [x] Verified runtime `/health` returns `{"status":"ok","database":"connected"}` and echoes `X-Correlation-ID`.
- [x] Updated Phase 3 documentation.
- [x] Phase 4 approval received.

## Phase 4 Deliverables

- [x] Created shared view models `BreadcrumbItemViewModel` and `PaginationViewModel`.
- [x] Replaced `_Layout.cshtml` with the admin shell: desktop sidebar, mobile offcanvas, header, content area, breadcrumb, notifications, and footer.
- [x] Added `_Sidebar.cshtml` with active-route highlighting and phase placeholders for Employees, Departments, and Designations.
- [x] Added `_Header.cshtml` (environment badge, page title/subtitle, user placeholder) and `_Footer.cshtml`.
- [x] Added `_Breadcrumb.cshtml`, `_Notifications.cshtml` (TempData success/error/warning/info), and `_Pagination.cshtml` (summary, Previous/Next, numbered pages).
- [x] Updated `_ViewImports.cshtml` for the shared view-model namespace and rebuilt `site.css` with the admin-shell styles.
- [x] Updated `HomeController` and `Home/Index.cshtml` to a Phase 4 dashboard/status page.
- [x] Removed the unused `_Topbar.cshtml` and `_Layout.cshtml.css` files.
- [x] Updated the application smoke test to expect the Phase 4 dashboard shell.
- [x] Verified `dotnet build` with 0 warnings and 0 errors and `dotnet test` with 25 passing.
- [x] Verified runtime: `/` renders the shell (sidebar, breadcrumb, notifications, footer) and `/health` returns `{"status":"ok","database":"connected"}` with `X-Correlation-ID` echoed.
- [x] Updated Phase 4 documentation.
- [ ] Phase 5 approval (waiting for the user).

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
| Database | `employee_management_db`, owned by `emp_app` |
| Applied migration | `20261205100135_Phase02_InitialDomain` |
| Database objects | `departments`, `designations`, `employees`, `audit_logs`, `__EFMigrationsHistory`, `employee_code_seq` |
| Connection secret | Stored in Web user secrets; never in source or logs |
| Repository | `main`; Phase 1–4 files uncommitted, no secrets committed |

## Confirmed Decisions (Phase 0)

The user approved Phase 0 without changes, so these decisions are confirmed for implementation:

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
| 2026-12-05 | 2 | Added domain entities and EF configurations, applied `Phase02_InitialDomain`, created the database/role, and verified authenticated connectivity |
| 2026-12-05 | 3 | Added paging/exceptions, DTOs/mapping, read-only services, EF repository/UoW, current-user/clock services, correlation and exception middleware, and 25 passing tests |
| 2026-12-05 | 4 | Added the admin layout, responsive sidebar, header/footer, breadcrumb, notifications, pagination partial, shared view models, and Phase 4 dashboard; 25 passing tests |
