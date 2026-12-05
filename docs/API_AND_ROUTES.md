# API and Routes

> **Status:** Phases 1–4 implement only `/`, `/Home/Privacy`, `/Home/Error`, and `/health`. Phase 3 added paging/services and cross-cutting correlation/problem-details behavior; Phase 4 renders `/` inside the admin layout but adds no routes. Every other route below is **planned** and is implemented in its phase. Route names may be refined during implementation, but changes will be documented here.

## 0. Implemented in Phases 1–4

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/` | Phase 4 dashboard/status page inside the admin shell (replaced by the real dashboard in Phase 9) | Anonymous until Phase 5 |
| GET | `/Home/Privacy` | Template privacy page | Anonymous until Phase 5 |
| GET | `/Home/Error` | Error page | Anonymous |
| GET | `/health` | JSON health check: `status`, `database`, and optional `message` | Anonymous (no sensitive data) |

`/health` responses after Phase 2:

| Condition | HTTP | `status` | `database` |
|---|---|---|---|
| No connection string configured | 200 | `ok` | `not-configured` |
| Connection string present, database reachable | 200 | `ok` | `connected` |
| Connection string present, database unreachable | 503 | `degraded` | `unavailable` |

The startup database check is controlled by `Database:CheckOnStartup`; it logs a warning and does not crash the app when the database is unavailable. With the Phase 2 database configured, `/health` returns `{"status":"ok","database":"connected"}` and startup logs `PostgreSQL connection verified.`

Phase 3 adds cross-cutting HTTP behavior but no endpoints:

- Every response includes `X-Correlation-ID`. A valid incoming value (maximum 128 characters, no control characters) is reused; otherwise the ASP.NET Core trace identifier is used.
- Known application exceptions produce `application/problem+json` with `traceId`. Validation failures also include an `errors` extension.
- Unexpected exceptions return a generic 500 problem response in Production and are rethrown in Development when the response has not started.
- `AddProblemDetails()` is registered so problem responses can resolve `IProblemDetailsService`.

Phase 4 adds shared presentation only and no endpoints: the admin layout renders `_Sidebar`, `_Header`, `_Breadcrumb`, `_Notifications`, `_Footer`, and `_Pagination` partials. Later feature controllers will reuse these partials without route changes.

## 1. Conventions

- Standard MVC routing: `/{controller}/{action}/{id?}` with `id` as the route parameter.
- Controller names are plural nouns (`EmployeesController`, `DepartmentsController`).
- GET renders views; POST/PUT/DELETE mutate state and follow Post/Redirect/Get for normal forms.
- All state-changing requests require an anti-forgery token.
- AJAX endpoints return JSON shaped as `{ success, message, data, errors }`.
- Authorization uses permission policies, not just role names. The table shows the effective roles for readability.
- HTTP status behavior: 400 validation, 401 unauthenticated, 403 forbidden, 404 not found, 409 conflict, 500 unexpected.
- Known errors currently return `application/problem+json`; `traceId` matches the `X-Correlation-ID` response header. Later UI phases may add HTML-specific error rendering.
- File downloads are always authorized controller actions; no direct static file URLs for private documents.

## 2. Account and Access

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Account/Login` | Login form | Anonymous |
| POST | `/Account/Login` | Sign in | Anonymous, rate-limited |
| POST | `/Account/Logout` | Sign out | Authenticated |
| GET | `/Account/AccessDenied` | Access denied page | Authenticated |
| GET | `/Account/ForgotPassword` | Request reset link | Anonymous |
| POST | `/Account/ForgotPassword` | Send reset link (generic response) | Anonymous |
| GET | `/Account/ResetPassword?token=&email=` | Reset form | Anonymous |
| POST | `/Account/ResetPassword` | Set new password | Anonymous |
| GET | `/Account/ChangePassword` | Change password form | Authenticated |
| POST | `/Account/ChangePassword` | Change password | Authenticated |
| GET | `/Account/Profile` | Own account profile | Authenticated |
| POST | `/Account/Profile` | Update own display name/phone | Authenticated |

## 3. User, Role, and Permission Management

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Users` | List users (search, filter, pagination) | Administrator |
| GET | `/Users/Details/{id}` | User details and roles | Administrator |
| GET | `/Users/Create` | Create user form | Administrator |
| POST | `/Users/Create` | Create user | Administrator |
| GET | `/Users/Edit/{id}` | Edit user form | Administrator |
| POST | `/Users/Edit/{id}` | Update user | Administrator |
| POST | `/Users/SetActive/{id}` | Activate/deactivate user | Administrator |
| POST | `/Users/ResetPassword/{id}` | Admin reset with forced change | Administrator |
| GET | `/Roles` | List roles | Administrator |
| GET | `/Roles/Create` | Create role form | Administrator |
| POST | `/Roles/Create` | Create role | Administrator |
| GET | `/Roles/Edit/{id}` | Edit role form | Administrator |
| POST | `/Roles/Edit/{id}` | Update role | Administrator |
| POST | `/Roles/Delete/{id}` | Delete role (blocked if in use) | Administrator |
| GET | `/Roles/Permissions/{id}` | Permission matrix for role | Administrator |
| POST | `/Roles/Permissions/{id}` | Save role permissions | Administrator |

## 4. Dashboard

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/` and `/Dashboard` | Dashboard page (Phase 9; `/` is the Phase 4 dashboard/status page until then) | Authenticated |
| GET | `/Dashboard/Stats` | JSON counts and summaries | Authenticated |
| GET | `/Dashboard/EmployeesByDepartment` | JSON chart data | Authenticated |
| GET | `/Dashboard/EmployeesByDesignation` | JSON chart data | Authenticated |
| GET | `/Dashboard/MonthlyStatistics?year=` | JSON monthly trend | Authenticated |
| GET | `/Dashboard/RecentEmployees` | Partial view of recent registrations | Authenticated |
| GET | `/Dashboard/PendingLeave` | Partial view of pending leave | Manager/Administrator |
| GET | `/Dashboard/AttendanceSummary` | Partial view/JSON for today | Authenticated |

## 5. Departments

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Departments` | List departments | `departments.view` |
| GET | `/Departments/Details/{id}` | Details + employees | `departments.view` |
| GET | `/Departments/Create` | Create form | `departments.create` |
| POST | `/Departments/Create` | Create | `departments.create` |
| GET | `/Departments/Edit/{id}` | Edit form | `departments.edit` |
| POST | `/Departments/Edit/{id}` | Update | `departments.edit` |
| POST | `/Departments/SetActive/{id}` | Activate/deactivate | `departments.edit` |
| POST | `/Departments/Delete/{id}` | Soft delete (blocked if employees exist) | `departments.delete` |
| GET | `/Departments/Lookup?term=` | JSON lookup for selects | Authenticated |

## 6. Designations

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Designations` | List designations | `designations.view` |
| GET | `/Designations/Details/{id}` | Details + hierarchy + employees | `designations.view` |
| GET | `/Designations/Create` | Create form | `designations.create` |
| POST | `/Designations/Create` | Create | `designations.create` |
| GET | `/Designations/Edit/{id}` | Edit form | `designations.edit` |
| POST | `/Designations/Edit/{id}` | Update | `designations.edit` |
| POST | `/Designations/SetActive/{id}` | Activate/deactivate | `designations.edit` |
| POST | `/Designations/Delete/{id}` | Soft delete (blocked if employees exist) | `designations.delete` |
| GET | `/Designations/Lookup?term=` | JSON lookup | Authenticated |

## 7. Employees

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Employees` | List, search, filter, sort, paginate | `employees.view` |
| GET | `/Employees/Details/{id}` | Profile and documents | `employees.view` or own id |
| GET | `/Employees/Create` | Registration form | `employees.create` |
| POST | `/Employees/Create` | Create employee | `employees.create` |
| GET | `/Employees/Edit/{id}` | Edit form | `employees.edit` or own profile |
| POST | `/Employees/Edit/{id}` | Update | `employees.edit` or own profile |
| POST | `/Employees/SetStatus/{id}` | Activate/deactivate | `employees.deactivate` |
| POST | `/Employees/Delete/{id}` | Soft delete | `employees.delete` |
| GET | `/Employees/Profile` | Current user's employee profile | Authenticated |
| POST | `/Employees/Photo/{id}` | Upload/replace photo | `employees.edit` or own |
| GET | `/Employees/Photo/{id}` | Serve photo (authorized) | `employees.view` or own |
| POST | `/Employees/Export` | Export filtered list | `reports.export` |
| GET | `/Employees/SearchLookup?term=` | JSON for manager/employee pickers | Authenticated |
| GET | `/Employees/CheckCode?code=` | JSON uniqueness check | `employees.create` |

### Employee documents (Phase 8)

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/EmployeeDocuments/{employeeId}` | List documents | `documents.view` or own |
| GET | `/EmployeeDocuments/Upload/{employeeId}` | Upload form | `documents.upload` or own |
| POST | `/EmployeeDocuments/Upload/{employeeId}` | Upload (validated) | `documents.upload` or own |
| GET | `/EmployeeDocuments/Download/{id}` | Authorized download | `documents.download` or own |
| POST | `/EmployeeDocuments/Delete/{id}` | Soft delete | `documents.delete` or own |
| GET | `/DocumentCategories` | List categories | `documents.manage` |
| POST | `/DocumentCategories/Create` | Create category | `documents.manage` |
| POST | `/DocumentCategories/Edit/{id}` | Update category | `documents.manage` |
| POST | `/DocumentCategories/Delete/{id}` | Soft delete category | `documents.manage` |

## 8. Attendance

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Attendance` | Today's attendance / own status | Authenticated |
| POST | `/Attendance/CheckIn` | Check in | Authenticated |
| POST | `/Attendance/CheckOut` | Check out | Authenticated |
| GET | `/Attendance/History?from=&to=` | Own history | Authenticated |
| GET | `/Attendance/Daily?date=` | Daily register | `attendance.view` |
| GET | `/Attendance/Monthly?employeeId=&year=&month=` | Monthly report | `attendance.view` or own |
| GET | `/Attendance/Late?date=` | Late arrivals | `attendance.view` |
| GET | `/Attendance/Absent?date=` | Absent employees | `attendance.view` |
| GET | `/Attendance/Correction/{id}` | Correction form | `attendance.correct` |
| POST | `/Attendance/Correction/{id}` | Submit correction | `attendance.correct` |
| GET | `/Attendance/PendingApprovals` | Pending corrections | `attendance.approve` |
| POST | `/Attendance/Approve/{id}` | Approve correction | `attendance.approve` |
| POST | `/Attendance/Reject/{id}` | Reject correction | `attendance.approve` |
| GET | `/Attendance/Status` | JSON current user's check-in state | Authenticated |

## 9. Leave

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/LeaveTypes` | List leave types | `leave.manage` |
| POST | `/LeaveTypes/Create` | Create | `leave.manage` |
| POST | `/LeaveTypes/Edit/{id}` | Update | `leave.manage` |
| POST | `/LeaveTypes/SetActive/{id}` | Activate/deactivate | `leave.manage` |
| GET | `/LeaveRequests` | My requests / team / all by permission | Authenticated |
| GET | `/LeaveRequests/Apply` | Application form | Authenticated |
| POST | `/LeaveRequests/Apply` | Submit application | Authenticated |
| GET | `/LeaveRequests/Details/{id}` | Request details | Owner/Manager/Admin |
| POST | `/LeaveRequests/Cancel/{id}` | Cancel own pending request | Owner |
| GET | `/LeaveRequests/Pending` | Pending approvals | `leave.approve` |
| POST | `/LeaveRequests/Approve/{id}` | Approve + update balance | `leave.approve` |
| POST | `/LeaveRequests/Reject/{id}` | Reject with comment | `leave.approve` |
| GET | `/LeaveBalances` | Own balances / all | Authenticated |
| GET | `/LeaveCalendar?year=&month=` | Team/company calendar | Authenticated |
| GET | `/LeaveReports` | Leave report page | `reports.view` |

## 10. Payroll

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/SalaryComponents` | List components | `payroll.manage` |
| POST | `/SalaryComponents/Create` | Create | `payroll.manage` |
| POST | `/SalaryComponents/Edit/{id}` | Update | `payroll.manage` |
| POST | `/SalaryComponents/SetActive/{id}` | Activate/deactivate | `payroll.manage` |
| GET | `/SalaryStructures` | List structures | `payroll.view` |
| GET | `/SalaryStructures/ForEmployee/{employeeId}` | Employee structure | `payroll.view` or own |
| GET | `/SalaryStructures/Create/{employeeId}` | Create form | `payroll.manage` |
| POST | `/SalaryStructures/Create` | Create | `payroll.manage` |
| POST | `/SalaryStructures/Edit/{id}` | Update | `payroll.manage` |
| GET | `/PayrollRuns` | List runs | `payroll.view` |
| GET | `/PayrollRuns/Create` | New run form | `payroll.process` |
| POST | `/PayrollRuns/Create` | Create draft | `payroll.process` |
| POST | `/PayrollRuns/Process/{id}` | Process draft (transaction) | `payroll.process` |
| POST | `/PayrollRuns/Cancel/{id}` | Cancel draft | `payroll.process` |
| GET | `/PayrollRuns/Details/{id}` | Run + payslips | `payroll.view` |
| GET | `/Payslips` | My payslips / all | Authenticated |
| GET | `/Payslips/Details/{id}` | Payslip view | Owner/`payroll.view` |
| GET | `/Payslips/Pdf/{id}` | PDF download | Owner/`payroll.view` |
| GET | `/PayrollReports` | Payroll report page | `reports.view` |

## 11. Reports and Exports

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Reports/Employees` | Employee report with filters | `reports.view` |
| GET | `/Reports/Departments` | Department report | `reports.view` |
| GET | `/Reports/Attendance` | Attendance report | `reports.view` |
| GET | `/Reports/Leave` | Leave report | `reports.view` |
| GET | `/Reports/Payroll` | Payroll report | `reports.view` |
| GET | `/Reports/Joining` | Joining/date-range report | `reports.view` |
| GET | `/Reports/Status` | Active/inactive report | `reports.view` |
| POST | `/Reports/Export` | Export current report (`csv`, `xlsx`, `pdf`) | `reports.export` |

## 12. Audit Logs

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/AuditLogs` | Search audit trail | `audit.view` |
| GET | `/AuditLogs/Details/{id}` | Old/new values | `audit.view` |
| GET | `/AuditLogs/LoginHistory` | Login history | `audit.view` |
| GET | `/AuditLogs/UserActivity?userId=` | Activity for a user | `audit.view` |

## 13. System Settings

| Method | Route | Purpose | Authorization |
|---|---|---|---|
| GET | `/Settings/Organization` | Organization profile form | `settings.manage` |
| POST | `/Settings/Organization` | Save organization | `settings.manage` |
| POST | `/Settings/Logo` | Upload logo | `settings.manage` |
| GET | `/Settings/Logo` | Serve logo (public, non-sensitive) | Anonymous |
| GET | `/Settings/Application` | Application settings form | `settings.manage` |
| POST | `/Settings/Application` | Save application settings | `settings.manage` |

## 14. Shared AJAX Endpoints

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/lookups/departments?term=` | Department autocomplete |
| GET | `/api/lookups/designations?term=` | Designation autocomplete |
| GET | `/api/lookups/employees?term=&excludeId=` | Manager/employee picker |
| GET | `/api/lookups/leave-types` | Active leave types |
| GET | `/api/notifications/unread` | Unread notification count (if implemented) |
| POST | `/api/attendance/check-in` | AJAX check-in alternative |
| POST | `/api/attendance/check-out` | AJAX check-out alternative |

AJAX endpoints live under `Controllers/Api/` and return JSON only. They reuse the same application services as MVC controllers, so business rules are not duplicated.

## 15. Permission Constants (planned)

```text
dashboard.view

employees.view, employees.create, employees.edit, employees.delete, employees.deactivate
departments.view, departments.create, departments.edit, departments.delete
designations.view, designations.create, designations.edit, designations.delete

documents.view, documents.upload, documents.download, documents.delete, documents.manage

attendance.view, attendance.correct, attendance.approve
leave.view, leave.apply, leave.approve, leave.manage
payroll.view, payroll.manage, payroll.process

reports.view, reports.export
audit.view
settings.manage
users.manage
roles.manage
```

Administrator receives all permissions. Manager receives view/approval/report permissions for their scope. Employee receives own-profile, attendance, leave-apply, own-payslip, and document permissions.
