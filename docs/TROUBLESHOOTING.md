# Troubleshooting

This guide lists errors likely to appear in this project and how to diagnose them. Add new entries when a real issue is resolved.

## 1. Environment and Tooling

### `psql : The term 'psql' is not recognized`
**Cause:** PostgreSQL's `bin` directory is not on `PATH`.
**Fix (current terminal only):**
```powershell
$env:Path += ";C:\Program Files\PostgreSQL\14\bin"
psql --version
```
Or use the full path:
```powershell
& "C:\Program Files\PostgreSQL\14\bin\psql.exe" --version
```

### `pg_isready` is not recognized
Same cause as above. Add the `bin` directory or use the full path:
```powershell
& "C:\Program Files\PostgreSQL\14\bin\pg_isready.exe" -h localhost -p 5432
```

### PostgreSQL is not running
```powershell
Get-Service -Name "postgresql*"
Start-Service -Name "postgresql-x64-14"
```
If it fails to start, check the Windows Event Viewer and `C:\Program Files\PostgreSQL\14\data\log\`.

### `could not connect to server: Connection refused`
**Cause:** wrong host/port, service stopped, or another PostgreSQL version/port.
**Fix:**
```powershell
pg_isready -h localhost -p 5432
netstat -ano | Select-String ":5432"
```
Confirm the connection string uses `Host=localhost;Port=5432`.

### `password authentication failed for user "emp_app"`
**Cause:** wrong password, the role does not exist, or `pg_hba.conf` requires a different auth method.
**Fix:**
1. Check user secrets: `dotnet user-secrets list --project EmployeeManagement.Web`.
2. Reset the role password as `postgres`:
   ```sql
   ALTER ROLE emp_app WITH PASSWORD 'NEW_STRONG_PASSWORD';
   ```
3. Update the user secret with the new password.
4. Ensure `pg_hba.conf` has a `scram-sha-256` (or `md5`) line for `host all all 127.0.0.1/32`.

### `FATAL: database "employee_management_db" does not exist`
Create it as the superuser:
```sql
CREATE DATABASE employee_management_db OWNER emp_app;
```

### `dotnet-ef` is not recognized / `dotnet : Could not execute because the specified command or file was not found`
```powershell
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
dotnet ef --version
```
Close and reopen the terminal if `~/.dotnet/tools` was just added to `PATH`. Verify:
```powershell
$env:Path -split ";" | Select-String "dotnet\\tools"
```

### The EF tool version does not match EF Core 10
The project uses global tool **10.0.15**. `dotnet tool update --version 10.0.15` will not downgrade an installed 11.x tool; uninstall first:
```powershell
dotnet tool uninstall --global dotnet-ef
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef --version
```
If `dotnet ef` fails with a missing `Microsoft.NETCore.App` 11.x framework, the tool is too new for the installed runtimes. Install the matching 10.x tool as above.

### `dotnet new sln` creates `EmployeeManagementSystem.slnx`
.NET 10 defaults to the XML `.slnx` format. This repository uses a classic `.sln`. Create it with:
```powershell
dotnet new sln -n EmployeeManagementSystem -f sln
```
Adding a `.slnx` while tools expect `.sln` causes "solution file not found" errors. Use the extension of the file that actually exists.

### `The framework 'Microsoft.AspNetCore.App', version '10.0.x' was not found`
Install the .NET 10 SDK/runtime. Verify:
```powershell
dotnet --list-sdks
dotnet --list-runtimes
```

### `NETSDK1045: The current .NET SDK does not support targeting .NET 10`
A `global.json` may pin an older SDK. Check `global.json` and ensure `dotnet --version` reports 10.x.

### `[System.Security.Cryptography.RandomNumberGenerator] does not contain a method named 'Fill'`
**Cause:** `RandomNumberGenerator.Fill` is a .NET Core API, but Windows PowerShell 5.1 runs on .NET Framework.
**Fix:** use an instance:
```powershell
$bytes = New-Object byte[] 24
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
```
The Phase 2 setup script uses this compatible form.

### `CREATE DATABASE cannot run inside a transaction block`
**Cause:** `CREATE DATABASE` was placed inside a `DO $$ ... $$` block or another transaction.
**Fix:** run `CREATE DATABASE employee_management_db OWNER emp_app;` as its own statement. The setup script runs it separately and only when the database is absent.

## 2. NuGet and Build

### `NU1101: Unable to find package ...`
**Cause:** package name typo, unavailable version, or a private feed is configured.
**Fix:** check the package name, remove a pinned version to install the latest compatible, and verify `dotnet nuget list source`.

### Package version conflicts across projects
Central Package Management (`Directory.Packages.props`) is used. Change the version once there, not per project. Do not mix `PackageReference Version=` with CPM.

### `NU1008: Projects that use central package version management should not define the version on the PackageReference`
**Cause:** a `<PackageReference Include="..." Version="..." />` was added while `Directory.Packages.props` is active.
**Fix:** remove `Version=` from the project file; keep the single version in `Directory.Packages.props`. To override one project intentionally, use `VersionOverride` (document why).

### `NU1010` / package listed in `Directory.Packages.props` but not used
Unused central versions are allowed but clutter the file. Remove unused entries, or add the `PackageReference` to the project that needs them. Run `dotnet list EmployeeManagementSystem.sln package` to see what actually resolves.

### `Build FAILED` with nullable warnings/errors
Nullable reference types are enabled. Fix the nullability rather than adding `!` everywhere. Use `ArgumentNullException.ThrowIfNull` at public boundaries.

### `The process cannot access the file ... because it is being used by another process`
Stop any running `dotnet run` / `dotnet watch` / IIS Express process, then rebuild:
```powershell
Get-Process dotnet,EmployeeManagement.Web -ErrorAction SilentlyContinue | Stop-Process -Force
```
The lock is usually held by `EmployeeManagement.Web` (not just the `dotnet` host). Verify with `Get-Process EmployeeManagement.Web` and stop that PID before rebuilding.

## 3. EF Core and Migrations

### `Your startup project 'EmployeeManagement.Web' doesn't reference Microsoft.EntityFrameworkCore.Design`
The EF tools need the Design package **in the startup project** (not only in Infrastructure):
```powershell
dotnet add EmployeeManagement.Web/EmployeeManagement.Web.csproj package Microsoft.EntityFrameworkCore.Design
```
Keep `PrivateAssets="all"` so the design-time package does not flow to consumers or production output.

### `Unable to create a 'DbContext' of type ...`
**Cause:** the tool cannot build the startup project or resolve the connection string.
**Fix:** run with explicit projects from the solution root:
```powershell
dotnet ef database update `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web
```
Ensure `Microsoft.EntityFrameworkCore.Design` is referenced by the startup project or the migrations project, and that user secrets belong to the **startup** project (`EmployeeManagement.Web`).

### `Pending model changes` / model and database are out of sync
Create and apply a migration; do not delete the database:
```powershell
dotnet ef migrations add DescriptiveName `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web
dotnet ef database update `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web
```
If the pending change is unexpected, inspect the generated migration before applying it.

### `relation "..." already exists`
**Cause:** the database has objects not tracked by migrations (for example, created manually or by `EnsureCreated()`), or migrations were applied out of order.
**Fix:** compare `\dt` with `"__EFMigrationsHistory"`, then add a corrective migration. **Do not drop the database.** If this is a disposable local database created during development and it contains no data, a controlled reset is acceptable only with explicit approval.

### `column "..." of relation "..." does not exist`
A migration was not applied. Run `dotnet ef database update` with the correct startup project. Restart the app after updating.

### `dotnet ef migrations remove` fails
The migration has been applied to the database. Either revert the database to the previous migration (development only) or add a new corrective migration. Never hand-edit applied migration files.

### `The migration was generated in the wrong folder`
Use `--output-dir Data/Migrations` and verify the project flags. Do not move migration files manually after they are applied.

### `Npgsql: Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone'`
**Cause:** sending a `DateTime` without UTC kind to a `timestamptz` column.
**Fix:** store UTC. Use `DateTime.UtcNow` or `TimeProvider.GetUtcNow()`, and convert display values explicitly using the configured time zone. Prefer `DateTimeOffset` where it clarifies intent.

### `Npgsql: Cannot write DateTime with Kind=Local ...`
Same as above. Call `.ToUniversalTime()` at the boundary or keep all stored values in UTC.

### `DbUpdateConcurrencyException`
**Cause:** another user changed the row (`xmin` concurrency token).
**Fix:** the application should reload and show "The record was modified by another user. Reload and try again." Do not silently retry a financial or leave-balance write.

### `'NpgsqlEntityFrameworkCorePostgreSQLOptionsBuilder' does not contain a definition for 'UseXminAsConcurrencyToken'`
**Cause:** Npgsql 10.0.4 does not expose that helper.
**Fix:** map the system column explicitly:
```csharp
builder.Property<uint>("xmin").IsRowVersion();
```
The migration generator intentionally omits `xmin` from `CREATE TABLE`; PostgreSQL already provides it. If a generated migration contains `AddColumn<uint>("xmin", ...)`, delete that operation and regenerate or correct the migration before applying it.

### Check constraints are missing from the runtime model
**Cause:** EF Core 10 uses a read-optimized runtime model that does not carry all design-time metadata.
**Fix:** inspect `dbContext.GetService<IDesignTimeModel>().Model` in tests or design-time code. Use `GetDeclaredQueryFilters()` rather than the obsolete `GetQueryFilter()`.

### A soft-deleted department/designation/employee still appears, or a related row disappears
**Cause:** global query filters apply to `Department`, `Designation`, and `Employee`, including required navigations.
**Fix:** use `IgnoreQueryFilters()` only in explicit administrative queries, and review required relationships before filtering. Business listings should use the filtered sets; restore/audit screens should opt in deliberately.

### `duplicate key value violates unique constraint "ux_employees_email"`
**Cause:** duplicate business data.
**Fix:** the service maps PostgreSQL unique violations to a friendly validation message. Check the form; normalize email to lowercase before saving. Never swallow the database constraint.

### `check constraint "ck_..." violated`
**Cause:** invalid enum value, negative money, end date before start date, etc.
**Fix:** validate in the application first; treat the database constraint as the final safety net. Add the missing validation rule and a test.

### Foreign key violation when deleting a department/designation
**Cause:** employees still reference it (ON DELETE RESTRICT).
**Fix:** deactivate (soft delete) the department/designation or reassign employees first. Never hard-delete referenced master data.

## 4. Application Runtime

### `Failed to bind to address https://localhost:... address already in use`
```powershell
netstat -ano | Select-String ":5001"
```
Stop the process using the port, or run on another port:
```powershell
dotnet run --project EmployeeManagement.Web --urls "https://localhost:5002;http://localhost:5003"
```

### `Failed to determine the https port for redirect`
**Cause:** the app is running with only the HTTP profile, but `UseHttpsRedirection()` is enabled.
**Fix:** run the `https` launch profile (default with `dotnet run` in this project), pass `--urls "https://localhost:7159;http://localhost:5154"`, or set `ASPNETCORE_HTTPS_PORT`. The warning is harmless for an HTTP-only local check.

### `PostgreSQL connection string is not configured` warning on startup
**Cause:** the `ConnectionStrings:DefaultConnection` user secret is missing (or belongs to a different project/`UserSecretsId`). The app still starts by design so the status page and `/health` remain available.
**Fix:**
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" `
  "Host=localhost;Port=5432;Database=employee_management_db;Username=emp_app;Password=YOUR_PASSWORD" `
  --project EmployeeManagement.Web
```
Phase 2 normally sets this through `scripts/Initialize-Phase2Database.ps1`. `/health` changes from `not-configured` to `connected` when the credentials work. Do not add the password to `appsettings.json`.

### `password authentication failed for user "postgres"` while running the setup script
The script prompts for the **superuser** password, not the application password. Use the password chosen when PostgreSQL 14 was installed. If it is unknown, reset it through `pg_hba.conf` `trust` for localhost, restart the service, run `ALTER ROLE postgres PASSWORD '...'`, then restore `md5`/`scram-sha-256` and restart again. Do not leave `trust` enabled.

### `/health` returns 503 with `"database":"unavailable"`
The connection string exists but the server/database cannot be reached. Verify the service, port, database name, role, password, and `pg_hba.conf`. The message is intentionally generic; check the application log for the exception.

### Browser warns about an invalid HTTPS certificate
```powershell
dotnet dev-certs https --trust
```
Restart the browser. In corporate environments, certificate trust may be managed by IT.

### `HTTP Error 500.30 - ASP.NET Core app failed to start`
Read the console output and the application logs first. Common causes: missing connection string, failed migration, or a DI registration error. Enable detailed errors only in Development:
```json
"DetailedErrors": true
```
Never enable detailed errors in production.

### `InvalidOperationException: Unable to resolve service for type ...`
A DI registration is missing. Register the interface/implementation in `Program.cs` or the relevant `DependencyInjection` extension. Check lifetimes: a Singleton cannot depend on a Scoped service.

### `No service for type 'EmployeeManagement.Core.Interfaces.IRepository...'`
**Cause:** the generic repository or unit of work was not registered, or `AddInfrastructure(builder.Configuration)` is missing from `Program.cs`.
**Fix:** keep both `builder.Services.AddApplication();` and `builder.Services.AddInfrastructure(builder.Configuration);`. `AddInfrastructure` registers `IUnitOfWork`, `IRepository<>`, `ICurrentUserService`, and `IDateTimeProvider`.

### `Cannot consume scoped service ... from singleton`
**Cause:** a singleton (for example a custom cache or hosted service) depends on `IUnitOfWork`, `AppDbContext`, or another scoped service.
**Fix:** resolve scoped services inside `CreateAsyncScope()`/`CreateScope()` rather than capturing them in a singleton. `IUnitOfWork`, repositories, `AppDbContext`, and application services are scoped.

### `No service for type 'Microsoft.AspNetCore.Http.IProblemDetailsService'`
**Cause:** `Results.Problem(...)` was executed without `AddProblemDetails()`, or a unit test built a bare `DefaultHttpContext` without request services.
**Fix:** register `builder.Services.AddProblemDetails();` in `Program.cs`. In middleware unit tests, set `context.RequestServices` with `AddLogging()` and `AddProblemDetails()`.

### `X-Correlation-ID` response header is missing
**Cause:** `CorrelationIdMiddleware` is not in the pipeline, or it runs after an exception/terminal middleware.
**Fix:** register it before exception handling:
```csharp
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
```
The app reuses a valid incoming header (maximum 128 characters, no control characters) and otherwise uses the ASP.NET Core trace identifier.

### User secrets are not picked up
- Secrets are loaded for the **startup project**, which is `EmployeeManagement.Web`.
- Run commands with `--project EmployeeManagement.Web`, or from that directory.
- `dotnet ef` uses `EmployeeManagement.Web` as `--startup-project` for the same reason.
- Check the `UserSecretsId` in `EmployeeManagement.Web.csproj`; if it changed, secrets saved under the old id are ignored.
- List keys (values are sensitive): `dotnet user-secrets list --project EmployeeManagement.Web`.

### Integration/unit tests try to connect to PostgreSQL
The Phase 1 smoke tests override `Database:CheckOnStartup=false` and clear `ConnectionStrings:DefaultConnection`, so no database is needed. The Phase 2 model tests inspect the design-time model only. Phase 3 service tests use `Fakes/InMemoryRepository` and `Fakes/InMemoryUnitOfWork`. A future test that touches data must use the dedicated `employee_management_test_db` and apply migrations; never point tests at the development database.

### Middleware test fails with `Value cannot be null. (Parameter 'provider')` or an empty response body
`DefaultHttpContext` does not provide request services or a writable response body by default. For problem-details middleware tests, set `context.RequestServices` from `new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider()` and assign `context.Response.Body = new MemoryStream()`. Rewind the stream before reading it.

### Admin shell renders without styles or sidebar
**Cause:** `_Layout.cshtml` is not being used (a view sets `Layout = null`), `~/css/site.css` is stale/missing, or the shared partials were renamed.
**Fix:** keep `_ViewStart.cshtml` pointing at `_Layout`, rebuild so `wwwroot/css/site.css` is copied, and verify the partials `_Sidebar`, `_Header`, `_Breadcrumb`, `_Notifications`, and `_Footer` exist under `Views/Shared`.

### `_Pagination` throws `The model item passed into the ViewDataDictionary is of type ...`
**Cause:** the partial expects `EmployeeManagement.Web.ViewModels.Shared.PaginationViewModel`.
**Fix:** pass a `PaginationViewModel` from a feature view (`<partial name="_Pagination" model="Model.Pagination" />`). The partial does not render when `TotalPages <= 1`.

### Breadcrumb always shows only Home/Current
`_Breadcrumb` falls back to Home + the page title when `ViewData["Breadcrumbs"]` is missing or not a `IReadOnlyList<BreadcrumbItemViewModel>`. Set it in the view:
```csharp
ViewData["Breadcrumbs"] = new[]
{
    new BreadcrumbItemViewModel("Home", Url.Action("Index", "Home")),
    new BreadcrumbItemViewModel("Departments", null, true)
};
```

### Login redirects back to the login page forever
Check:
1. Authentication cookie settings (`SecurePolicy`, `SameSite`).
2. HTTPS is used and the certificate is trusted.
3. Data Protection keys are stable (not regenerated on every restart in production).
4. The user is active (`is_active = true`) and not locked out.

### Seeded administrator is not created
Check:
1. `Seed:AdminEmail` and `Seed:AdminPassword` are set in **Web** user secrets.
2. The password meets Identity's policy.
3. The logs for the seeder's warning. The seeder refuses to create an admin without a password and never uses a default.
4. An administrator already exists (seeding is idempotent and will not overwrite it).

### Forgot-password email does not arrive
In development, the `DevelopmentEmailSender` logs the reset link instead of sending email. Check the console/log output. Production requires SMTP configuration; verify host, port, credentials, and TLS settings.

### Access denied for a user who should have access
1. Confirm the role has the permission claim (`asp_net_role_claims`).
2. Confirm the user has the role (`asp_net_user_roles`).
3. Sign out and sign in again so claims are refreshed.
4. Check the policy name and the controller/action attribute.

## 5. File Uploads and Documents

### `File type is not allowed`
Only allow-listed extensions and MIME types are accepted (configured in the document service). Verify the actual file type; do not rely on the extension alone. The service checks magic bytes where possible.

### `File exceeds the maximum allowed size`
The limit is configured (for example 5 MB for photos, 10 MB for documents). Compress/resize images or split large documents. The limit is enforced on the server, not just with a client-side attribute.

### Uploaded document returns 404 on download
- Verify the file exists under the configured private storage root (outside `wwwroot`).
- Verify `storage_path` in the database matches the actual relative path.
- Verify the current user has permission or owns the document.
- Check the logs for file-not-found warnings.

### Uploaded file is publicly accessible
This is a security defect. Files must be stored **outside** `wwwroot` and served only through an authorized controller action. Remove any static-file middleware mapping to the upload directory.

## 6. Data and Display

### Dates/times are off by a few hours
All stored timestamps are UTC (`timestamptz`). Display conversion uses `Application.TimeZoneId` from System Settings. Verify the setting (for example `Asia/Kolkata` or `UTC`) and the user's expectation. Do not store local times.

### Money shows the wrong number of decimals
Use `numeric(18,2)` and `decimal` in C#. Format for display with the configured culture/currency. Do not use `double` or `float` for money.

### Pagination page size is ignored
`PagedQuery.Normalize()` clamps page size to `PagedQuery.MaxPageSize` (100) and resets invalid values to `DefaultPageSize` (10). Requests above the maximum are reduced, not rejected.

### Charts are empty
1. Confirm the JSON endpoint returns data (browser dev tools → Network).
2. Confirm the current user has permission for the underlying data.
3. Confirm Chart.js is loaded (no 404 in the console).
4. Check for JavaScript errors caused by a missing canvas element.

## 7. PostgreSQL-Specific Notes

### Only PostgreSQL 14 is running although 15 is installed
This is the current verified state. Use port 5432 and the 14 `bin` tools unless you intentionally start 15. If both services are configured for 5432, one will fail to start; change the port in `postgresql.conf` or use the active service only.

### Case-sensitive identifiers
With `EFCore.NamingConventions`, identifiers are snake_case and unquoted. If you write raw SQL, use snake_case names consistently. Avoid creating PascalCase quoted objects manually.

### `operator does not exist` on a JSONB query
Audit values are stored as `jsonb`. Cast explicitly in raw SQL (`old_values -> 'Field'`) and prefer EF Core JSON mapping where possible.

## 8. Getting Better Diagnostics

- Run with `ASPNETCORE_ENVIRONMENT=Development` to see developer exception pages.
- Check the console log for the correlation ID and search the log for it.
- Use `dotnet build -v normal` for build diagnostics.
- Use the browser Network tab for AJAX status codes and payloads.
- Use EF Core logging (`EnableSensitiveDataLogging` **only in Development**, never production) to see generated SQL. Remove it before production.
- For PostgreSQL, enable `log_statement = 'all'` temporarily in a development server only, then revert.

## 9. Escalation Checklist

Before asking for help, collect:

1. The exact command and the full error text.
2. `dotnet --info`.
3. The phase and the last change made.
4. Whether the database migration is applied (`dotnet ef migrations list`).
5. Relevant log lines with secrets removed.
6. Steps already tried.
