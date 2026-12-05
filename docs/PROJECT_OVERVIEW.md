# Project Overview

## 1. Purpose

The Employee Management System (EMS) is a web application that lets an organization manage its workforce in one place: employees, departments, designations, attendance, leave, payroll, documents, reports, audit history, and application settings.

The project has two goals at the same time:

1. Deliver a realistic, secure, maintainable ASP.NET Core MVC application backed by PostgreSQL.
2. Teach professional .NET development through phased, explained, verifiable work.

## 2. Users and Roles

| Role | Purpose | Typical capabilities |
|---|---|---|
| **Administrator** | System owner / HR administrator | Full access to users, roles, permissions, employees, departments, designations, attendance, leave, payroll, reports, audit logs, settings |
| **Manager** | Team lead / reporting manager | View own team, approve attendance corrections and leave requests, view team reports; no system administration |
| **Employee** | Regular staff member | View/update own profile, check in/out, apply for leave, view own attendance/leave/payslips/documents |

Roles are containers for **permission claims**. Authorization checks permissions, not hard-coded role names, so permissions can be reassigned without code changes. The requirement names Admin and Employee; **Manager** is added because leave/attendance approval needs a clear approver role. This is documented as an intentional extension.

## 3. Modules and Scope

| # | Module | Phase | Scope |
|---|---|---|---|
| 1 | Authentication and Authorization | 5 | Login, logout, change password, forgot/reset password, user management, role management, permission management, access denied, account lockout |
| 2 | Dashboard | 9 | Counts, active/inactive, employees by department/designation, recent registrations, attendance summary, pending leave, monthly statistics, charts |
| 3 | Employee Management | 8 | Full employee CRUD, profile, photo, documents, search, filters, pagination, export, deactivation, manager relationship |
| 4 | Department Management | 6 | Full CRUD, head, employees, status |
| 5 | Designation Management | 7 | Full CRUD, hierarchy, description, status |
| 6 | Attendance Management | 10 | Check-in/out, daily records, history, monthly report, late/absent views, correction and approval |
| 7 | Leave Management | 11 | Leave types, application, approval/rejection, balances, history, calendar, reports |
| 8 | Payroll Management | 12 | Configurable salary components, salary structures, monthly runs, payslips, history, reports |
| 9 | Employee Documents | 8 | Upload, list, download, delete, categories, expiry, safe file storage |
| 10 | Reports | 13 | Employee, department, attendance, leave, payroll, joining, status reports; CSV/Excel/PDF export |
| 11 | Audit Logs | 14 | Login history, record changes, who/when, old/new values, immutable audit trail |
| 12 | System Settings | 14 | Organization info and logo, application settings, date format, time zone, pagination |
| — | Testing and QA | 15 | Unit, integration, validation, authorization, database and UI tests |
| — | Production Readiness | 16 | Configuration, secrets, logging, backups, storage, HTTPS, deployment, performance, security review |

## 4. Functional Requirements Summary

### 4.1 Identity and access
- ASP.NET Core Identity with hashed passwords and lockout.
- Admin, Manager, Employee roles.
- Permission claims for fine-grained control.
- Access denied page and anti-forgery protection on all state-changing requests.
- Secure initial administrator seed (password supplied via user secrets/environment, never source code).

### 4.2 Employee lifecycle
- Register, view, edit, deactivate (soft delete), reactivate, and search employees.
- Employee code is unique; email is unique (normalized lowercase).
- Optional link between an employee record and a login account.
- Reporting manager is another employee; self/cyclic reporting is rejected by the application.
- Profile photograph and categorized documents with expiry dates.

### 4.3 Organization structure
- Departments have a unique code and name, optional head, status, and soft delete.
- Designations have a unique code, title, optional parent designation (hierarchy), description, and status.
- Departments and designations are related to employees; designation hierarchy is self-referencing.

### 4.4 Attendance
- One attendance record per employee per work date.
- Check-in/check-out in UTC; display in configured time zone.
- Late detection uses a configurable work-start time (Settings), not hard-coded.
- Corrections require a reason and approval; approvals are audited.

### 4.5 Leave
- Configurable leave types with annual quotas and paid/unpaid flags.
- Applications for full or half days; overlapping approved leave is prevented.
- Approval/rejection with comments; balance updates happen in a transaction.
- Leave calendar and reports.

### 4.6 Payroll
- Configurable salary components (earnings/deductions, fixed or percentage of basic).
- Effective-dated salary structures per employee.
- Monthly payroll run produces immutable payslips and payslip lines.
- No jurisdiction-specific statutory rates are hard-coded; rates are configuration.
- Re-running a completed period requires an explicit, audited reversal/correction workflow.

### 4.7 Documents
- Allowed extensions and MIME types are validated; size limit is enforced.
- Files are stored outside `wwwroot` with random names; downloads go through an authorized controller action.
- Document categories, expiry dates, soft delete, and audit trail.

### 4.8 Reports and exports
- Server-side filtering and pagination.
- CSV and Excel exports (ClosedXML); PDF export (QuestPDF) subject to license confirmation.
- Exports use the same filters as the on-screen report.

### 4.9 Audit and settings
- Audit log for create/update/delete/login/logout/password/permission changes, with old/new values (JSONB).
- Immutable audit and login history tables.
- Organization profile, logo, date format, time zone, page size.

## 5. Non-Functional Requirements

| Area | Requirement |
|---|---|
| Security | Identity, role/permission authorization, CSRF protection, secure cookies, password policy, lockout, safe uploads, no secrets in source |
| Privacy | Private documents are not publicly served; downloads are authorized and audited |
| Reliability | Transactions for multi-step operations; optimistic concurrency where needed; idempotent seeders |
| Performance | Async EF Core, `AsNoTracking` for reads, projection to DTOs, indexes on filters/joins, pagination, no N+1 queries |
| Maintainability | Layered architecture, SOLID, DI, no business logic in controllers, strongly typed view models |
| Observability | Structured logging, correlation IDs, exception middleware, audit trail |
| Usability | Responsive Bootstrap 5 admin layout, validation, notifications, empty states, loading indicators |
| Portability | PostgreSQL only; configuration via user secrets/environment variables |
| Testability | Services isolated behind interfaces; unit and integration tests |

## 6. Assumptions

1. Single organization/tenant per deployment. Multi-tenancy is out of scope.
2. One login account maps to at most one employee; not every employee necessarily has a login.
3. Currency is configured as a display setting; no multi-currency conversion.
4. Payroll is a monthly run; no off-cycle payroll in the initial scope.
5. Email delivery for forgot-password is abstracted; development uses a safe logger/file sender, production uses SMTP settings.
6. The server stores UTC; the UI converts using the configured time zone.
7. File storage is local disk in the initial scope; the storage abstraction allows a later cloud implementation.

## 7. Out of Scope (Initial Release)

- Multi-tenant organizations.
- Mobile native apps.
- Biometric/hardware attendance devices.
- Recruitment, performance reviews, training, asset management.
- Statutory tax engines tied to a specific country.
- Real-time chat or notifications via websockets.
- Public-facing careers portal.

## 8. Glossary

| Term | Meaning |
|---|---|
| Employee code | Human-readable unique business identifier (e.g., `EMP-2026-0001`) |
| Soft delete | Marking a row deleted (`is_deleted = true`) instead of physically removing it |
| DTO | Data Transfer Object used between application layers |
| ViewModel | Strongly typed model shaped for a Razor view |
| Permission | Claim such as `employees.create` granted to a role |
| Payroll run | A monthly processing batch that produces payslips |
| Effective date | Date from which a salary structure applies |

## 9. Success Criteria

Phase-level success:
- The solution builds without errors.
- The phase's features work against PostgreSQL.
- Manual test steps and expected results are documented.
- No secrets are committed.
- Documentation is updated and the phase tracker reflects reality.

Final success:
- All modules work end-to-end.
- Authorization and validation are enforced on the server.
- Data survives restart; migrations apply cleanly to an existing database.
- Audit logs capture meaningful changes.
- Reports and exports produce correct results.
- The application runs over HTTPS with production configuration documented.
