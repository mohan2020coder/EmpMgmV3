# Architecture

## 1. Architectural Style

The application uses a **layered architecture with Clean Architecture dependency rules**:

```text
+---------------------------+
|  EmployeeManagement.Web   |  Presentation: MVC controllers, Razor views, view models,
|                           |  middleware, filters, extensions, Program.cs
+-------------+-------------+
              |
     +--------+---------+
     |                  |
     v                  v
+------------------+  +-------------------------+
| Application      |  | Infrastructure          |
| (use cases)      |  | (EF Core, Identity,     |
|                  |  |  repositories, storage) |
+--------+---------+  +------------+------------+
         |                         |
         v                         v
+------------------------------------------------+
|  EmployeeManagement.Core (domain)              |
|  entities, enums, constants, base types        |
+------------------------------------------------+
```

Dependency directions:

- `Core` -> nothing
- `Application` -> `Core`
- `Infrastructure` -> `Application`, `Core`
- `Web` -> `Application`, `Infrastructure`, `Core`
- `Tests` -> all projects under test

There is no circular dependency. Infrastructure implements application-facing interfaces; Application never references EF Core or ASP.NET Core MVC.

## 2. Why This Structure

| Project | Responsibility | Why separate |
|---|---|---|
| Core | Business nouns and rules that survive UI/database changes | Protects the domain from framework churn |
| Application | Use cases orchestrating domain + persistence abstractions | Keeps controllers thin and business logic testable |
| Infrastructure | Concrete technology: EF Core, Npgsql, Identity, files | Swappable and independently testable |
| Web | HTTP concerns and rendering | No business logic in controllers |
| Tests | Verification | Mirrors dependency rule: unit tests for Application/Core, integration tests for Infrastructure/Web |

This is slightly different from a pure "one folder per layer inside Web" approach: it prevents accidental coupling and makes the dependency direction visible in `.csproj` references. It is **not** overengineered: there are only four production projects and no generic repository-per-entity explosion.

## 3. Target Solution Structure

```text
EmpMgmV3/
|-- EmployeeManagementSystem.sln
|-- Directory.Build.props
|-- Directory.Packages.props
|-- README.md
|-- .gitignore
|
|-- EmployeeManagement.Core/
|   |-- Common/
|   |   |-- BaseEntity.cs
|   |   |-- AuditableEntity.cs
|   |   |-- ISoftDeletable.cs
|   |   |-- SoftDeletableEntity.cs
|   |   |-- PagedResult.cs
|   |   |-- Result.cs
|   |   `-- PaginationQuery.cs
|   |-- Constants/
|   |   |-- AppRoles.cs
|   |   |-- Permissions.cs
|   |   `-- AppConstants.cs
|   |-- Entities/
|   |   |-- Department.cs
|   |   |-- Designation.cs
|   |   |-- Employee.cs
|   |   |-- EmployeeDocument.cs
|   |   |-- DocumentCategory.cs
|   |   |-- AttendanceRecord.cs
|   |   |-- LeaveType.cs
|   |   |-- LeaveRequest.cs
|   |   |-- LeaveBalance.cs
|   |   |-- SalaryComponent.cs
|   |   |-- SalaryStructure.cs
|   |   |-- SalaryStructureLine.cs
|   |   |-- PayrollRun.cs
|   |   |-- Payslip.cs
|   |   |-- PayslipLine.cs
|   |   |-- AuditLog.cs
|   |   |-- LoginHistory.cs
|   |   |-- SystemSetting.cs
|   |   `-- Organization.cs
|   |-- Enums/
|   |   |-- Gender.cs
|   |   |-- EmploymentType.cs
|   |   |-- EmploymentStatus.cs
|   |   |-- AttendanceStatus.cs
|   |   |-- LeaveStatus.cs
|   |   |-- SalaryComponentType.cs
|   |   |-- PayrollStatus.cs
|   |   `-- AuditActionType.cs
|   |-- Exceptions/
|   |   |-- AppException.cs
|   |   |-- NotFoundException.cs
|   |   |-- ValidationException.cs
|   |   |-- ConflictException.cs
|   |   `-- ForbiddenException.cs
|   `-- Interfaces/
|       |-- IRepository.cs
|       |-- IUnitOfWork.cs
|       |-- IUnitOfWorkTransaction.cs
|       |-- ICurrentUserService.cs
|       `-- IDateTimeProvider.cs
|
|-- EmployeeManagement.Application/
|   |-- Common/
|   |   `-- Mappings/ (extension-method mapping classes)
|   |-- DTOs/
|   |   |-- Common/
|   |   |-- Auth/
|   |   |-- Employees/
|   |   |-- Departments/
|   |   |-- Designations/
|   |   |-- Attendance/
|   |   |-- Leave/
|   |   |-- Payroll/
|   |   |-- Documents/
|   |   |-- Reports/
|   |   |-- Audit/
|   |   `-- Settings/
|   |-- Interfaces/
|   |   |-- IAuthService.cs
|   |   |-- IUserService.cs
|   |   |-- IRoleService.cs
|   |   |-- IEmployeeService.cs
|   |   |-- IDepartmentService.cs
|   |   |-- IDesignationService.cs
|   |   |-- IAttendanceService.cs
|   |   |-- ILeaveService.cs
|   |   |-- IPayrollService.cs
|   |   |-- IDocumentService.cs
|   |   |-- IReportService.cs
|   |   |-- IAuditService.cs
|   |   |-- ISettingsService.cs
|   |   |-- IFileStorageService.cs
|   |   |-- IEmailSender.cs
|   |   `-- IUserDirectory.cs
|   |-- Services/
|   |   (implementations of the interfaces above)
|   |-- Validators/
|   |   (custom ValidationAttribute classes and reusable rules)
|   `-- Models/
|       (filter, sort, and query models used by services)
|
|-- EmployeeManagement.Infrastructure/
|   |-- Data/
|   |   |-- AppDbContext.cs
|   |   |-- Configurations/ (IEntityTypeConfiguration<T> per entity)
|   |   |-- Interceptors/
|   |   |   |-- AuditableEntityInterceptor.cs
|   |   |   `-- AuditLogInterceptor.cs
|   |   |-- Seeders/
|   |   |   |-- RoleSeeder.cs
|   |   |   |-- PermissionSeeder.cs
|   |   |   |-- AdminSeeder.cs
|   |   |   `-- SettingsSeeder.cs
|   |   `-- Migrations/
|   |-- Identity/
|   |   |-- ApplicationUser.cs
|   |   |-- ApplicationRole.cs
|   |   `-- PermissionAuthorizationHandler.cs
|   |-- Repositories/
|   |   |-- EfRepository.cs
|   |   |-- EfUnitOfWorkTransaction.cs
|   |   `-- UnitOfWork.cs
|   |-- Services/
|   |   |-- FileStorageService.cs
|   |   |-- SmtpEmailSender.cs
|   |   |-- DevelopmentEmailSender.cs
|   |   |-- CurrentUserService.cs
|   |   `-- SystemDateTimeProvider.cs
|   |-- QueryServices/
|   |   |-- DashboardQueryService.cs
|   |   `-- ReportQueryService.cs
|   `-- DependencyInjection.cs
|
|-- EmployeeManagement.Web/
|   |-- Controllers/
|   |-- Views/
|   |   |-- Shared/
|   |   |   |-- _Layout.cshtml
|   |   |   |-- _Sidebar.cshtml
|   |   |   |-- _Header.cshtml
|   |   |   |-- _Footer.cshtml
|   |   |   |-- _Breadcrumb.cshtml
|   |   |   |-- _Notifications.cshtml
|   |   |   |-- _Pagination.cshtml
|   |   |   `-- _ValidationScriptsPartial.cshtml
|   |   |-- Account/
|   |   |-- Dashboard/
|   |   |-- Employees/
|   |   |-- Departments/
|   |   |-- Designations/
|   |   |-- Attendance/
|   |   |-- Leave/
|   |   |-- Payroll/
|   |   |-- Documents/
|   |   |-- Reports/
|   |   |-- Audit/
|   |   |-- Settings/
|   |   `-- Home/
|   |-- ViewModels/
|   |   |-- Account/
|   |   |-- Employees/
|   |   `-- (one folder per feature)
|   |-- Middleware/
|   |   |-- CorrelationIdMiddleware.cs
|   |   |-- ExceptionHandlingMiddleware.cs
|   |   `-- SecurityHeadersMiddleware.cs
|   |-- Filters/
|   |   `-- (custom action filters, if needed)
|   |-- Extensions/
|   |   |-- ServiceCollectionExtensions.cs
|   |   `-- AuthorizationExtensions.cs
|   |-- wwwroot/
|   |   |-- css/
|   |   |-- js/
|   |   |-- lib/
|   |   `-- images/
|   |-- Program.cs
|   |-- appsettings.json
|   `-- appsettings.Development.json
|
|-- EmployeeManagement.Tests/
|   |-- Unit/
|   |-- Integration/
|   |-- Fakes/
|   `-- EmployeeManagement.Tests.csproj
|
`-- docs/
```

> The exact file list will grow per phase. This tree is the target shape. Phase 1 implements only the foundation shown in section 3.1.

## 3.1 Phase 1 Implementation Map

| Path | Purpose |
|---|---|
| `EmployeeManagementSystem.sln` | Classic solution (`.sln`) referencing all five projects |
| `global.json` | Pins SDK `10.0.100` with `latestFeature` roll-forward |
| `Directory.Build.props` | Nullable, implicit usings, latest C#, analyzers, deterministic builds |
| `Directory.Packages.props` | Central Package Management; one version per package |
| `EmployeeManagement.Core` | Empty project; domain types start in Phase 2 |
| `EmployeeManagement.Application/DependencyInjection.cs` | `AddApplication` composition root; services start in Phase 3 |
| `EmployeeManagement.Infrastructure/Data/AppDbContext.cs` | Empty `DbContext`; applies `IEntityTypeConfiguration<T>` from the assembly |
| `EmployeeManagement.Infrastructure/Data/DatabaseOptions.cs` | `CheckOnStartup`, `CheckTimeoutSeconds` options |
| `EmployeeManagement.Infrastructure/DependencyInjection.cs` | `AddInfrastructure`: Npgsql, snake_case naming, migrations assembly, options |
| `EmployeeManagement.Web/Program.cs` | DI composition, `/health`, startup DB check, `public partial class Program` |
| `EmployeeManagement.Web/Controllers/HomeController.cs` | Temporary setup page; shows DB status without failing startup |
| `EmployeeManagement.Web/ViewModels/PhaseStatusViewModel.cs` | Status page model |
| `EmployeeManagement.Web/Views/Home/Index.cshtml` | Temporary Phase 1 verification page |
| `EmployeeManagement.Tests/Integration/ApplicationSmokeTests.cs` | `WebApplicationFactory` smoke tests for `/` and `/health` |

Connections are registered in `AddInfrastructure`, but the connection string is read from configuration (user secrets in development). A non-secret local fallback lets the app start before the role and database exist. Authenticated connectivity is now verified after Phase 2.

## 3.2 Phase 2 Implementation Map

| Path | Purpose |
|---|---|
| `EmployeeManagement.Core/Common/` | `BaseEntity`, `AuditableEntity`, `ISoftDeletable`, `SoftDeletableEntity` |
| `EmployeeManagement.Core/Enums/` | `Gender`, `EmploymentType`, `EmploymentStatus`, `AuditActionType` |
| `EmployeeManagement.Core/Entities/Department.cs` | Department with optional head employee and soft delete |
| `EmployeeManagement.Core/Entities/Designation.cs` | Self-referencing designation hierarchy |
| `EmployeeManagement.Core/Entities/Employee.cs` | Employee demographics, organization links, manager, salary, status |
| `EmployeeManagement.Core/Entities/AuditLog.cs` | Append-only audit table entity |
| `EmployeeManagement.Infrastructure/Data/Configurations/` | Table mapping, constraints, indexes, relationships, query filters, `xmin` |
| `EmployeeManagement.Infrastructure/Data/AppDbContext.cs` | `DbSet`s, configuration discovery, `employee_code_seq` |
| `EmployeeManagement.Infrastructure/Data/Migrations/` | `Phase02_InitialDomain` migration and model snapshot |
| `scripts/Initialize-Phase2Database.ps1` | Idempotent role/database/secrets/migration setup helper |

Design choices implemented in Phase 2:

- Primary keys are `int` identity columns; `audit_logs.id` is `bigint`.
- Enums use `HasConversion<string>()` with explicit check constraints.
- Money uses `numeric(18,2)` via `HasPrecision(18, 2)`.
- Soft-deletable entities use global query filters; `AuditLog` has no soft delete.
- Mutable entities use the Npgsql `xmin` system column as a concurrency token.
- Department-head and employee-department relationships form an intentional cycle; the migration adds the department-head FK after both tables exist.
- The application role owns the database but is not a superuser.

## 3.3 Phase 3 Implementation Map

| Path | Purpose |
|---|---|
| `EmployeeManagement.Core/Common/PagedResult.cs` | Validated paging result shared by repositories and services |
| `EmployeeManagement.Core/Exceptions/` | `AppException`, `NotFoundException`, `ValidationException`, `ConflictException`, `ForbiddenException` |
| `EmployeeManagement.Core/Interfaces/` | `IRepository<T>`, `IUnitOfWork`, `IUnitOfWorkTransaction`, `ICurrentUserService`, `IDateTimeProvider` |
| `EmployeeManagement.Application/Models/` | `PagedQuery` normalization plus department, designation, and employee query models |
| `EmployeeManagement.Application/DTOs/` | `LookupDto`, `DepartmentDto`, `DesignationDto`, `EmployeeDto` (no salary field) |
| `EmployeeManagement.Application/Common/Mappings/` | Explicit `ToDto`/`ToDisplayName` extension mappings |
| `EmployeeManagement.Application/Interfaces/` | Read-only service contracts for departments, designations, and employees |
| `EmployeeManagement.Application/Services/` | Paged/search/filter/lookup services using `IUnitOfWork` and `ILogger<T>` |
| `EmployeeManagement.Infrastructure/Repositories/` | `EfRepository<T>`, `UnitOfWork`, `EfUnitOfWorkTransaction` |
| `EmployeeManagement.Infrastructure/Services/` | `CurrentUserService` and `SystemDateTimeProvider` |
| `EmployeeManagement.Web/Middleware/CorrelationIdMiddleware.cs` | Reuses/sanitizes `X-Correlation-ID`, updates `TraceIdentifier`, and adds a logging scope |
| `EmployeeManagement.Web/Middleware/ExceptionHandlingMiddleware.cs` | Maps known exceptions to problem details; hides unexpected details in production |
| `EmployeeManagement.Tests/Fakes/` | In-memory repository and unit of work for service tests |
| `EmployeeManagement.Tests/Unit/` | Paging, service, middleware, and current-user tests |

Phase 3 is intentionally read-only. It adds no controllers, views, CRUD operations, authentication, or database migration. Services return DTOs and never expose entities to Web.

Middleware order is:

```text
CorrelationIdMiddleware
  -> ExceptionHandlingMiddleware
  -> development exception page / HSTS / HTTPS / routing / authorization / endpoints
```

`AddProblemDetails()` is registered because `Results.Problem(...)` resolves `IProblemDetailsService` when it executes.

## 3.4 Phase 4 Implementation Map

| Path | Purpose |
|---|---|
| `EmployeeManagement.Web/Views/Shared/_Layout.cshtml` | Admin shell: desktop sidebar, mobile offcanvas, header, breadcrumb, notifications, content, footer |
| `EmployeeManagement.Web/Views/Shared/_Sidebar.cshtml` | Primary navigation with active-route highlighting and disabled phase placeholders |
| `EmployeeManagement.Web/Views/Shared/_Header.cshtml` | Environment badge, page title/subtitle, and user placeholder (auth arrives in Phase 5) |
| `EmployeeManagement.Web/Views/Shared/_Footer.cshtml` | Footer with phase label and UTC year |
| `EmployeeManagement.Web/Views/Shared/_Breadcrumb.cshtml` | Renders `ViewData["Breadcrumbs"]` with a safe Home/current fallback |
| `EmployeeManagement.Web/Views/Shared/_Notifications.cshtml` | TempData-driven success/error/warning/info alerts |
| `EmployeeManagement.Web/Views/Shared/_Pagination.cshtml` | Summary plus Previous/Next and numbered links built from route values |
| `EmployeeManagement.Web/ViewModels/Shared/` | `BreadcrumbItemViewModel` and `PaginationViewModel` |
| `EmployeeManagement.Web/wwwroot/css/site.css` | Admin-shell styling (sidebar, topbar, cards, breadcrumb, alerts, pagination) |
| `EmployeeManagement.Web/Controllers/HomeController.cs` / `Views/Home/Index.cshtml` | Phase 4 dashboard/status page |
| `EmployeeManagement.Tests/Integration/ApplicationSmokeTests.cs` | Smoke test updated to assert the Phase 4 dashboard shell |

Phase 4 is presentation-only: no new routes, database changes, business modules, or authentication. The layout uses Bootstrap's offcanvas for mobile navigation and renders shared partials so later feature views only supply their title, breadcrumbs, and body.

## 4. Request Lifecycle

### 4.1 GET request (read)

```text
Browser
  -> Kestrel / ASP.NET Core pipeline
  -> HTTPS redirection, static files, routing, authentication, authorization
  -> EmployeesController.Index(filter, page, ct)
  -> IEmployeeService.GetPagedAsync(query, ct)          [Application]
  -> IUnitOfWork.Employees.GetPagedAsync(spec, ct)      [Core contract]
  -> EfRepository<Employee>.Query()                      [Infrastructure]
  -> AppDbContext.Employees.AsNoTracking()...           [EF Core]
  -> Npgsql generates parameterized SQL
  -> PostgreSQL executes and returns rows
  -> EF materializes entities
  -> Repository returns PagedResult<Employee>
  -> Application maps entities to EmployeeListItemDto
  -> Controller maps DTOs to EmployeeListViewModel
  -> Razor view renders HTML
  -> Browser receives HTML
```

Key rules:
- Controllers do not query the database directly.
- Razor views do not query the database.
- Application services do not reference `DbContext`.
- DTOs cross the Application boundary; ViewModels cross the Web boundary.

### 4.2 POST request (write)

```text
Browser form (includes antiforgery token)
  -> POST /Employees/Create
  -> Authentication + permission policy
  -> Anti-forgery validation
  -> Model binding + DataAnnotations
  -> Controller checks ModelState
  -> IEmployeeService.CreateAsync(dto, ct)
  -> Business validation (unique code/email, department/designation existence, manager not self)
  -> IUnitOfWork.BeginTransactionAsync()
  -> Repository.Add(entity)
  -> UnitOfWork.SaveChangesAsync()
       -> AuditableEntityInterceptor sets CreatedAtUtc/CreatedBy
       -> AuditLogInterceptor writes old/new JSON for audited entities
  -> Commit
  -> TempData success message
  -> RedirectToAction (Post/Redirect/Get)
  -> Browser follows redirect, shows success toast
```

On failure:
- Domain exceptions (`NotFoundException`, `ConflictException`, `ValidationException`) are thrown.
- A global exception middleware maps them to a friendly error page or JSON response.
- Unexpected exceptions are logged with a correlation ID and hidden from the user.

## 5. Dependency Injection Plan

Registration lives in `Program.cs` plus `AddApplication()` and `AddInfrastructure()` extension methods. Phase 3 registers `AppDbContext`, Npgsql, snake_case naming, `DatabaseOptions`, the generic repository, unit of work, current-user/clock services, and the three read-only application services. `AddApplication()` registers feature services; `AddInfrastructure()` registers persistence and request-context implementations.

| Service | Lifetime | Reason |
|---|---|---|
| `AppDbContext` | Scoped | One unit of work per request |
| `IUnitOfWork` / `UnitOfWork` | Scoped | Shares the request's `DbContext` |
| `IRepository<T>` / `EfRepository<T>` | Scoped | Shares the request's `DbContext` |
| Application services (`IEmployeeService`, ...) | Scoped | Stateless per request; depend on scoped repositories |
| `IFileStorageService` | Singleton or Scoped | Stateless local storage; Scoped is safer if it uses request context |
| `ICurrentUserService` | Scoped | Reads `HttpContext.User` through `IHttpContextAccessor` |
| `TimeProvider` | Singleton | System clock abstraction |
| `IDateTimeProvider` | Singleton | Wraps `TimeProvider`; testable clock |
| `IEmailSender` | Scoped | Depends on configuration/logger |
| EF Core interceptors | Scoped | Depend on current user and time provider |
| `IPermissionHandler` / authorization handler | Scoped | Uses `DbContext`/claims |

Rule of thumb: **Scoped for anything that touches the request or `DbContext`; Singleton only for stateless, thread-safe services.**

## 6. Cross-Cutting Concerns

| Concern | Implementation | Location |
|---|---|---|
| Validation | DataAnnotations + custom `ValidationAttribute` + service-level business validation | ViewModels, validators, services |
| Exception handling | `ExceptionHandlingMiddleware` maps known exceptions to `application/problem+json`; logs unknown ones; hides details in production | Web/Middleware |
| Logging | `ILogger<T>` structured logging; `X-Correlation-ID` scope per request; no sensitive data | All layers via abstractions |
| Auditing | SaveChanges interceptors set audit fields and write `AuditLog` rows | Infrastructure |
| Soft delete | `ISoftDeletable`, global query filters, explicit `IgnoreQueryFilters()` only in admin/audit contexts | Core + Infrastructure |
| Transactions | `IUnitOfWork.BeginTransactionAsync()` for multi-step writes (leave approval, payroll) | Application + Infrastructure |
| Concurrency | PostgreSQL `xmin` concurrency token on mutable entities; friendly conflict message | Infrastructure |
| Time | Store UTC (`timestamptz`); convert for display using `SystemSetting.TimeZoneId` | Infrastructure/Web |
| Security headers | `SecurityHeadersMiddleware` (CSP, X-Content-Type-Options, Referrer-Policy, frame policy) | Web |
| Anti-forgery | `[ValidateAntiForgeryToken]` / global auto-validation for unsafe methods | Web |
| File safety | Extension + MIME + magic-byte + size validation; random stored names; storage outside `wwwroot` | Application + Infrastructure |
| Pagination | Server-side `Skip/Take`, bounded page size | Application + Web |
| Configuration | Strongly typed options + user secrets / environment variables | Web + Infrastructure |

## 7. Security Architecture

1. **Authentication** — ASP.NET Core Identity with cookie authentication. Password hashing is handled by Identity (PBKDF2). Account lockout after repeated failures.
2. **Authorization** — permission-based policies. Permissions are constants (`employees.create`, `payroll.process`, ...) stored as role claims. `[Authorize(Policy = Permissions.Employees.Create)]` or a custom `[HasPermission]` attribute. Admin has all permissions; Manager and Employee receive narrower sets.
3. **CSRF** — anti-forgery tokens on all POST/PUT/DELETE forms and AJAX requests.
4. **Mass assignment** — explicit DTOs and ViewModels; `[Bind]` is avoided; entities are never bound directly from requests.
5. **Overposting / IDOR** — every detail/edit/delete action re-checks ownership or permission on the server.
6. **File uploads** — allow-list, size limit, content sniffing, random stored names, no direct static access, authorized download endpoint, audit logging.
7. **Secrets** — connection strings and seed passwords in user secrets (development) or environment variables (production). Never in `appsettings.json`.
8. **Transport** — HTTPS redirection and HSTS in production.
9. **Logging** — never log passwords, tokens, full connection strings, or document contents.
10. **Database** — parameterized queries via EF Core; least-privileged application database user.

## 8. Design Decisions and Trade-offs

### 8.1 Project layout: four production projects
- **Chosen:** Core, Application, Infrastructure, Web.
- **Why:** Clear dependency direction and testability without excessive ceremony.
- **Alternative:** Single Web project with folders. Simpler initially, but business logic and EF Core tend to leak into controllers/views as the app grows.

### 8.2 Manual mapping instead of AutoMapper
- **Chosen:** explicit extension methods (`ToDto`, `ToEntity`, `ApplyTo`).
- **Why:** mapping is visible, compile-time checked, no runtime configuration errors, no extra dependency or licensing uncertainty.
- **Alternative:** AutoMapper. Convenient for very large models, but currently has licensing/commercial considerations and hides mapping mistakes.

### 8.3 DataAnnotations instead of FluentValidation (initially)
- **Chosen:** DataAnnotations for form rules, custom attributes for reusable rules, service-level checks for business rules.
- **Why:** built into ASP.NET Core; zero dependencies; teaches model binding and validation.
- **Alternative:** FluentValidation. Better for complex conditional rules; can be introduced later without changing the architecture. The `Validators` folder is reserved for either custom attributes or a later FluentValidation integration.

### 8.4 Integer primary keys for domain tables
- **Chosen:** `int` identity primary keys + unique business codes (`employee_code`, `department_code`, `designation_code`).
- **Why:** simpler to learn, smaller indexes, readable URLs and logs, straightforward EF relationships.
- **Alternative:** `uuid`/UUIDv7. Better for distributed inserts and offline generation, but longer URLs and more complex debugging for a learning project. Can be revised before Phase 2 if requested.

### 8.5 Enums stored as strings
- **Chosen:** EF Core `HasConversion<string>()` with a bounded length and check constraint.
- **Why:** readable in pgAdmin and SQL reports; reordering enum values does not corrupt data.
- **Trade-off:** slightly larger indexes than integers. Acceptable at this scale.

### 8.6 snake_case database naming
- **Chosen:** `EFCore.NamingConventions` (`UseSnakeCaseNamingConvention()`), producing `employees`, `employee_code`, `asp_net_users`.
- **Why:** idiomatic PostgreSQL; avoids quoted PascalCase identifiers.
- **Fallback:** if the package lags EF Core 10 support, configure table/column names explicitly in `IEntityTypeConfiguration` classes. Package resolution is confirmed (`EFCore.NamingConventions` 10.0.1); generated SQL names are verified with the first migration in Phase 2.

### 8.7 Soft delete with global query filters
- **Chosen:** `is_deleted`, `deleted_at_utc`, `deleted_by` on master and document entities, global query filters.
- **Why:** preserves history, prevents broken foreign keys, supports reporting on removed records.
- **Not soft-deleted:** audit logs, login history, attendance and payroll records (immutable/financial history); corrections are separate audited actions.

### 8.8 Identity tables use string keys
- **Chosen:** default `IdentityUser`/`IdentityRole` string keys.
- **Why:** avoids generic-type noise across the whole Identity stack; an employee references a user by string `user_id`.
- **Alternative:** `IdentityUser<int>`. Possible, but every Identity service, manager, and store becomes generic, which distracts from the business code.

### 8.9 Permissions as role claims
- **Chosen:** permission constants stored as `asp_net_role_claims` (`claim_type = "permission"`), enforced by policies.
- **Why:** the requirement asks for permission management; roles become editable bundles of permissions.
- **Alternative:** `[Authorize(Roles = "Admin")]` everywhere. Simpler but rigid and does not satisfy permission management.

### 8.10 Central Package Management
- **Chosen:** `Directory.Packages.props` with versions; `Directory.Build.props` for shared compiler settings.
- **Why:** one place to control package versions across five projects; avoids version drift.
- **Trade-off:** one more concept to learn, introduced in Phase 1 with explanation.

### 8.11 Charts and exports
- **Charts:** Chart.js (client-side) with data supplied by controller endpoints. No server-side chart rendering.
- **Excel:** ClosedXML (MIT).
- **PDF:** QuestPDF (Community license) only after confirming license suitability; otherwise browser print-to-PDF is the fallback. Decision finalized in Phase 13.

## 9. Entity and Service Design Conventions

- Entities are POCOs with behavior only where it is natural (e.g., `Employee.FullName` computed property). No EF Core attributes in Core; configurations live in Infrastructure.
- Repository interface is generic (`IRepository<T>`) plus targeted query methods on `IUnitOfWork` where a generic method would be awkward.
- Application services return DTOs, never entities, to Web.
- Web ViewModels are shaped for the screen; they are not reused as DTOs.
- Every async method that touches I/O accepts a `CancellationToken`.
- Queries for lists use projection (`Select`) to DTOs where possible to avoid loading unnecessary columns.
- Writes go through `IUnitOfWork.SaveChangesAsync()`; services never call `DbContext` directly.

## 10. Error Handling and Logging

- Known domain errors: `NotFoundException` (404), `ValidationException` (400 + errors), `ConflictException` (409), `ForbiddenException` (403).
- Unexpected errors: logged at `Error` with correlation ID; production returns a generic 500 problem response.
- Phase 3 writes problem details as `application/problem+json` with `traceId`; validation errors are included in an `errors` extension. HTML error pages and AJAX-specific envelopes can be added in later phases.
- Correlation ID comes from a valid incoming `X-Correlation-ID` (maximum 128 characters, no control characters), otherwise the ASP.NET Core trace identifier. It is added to logs and the response header.
- Development rethrows unexpected exceptions when the response has not started; production hides them.
- Log levels: `Information` for business milestones, `Warning` for rejected operations, `Error` for failures.

## 11. Testing Strategy

| Level | Scope | Tools |
|---|---|---|
| Unit | Application services, validators, mapping, calculation logic (payroll, leave days, late detection) | xUnit, Moq/NSubstitute |
| Integration | Repositories + PostgreSQL, migrations, Identity flows, authorization policies | xUnit, `WebApplicationFactory`, dedicated test database |
| UI smoke | Critical pages render and forms post | `WebApplicationFactory` + AngleSharp (optional) |
| Manual | Phase acceptance scripts with expected outputs | Documented per phase |

Test database rule: use a separate database (`employee_management_test_db`), apply migrations, and reset data between tests. `EnsureCreated()` is not used, matching production migration behavior.

Phase 1 added two `WebApplicationFactory` smoke tests. Phase 2 added two model tests that inspect the EF Core design-time model (table/column names, constraints, indexes, sequence, concurrency token, query filters). Phase 3 added 21 tests: paging normalization, department/employee service behavior, correlation and exception middleware, and current-user claims. Phase 4 updated the `/` smoke assertion to the Phase 4 dashboard shell. The suite remains at **25 passing tests**, all without a live database. Future integration tests that touch PostgreSQL will use the dedicated test database.

## 12. Coding Conventions

- Nullable reference types enabled; no `!` suppressions unless justified.
- Async suffix on asynchronous methods (`GetByIdAsync`).
- `sealed` on classes not designed for inheritance (services, controllers).
- One public type per file; file name matches type name.
- No business logic in controllers; controllers orchestrate and map.
- No SQL strings in application code; EF Core LINQ only (raw SQL only with a documented reason).
- Comments explain *why*, not *what*; XML docs for public application interfaces where valuable.
- Consistent naming: `employee_management_db`, `EmployeeManagement.*`, snake_case tables, camelCase JSON.
