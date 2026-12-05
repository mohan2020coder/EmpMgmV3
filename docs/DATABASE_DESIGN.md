# Database Design

> **Phase 3 status:** no schema change. The Phase 2 database remains current: the `emp_app` role and `employee_management_db` exist, and migration `20261205100135_Phase02_InitialDomain` created `departments`, `designations`, `employees`, `audit_logs`, their indexes/constraints, and `employee_code_seq`. Later tables remain planned for their phases.

## 1. Database Strategy

| Item | Decision |
|---|---|
| Database | PostgreSQL 14+ |
| Database name | `employee_management_db` |
| ORM | EF Core 10 with `Npgsql.EntityFrameworkCore.PostgreSQL` |
| Development model | Code-first with EF Core migrations |
| Schema | `public` for all tables initially (application + Identity) |
| Naming | snake_case tables, columns, indexes, constraints via `EFCore.NamingConventions` |
| Timestamps | `timestamptz`, always stored in UTC |
| Money | `numeric(18,2)` mapped to `decimal` |
| Enums | Stored as strings with check constraints for readability and safe reordering |
| Soft delete | Master/document entities; global query filters; audit/payroll/attendance are immutable history |
| Auditing | `created_at_utc`, `created_by`, `updated_at_utc`, `updated_by` on mutable entities + `audit_logs` table |
| Concurrency | PostgreSQL `xmin` system column as concurrency token on mutable entities, mapped as a shadow `uint xmin` property with `IsRowVersion()` |
| Migrations | One migration per schema-changing phase, never `EnsureCreated()`, never drop the database to fix a migration |

## 2. Naming and Type Conventions

| Concept | Convention |
|---|---|
| Table | plural snake_case (`employees`, `leave_requests`) |
| Primary key | `id`; `integer` for domain tables, `bigint` for high-volume logs, `text` for Identity |
| Foreign key | `<referenced_table_singular>_id` (`department_id`, `reporting_manager_id`) |
| Boolean | `is_...` (`is_active`, `is_deleted`) |
| Timestamp | `..._at_utc` (`created_at_utc`, `check_in_utc`) |
| Date (no time) | `..._date` (`joining_date`, `work_date`) |
| Money | `..._amount` or `salary`, `numeric(18,2)` |
| Index | `ix_<table>_<columns>` |
| Unique index | `ux_<table>_<columns>` |
| Foreign key | `fk_<table>_<referenced_table>_<column>` |
| Check constraint | `ck_<table>_<rule>` |
| Identity tables | `asp_net_users`, `asp_net_roles`, `asp_net_user_roles`, `asp_net_user_claims`, `asp_net_role_claims`, `asp_net_user_logins`, `asp_net_user_tokens` |

## 3. Base Entity Fields

Most entities inherit these columns:

```text
id                 integer      PK, identity
created_at_utc     timestamptz  not null, default now()
created_by         text         null  (Identity user id snapshot)
updated_at_utc     timestamptz  null
updated_by         text         null
is_deleted         boolean      not null, default false
deleted_at_utc     timestamptz  null
deleted_by         text         null
```

Entities that are append-only or financial (`attendance_records`, `leave_requests` history, `payroll_runs`, `payslips`, `payslip_lines`, `audit_logs`, `login_history`) do **not** get `is_deleted`. Corrections are represented by explicit status changes or reversal records and are audited.

The global query filter is configured for `ISoftDeletable` entities:

```csharp
modelBuilder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
```

Admin screens and audit reports may use `IgnoreQueryFilters()` deliberately; this must be explicit and reviewed.

## 4. Entity Relationship Overview

```text
                         +-------------------+
                         |   departments     |
                         +-------------------+
                           | 1              1 |
                           |                  | head_employee_id (nullable)
                           | *                | 1
+-------------------+    +-------------------+    +-------------------+
|   designations    |    |     employees     |    |   asp_net_users   |
+-------------------+    +-------------------+    +-------------------+
| parent_designation|<-+ | department_id  ---+    | id (text)         |
|   _id (self FK)   |  | | designation_id ---+--> | ...               |
+-------------------+  | | reporting_manager  |    +-------------------+
                       | |   _id (self FK)    |             ^
                       | +-------------------+             | 0..1
                       |        | 1                        | user_id
                       |        |                          |
                       |        *                          |
                       | +-------------------+             |
                       +-| employee_documents|             |
                         +-------------------+             |
                         | document_category |             |
                         +-------------------+             |
                                                           |
   employees 1 --- * attendance_records                   |
   employees 1 --- * leave_requests --- 1 leave_types      |
   employees 1 --- * leave_balances --- 1 leave_types      |
   employees 1 --- * salary_structures --- * salary_structure_lines --- 1 salary_components
   employees 1 --- * payslips --- * payslip_lines
   payroll_runs 1 --- * payslips                          |
                                                           |
   audit_logs (user_id snapshot, no FK) -------------------+
   login_history (user_id snapshot, no FK) ---------------+
```

## 5. Tables

### 5.1 Identity tables (Phase 5)

`ApplicationUser : IdentityUser` extends the default with:

| Column | Type | Notes |
|---|---|---|
| `full_name` | varchar(150) | Display name |
| `is_active` | boolean | Deactivated users cannot sign in |
| `must_change_password` | boolean | Forced change after admin reset/seed |
| `profile_photo_path` | varchar(500) | Optional avatar key |
| `created_at_utc` | timestamptz | |
| `last_login_at_utc` | timestamptz | Updated on successful login |

Standard Identity columns remain: `id`, `user_name`, `normalized_user_name` (unique), `email`, `normalized_email` (unique), `email_confirmed`, `password_hash`, `security_stamp`, `concurrency_stamp`, `phone_number`, `phone_number_confirmed`, `two_factor_enabled`, `lockout_end`, `lockout_enabled`, `access_failed_count`.

`ApplicationRole : IdentityRole` has no extra columns initially. Permissions are role claims.

### 5.2 `departments` (Phase 2)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `code` | varchar(20) | not null, unique |
| `name` | varchar(100) | not null, unique among non-deleted rows |
| `description` | varchar(500) | null |
| `head_employee_id` | integer | null, FK -> `employees.id` ON DELETE SET NULL |
| `is_active` | boolean | not null, default true |
| audit + soft delete columns | | |

Indexes: `ux_departments_code`, partial `ux_departments_name` (`is_deleted = false`), `ix_departments_head_employee_id`, `ix_departments_is_active`.

> `departments.head_employee_id` and `employees.department_id` form a deliberate cycle. Both are nullable/set-null, so PostgreSQL can create the foreign keys safely; the migration adds the department-head FK after both tables exist.

### 5.3 `designations` (Phase 2)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `code` | varchar(20) | not null, unique |
| `title` | varchar(100) | not null, unique among non-deleted rows |
| `description` | varchar(500) | null |
| `parent_designation_id` | integer | null, FK -> `designations.id` ON DELETE SET NULL |
| `level` | smallint | null, optional cached hierarchy depth |
| `is_active` | boolean | not null, default true |
| audit + soft delete columns | | |

Check: `parent_designation_id <> id`. Indexes: code unique, title partial unique, parent FK, is_active. Cycles deeper than one level are rejected by the application.

### 5.4 `employees` (Phase 2; `user_id`/photo added later)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `employee_code` | varchar(20) | not null, unique, generated (`EMP-00001`) |
| `first_name` | varchar(50) | not null |
| `middle_name` | varchar(50) | null |
| `last_name` | varchar(50) | not null |
| `date_of_birth` | date | not null |
| `gender` | varchar(20) | not null, check in allowed values |
| `email` | varchar(256) | not null, unique, stored lowercase |
| `phone` | varchar(30) | not null |
| `alternate_phone` | varchar(30) | null |
| `address` | varchar(500) | null |
| `city` | varchar(100) | null |
| `state` | varchar(100) | null |
| `country` | varchar(100) | null |
| `postal_code` | varchar(20) | null |
| `department_id` | integer | not null, FK -> `departments.id` ON DELETE RESTRICT |
| `designation_id` | integer | not null, FK -> `designations.id` ON DELETE RESTRICT |
| `reporting_manager_id` | integer | null, self FK -> `employees.id` ON DELETE SET NULL |
| `joining_date` | date | not null |
| `employment_type` | varchar(30) | not null, check |
| `employment_status` | varchar(30) | not null, check, default 'Active' |
| `salary` | numeric(18,2) | not null, check >= 0 (current base salary) |
| `profile_photo_path` | varchar(500) | null (Phase 8) |
| `user_id` | text | null, unique, FK -> `asp_net_users.id` ON DELETE SET NULL (Phase 5) |
| audit + soft delete columns | | |

Indexes: `ux_employees_employee_code`, `ux_employees_email`, `ix_employees_department_id`, `ix_employees_designation_id`, `ix_employees_reporting_manager_id`, `ix_employees_employment_status`, `ix_employees_last_first_name` (`last_name`, `first_name`), `ix_employees_joining_date`, `ux_employees_user_id`.

Checks: `reporting_manager_id <> id`, `salary >= 0`. Manager cycles and "manager must be an active employee" are application rules.

### 5.5 `document_categories` (Phase 8)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `name` | varchar(100) | not null, unique among non-deleted |
| `description` | varchar(500) | null |
| `is_active` | boolean | not null, default true |
| audit + soft delete columns | | |

### 5.6 `employee_documents` (Phase 8)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `category_id` | integer | not null, FK -> `document_categories.id` ON DELETE RESTRICT |
| `original_file_name` | varchar(255) | not null |
| `stored_file_name` | varchar(100) | not null, unique (random, no user input) |
| `storage_path` | varchar(500) | not null, relative to private storage root |
| `content_type` | varchar(100) | not null |
| `size_bytes` | bigint | not null, check > 0 |
| `expiry_date` | date | null |
| `uploaded_by` | text | null |
| audit + soft delete columns | | |

Indexes: `ix_employee_documents_employee_id`, `ix_employee_documents_category_id`, `ix_employee_documents_expiry_date`.

### 5.7 `attendance_records` (Phase 10)

| Column | Type | Constraints |
|---|---|---|
| `id` | bigint | PK |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `work_date` | date | not null |
| `check_in_utc` | timestamptz | null |
| `check_out_utc` | timestamptz | null |
| `status` | varchar(20) | not null, check (`Present`, `Absent`, `Late`, `HalfDay`, `OnLeave`, `Holiday`, `Weekend`, `Remote`) |
| `is_late` | boolean | not null, default false |
| `worked_minutes` | integer | null, check >= 0 |
| `notes` | varchar(500) | null |
| `correction_reason` | varchar(500) | null |
| `approved_by` | text | null |
| `approved_at_utc` | timestamptz | null |
| `created_at_utc` / `updated_at_utc` / `created_by` / `updated_by` | | |

Unique: `ux_attendance_records_employee_work_date` (`employee_id`, `work_date`). Indexes: `work_date`, `status`. Check: `check_out_utc IS NULL OR check_in_utc IS NULL OR check_out_utc > check_in_utc`. No soft delete; corrections are tracked in columns and `audit_logs`.

### 5.8 `leave_types` (Phase 11)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `code` | varchar(20) | not null, unique |
| `name` | varchar(100) | not null, unique among non-deleted |
| `description` | varchar(500) | null |
| `default_annual_quota` | numeric(5,1) | not null, check >= 0 |
| `is_paid` | boolean | not null, default true |
| `requires_approval` | boolean | not null, default true |
| `is_active` | boolean | not null, default true |
| audit + soft delete columns | | |

### 5.9 `leave_requests` (Phase 11)

| Column | Type | Constraints |
|---|---|---|
| `id` | bigint | PK |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `leave_type_id` | integer | not null, FK -> `leave_types.id` ON DELETE RESTRICT |
| `start_date` | date | not null |
| `end_date` | date | not null, check >= `start_date` |
| `total_days` | numeric(5,1) | not null, check > 0 |
| `reason` | varchar(1000) | not null |
| `status` | varchar(20) | not null, check (`Pending`, `Approved`, `Rejected`, `Cancelled`) |
| `applied_at_utc` | timestamptz | not null |
| `reviewed_by` | text | null |
| `reviewed_at_utc` | timestamptz | null |
| `review_comments` | varchar(1000) | null |
| `created_at_utc` / `updated_at_utc` / `created_by` / `updated_by` | | |

Indexes: `ix_leave_requests_employee_status`, `ix_leave_requests_start_date`, `ix_leave_requests_end_date`, `ix_leave_requests_status`. Overlapping approved leave is prevented in the application inside a transaction; an optional `btree_gist` exclusion constraint can be added later as a database-level safeguard.

### 5.10 `leave_balances` (Phase 11)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `leave_type_id` | integer | not null, FK -> `leave_types.id` ON DELETE RESTRICT |
| `year` | integer | not null, check between 2000 and 2100 |
| `entitled_days` | numeric(5,1) | not null, check >= 0 |
| `used_days` | numeric(5,1) | not null, default 0, check >= 0 |
| `carried_forward_days` | numeric(5,1) | not null, default 0, check >= 0 |
| audit + soft delete columns | | |

Unique: `ux_leave_balances_employee_type_year`.

### 5.11 `salary_components` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `name` | varchar(100) | not null, unique among non-deleted |
| `type` | varchar(20) | not null, check (`Earning`, `Deduction`) |
| `calculation_type` | varchar(20) | not null, check (`Fixed`, `PercentageOfBasic`) |
| `amount` | numeric(18,2) | null, check >= 0; required for `Fixed` |
| `percentage` | numeric(5,2) | null, check between 0 and 100; required for `PercentageOfBasic` |
| `is_taxable` | boolean | not null, default true |
| `is_active` | boolean | not null, default true |
| description | varchar(500) | null |
| audit + soft delete columns | | |

Check constraint enforces the correct value for the selected calculation type.

### 5.12 `salary_structures` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `effective_from` | date | not null |
| `basic_salary` | numeric(18,2) | not null, check >= 0 |
| `is_active` | boolean | not null, default true |
| `notes` | varchar(500) | null |
| audit + soft delete columns | | |

Indexes: `ix_salary_structures_employee_id`, `ix_salary_structures_effective_from`. The application prevents overlapping active structures for the same employee.

### 5.13 `salary_structure_lines` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `salary_structure_id` | integer | not null, FK -> `salary_structures.id` ON DELETE CASCADE |
| `salary_component_id` | integer | not null, FK -> `salary_components.id` ON DELETE RESTRICT |
| `amount` | numeric(18,2) | not null, check >= 0 (resolved amount snapshot) |
| `created_at_utc` | timestamptz | not null |

Unique: `ux_salary_structure_lines_structure_component`.

### 5.14 `payroll_runs` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `year` | integer | not null, check 2000–2100 |
| `month` | smallint | not null, check 1–12 |
| `status` | varchar(20) | not null, check (`Draft`, `Processing`, `Completed`, `Cancelled`) |
| `processed_by` | text | null |
| `processed_at_utc` | timestamptz | null |
| `notes` | varchar(500) | null |
| `created_at_utc` / `updated_at_utc` / `created_by` / `updated_by` | | |

Unique: `ux_payroll_runs_year_month`. Completed runs are immutable; corrections are separate cancellation/re-run records.

### 5.15 `payslips` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `payroll_run_id` | integer | not null, FK -> `payroll_runs.id` ON DELETE RESTRICT |
| `employee_id` | integer | not null, FK -> `employees.id` ON DELETE RESTRICT |
| `basic_salary` | numeric(18,2) | not null, check >= 0 |
| `gross_earnings` | numeric(18,2) | not null, check >= 0 |
| `total_deductions` | numeric(18,2) | not null, check >= 0 |
| `net_pay` | numeric(18,2) | not null |
| `generated_at_utc` | timestamptz | not null |
| `created_at_utc` | timestamptz | not null |

Unique: `ux_payslips_run_employee`. Check: `net_pay = gross_earnings - total_deductions`. Indexes: `payroll_run_id`, `employee_id`.

### 5.16 `payslip_lines` (Phase 12)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `payslip_id` | integer | not null, FK -> `payslips.id` ON DELETE CASCADE |
| `component_name` | varchar(100) | not null (snapshot) |
| `component_type` | varchar(20) | not null, check (`Earning`, `Deduction`) |
| `amount` | numeric(18,2) | not null, check >= 0 |
| `sort_order` | smallint | not null, default 0 |

Snapshotting the component name and amount keeps historical payslips stable even if configuration changes later.

### 5.17 `audit_logs` (Phase 2 table; writes begin with audited operations in later phases)

| Column | Type | Constraints |
|---|---|---|
| `id` | bigint | PK |
| `user_id` | text | null (snapshot, no FK) |
| `user_name` | varchar(256) | null (snapshot) |
| `action_type` | varchar(30) | not null (Create, Update, Delete, Restore, Login, Logout, PasswordChange, PermissionChange, PayrollProcess, ...) |
| `entity_name` | varchar(100) | null |
| `entity_id` | varchar(100) | null |
| `old_values` | jsonb | null |
| `new_values` | jsonb | null |
| `ip_address` | inet | null |
| `user_agent` | varchar(500) | null |
| `correlation_id` | uuid | null |
| `timestamp_utc` | timestamptz | not null, default now() |

Indexes: `ix_audit_logs_timestamp_utc` (descending), `ix_audit_logs_entity` (`entity_name`, `entity_id`), `ix_audit_logs_user_id`. No updates or deletes; retention is an operational policy. Sensitive values (password hash, security stamp, tokens, document contents) are never serialized.

### 5.18 `login_history` (Phase 5)

| Column | Type | Constraints |
|---|---|---|
| `id` | bigint | PK |
| `user_id` | text | null (snapshot) |
| `user_name` | varchar(256) | null |
| `success` | boolean | not null |
| `failure_reason` | varchar(200) | null |
| `ip_address` | inet | null |
| `user_agent` | varchar(500) | null |
| `timestamp_utc` | timestamptz | not null, default now() |

Indexes: `ix_login_history_user_id`, `ix_login_history_timestamp_utc`.

### 5.19 `system_settings` (Phase 14)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK |
| `key` | varchar(100) | not null, unique |
| `value` | text | not null |
| `group` | varchar(50) | not null |
| `data_type` | varchar(20) | not null (String, Int, Bool, Time, TimeZone, DateFormat) |
| `description` | varchar(500) | null |
| `is_editable` | boolean | not null, default true |
| `updated_at_utc` | timestamptz | null |
| `updated_by` | text | null |

Initial keys: `Application.DateFormat`, `Application.TimeZoneId`, `Application.DefaultPageSize` (default 10), `Application.MaxPageSize` (default 100), `Attendance.WorkStartTime`, `Attendance.LateGraceMinutes`, `Organization.Name`. Values are validated by the settings service.

### 5.20 `organizations` (Phase 14)

| Column | Type | Constraints |
|---|---|---|
| `id` | integer | PK, check `id = 1` (single row) |
| `name` | varchar(150) | not null |
| `legal_name` | varchar(200) | null |
| `email` | varchar(256) | null |
| `phone` | varchar(30) | null |
| `website` | varchar(200) | null |
| `address_line1` | varchar(200) | null |
| `address_line2` | varchar(200) | null |
| `city` | varchar(100) | null |
| `state` | varchar(100) | null |
| `country` | varchar(100) | null |
| `postal_code` | varchar(20) | null |
| `logo_path` | varchar(500) | null |
| `tax_id` | varchar(50) | null |
| `updated_at_utc` | timestamptz | null |
| `updated_by` | text | null |

## 6. Sequences

| Sequence | Purpose |
|---|---|
| `employee_code_seq` | Generates numeric part of `EMP-00001` |
| `department_code_seq` | Optional if department codes are auto-generated; otherwise codes are entered manually |
| `designation_code_seq` | Optional |

A PostgreSQL sequence is concurrency-safe and avoids duplicate employee codes under concurrent creation. If a transaction rolls back, a gap is acceptable.

## 7. Migration Plan

| Phase | Migration | Contents |
|---|---|---|
| 2 | `Phase02_InitialDomain` | `departments`, `designations`, `employees`, `audit_logs`, sequences, constraints, indexes |
| 5 | `Phase05_AddIdentity` | Identity tables, `asp_net_users` custom columns, `employees.user_id` + FK, `login_history` |
| 8 | `Phase08_AddEmployeeDocuments` | `document_categories`, `employee_documents`, `employees.profile_photo_path` |
| 10 | `Phase10_AddAttendance` | `attendance_records` |
| 11 | `Phase11_AddLeave` | `leave_types`, `leave_requests`, `leave_balances` |
| 12 | `Phase12_AddPayroll` | `salary_components`, `salary_structures`, `salary_structure_lines`, `payroll_runs`, `payslips`, `payslip_lines` |
| 14 | `Phase14_AddSettings` | `system_settings`, `organizations` |

Rules:
- Each migration must be reviewed before `database update`.
- Never edit an applied migration; add a new migration.
- `dotnet ef migrations remove` is allowed only if the migration has **not** been applied to a shared database.
- Never drop the database to fix migration drift. Diagnose and correct with a new migration.
- Migrations are generated in `EmployeeManagement.Infrastructure/Data/Migrations`.

### 7.1 Phase 2 Implementation Notes

- The first migration is `20261205100135_Phase02_InitialDomain`; it is applied.
- `employee_code_seq` is a PostgreSQL `bigint` sequence. Application code will call `nextval` and format `EMP-00001` when employee creation is implemented in Phase 8.
- `employees.user_id` and `employees.profile_photo_path` are intentionally absent until Phase 5 and Phase 8, matching the migration plan.
- Soft-delete query filters are configured for `Department`, `Designation`, and `Employee`.
- Partial unique indexes use `WHERE is_deleted = false` for department name and designation title.
- `xmin` is mapped as a shadow `uint` property with `IsRowVersion()`. EF Core's Npgsql migration generator intentionally omits it from `CREATE TABLE`, so no physical `xmin` column is created; PostgreSQL supplies the system column.
- Enum columns store strings and are protected by the check constraints listed above.
- The database role `emp_app` owns the database; it is not a superuser.
- Phase 3 introduced no schema change and no migration. The repository/unit-of-work layer uses the existing Phase 2 model.

Commands (run from the solution root):

```powershell
dotnet ef migrations add Phase02_InitialDomain `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web `
  --output-dir Data/Migrations

dotnet ef database update `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web

dotnet ef migrations list `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web

dotnet ef migrations remove `
  --project EmployeeManagement.Infrastructure `
  --startup-project EmployeeManagement.Web
```

## 8. Seeding Strategy

Seeding uses idempotent code, not `HasData` for mutable data:

1. **Roles** — Administrator, Manager, Employee.
2. **Permissions** — all permission constants; Administrator receives all; Manager and Employee receive explicit subsets.
3. **Initial administrator** — created only when no administrator exists. Username, email, and password come from configuration/user secrets/environment. Password is never hard-coded. `must_change_password = true`.
4. **Default settings** — inserted only when missing.
5. **Organization** — a single row with reasonable defaults, editable later.

Seeders run at startup and log what they created. They must be safe to run repeatedly.

## 9. Transactions and Concurrency

Transactions (`IUnitOfWork.BeginTransactionAsync`) are required for:

- Leave approval: validate balance, update `leave_balances`, update `leave_requests`, write audit log.
- Payroll processing: create run, generate all payslips and lines, update run status.
- Employee creation with documents (if multiple writes).
- Any operation touching more than one aggregate that must be atomic.

Concurrency:
- `xmin` is configured as the concurrency token for mutable entities.
- On `DbUpdateConcurrencyException`, the service returns a conflict message asking the user to reload.
- Unique constraint violations are mapped to friendly validation errors (e.g., duplicate employee code/email).

## 10. Backup and Maintenance (Phase 16)

- Nightly `pg_dump` with retention; restore procedure documented and tested.
- File storage directory backed up together with the database (document metadata and files must stay consistent).
- Audit log retention policy defined by the organization.
- Index and bloat monitoring, `VACUUM`/`ANALYZE` handled by PostgreSQL autovacuum; reviewed during production readiness.
