# EduManager - School, University & Coaching Management System (SaaS-ready)

A comprehensive, multi-module education management system built with ASP.NET Core MVC following Clean Architecture principles. It unifies **School**, **University**, and **Coaching** workflows in one codebase, and is designed to be sold as a **SaaS product**: a System Admin creates tenant clients (School/University/Coaching), gives each an Admin login, and each client manages only its own students, teachers, fees, and modules.

Manages students, teachers, admissions, attendance, tuition fees, exams, results, assignments, university enrollment/grading, coaching batches & mock tests, and more.

## Architecture

The solution follows Clean Architecture with 4 layers:

```
EduManager.sln
├── EduManager.Domain          # Entities, Enums, Base classes
├── EduManager.Application     # DTOs, Interfaces, Services
├── EduManager.Infrastructure  # EF Core DbContext, Repositories, Session/Auth
└── EduManager.Web             # MVC Controllers, Views, Auth filter
```

## Tech Stack

- **.NET 10** / ASP.NET Core MVC
- **Entity Framework Core** + SQL Server
- **Custom Role-Based Authentication** (session-based, no Identity)
- **Bootstrap 5** UI

## User Roles

| Role | Access |
|------|--------|
| Admin | Full system access |
| Teacher | Students, Attendance, Assignments, Results |
| Student | View own records (future) |
| Accountant | Tuition fees, Payments, Expenses |
| OfficeAssistant | Admissions, Attendance, Classes |

## Features

- Dashboard with real-time overview
- Student Information Management
- Admission Management
- Class & Section Management
- Attendance Tracking
- Tuition Fee & Payment Management
- Exam & Result Management
- Assignment & Submission Tracking
- Class Routine / Timetable
- Guardian & Parent Communication
- Notice & Event Publishing
- Expense Tracking
- Document & Certificate Management
- Reports & Analytics
- System Settings

## Getting Started

1. **Update connection string** in `EduManager.Web/appsettings.json`

2. **Apply migrations**:
   ```bash
   dotnet ef database update --project EduManager.Infrastructure --startup-project EduManager.Web
   ```

3. **Run the application**:
   ```bash
   dotnet run --project EduManager.Web
   ```

4. Register as Admin and start managing.

> **Note:** Today the app runs as a single tenant (one institution type via Settings). To sell it to many clients, follow the **Phase 6 — SaaS / Multi-Tenant** plan below (System Admin → create clients → per-client Admin → tenant-scoped data).

## Development Plan — Unified School, University & Coaching System

### Design Decisions

- **One system, configurable type**: A single deployment; the institution type (School / University / Coaching) is set via system settings. The domain model supports all three academic structures simultaneously.
- **Keep existing conventions**: `BaseEntity` (Guid PK, `CreatedAt`, `IsActive`), Guid foreign keys, repository/service/controller pattern, `[EduAuthorize]` role checks.
- **Backward compatible**: Extend the current model rather than refactoring it.

### Current State (Phases 1–5 — what is built today)

The app today is **single-tenant**: there is one `Institution` record (the service reads the first row), one global `InstitutionType`, and all users log into the same system. The module you see depends on that one type.

| Phase | Module group | What it includes | Institution type |
|-------|--------------|------------------|------------------|
| 1 — Foundation | Institutions & Academic Years | `Institution` (with `InstitutionType`), `AcademicYear`, settings page to pick the type | All |
| 2 — University | Departments, Programs, Courses, Terms, Enrollments, Grading | Departments, Programs, Academic Terms, Courses (code/credits/grading), Enrollments, Course Enrollments, Grading Schemes, Semester Results (GPA/CGPA) | University |
| 3 — School | Exams, Results, Communication, Admin | Exams, Results, Assignments (+ submissions), Class Routines, Guardians, Messages, Notices, Events, Expenses, Documents, Certificates, System Settings | School |
| 4 — Coaching | Batches, Tests, Payments | Batches, Batch Fee Plans, Mock Tests (+ results), Batch Routines, Notifications (SMS/email) | Coaching |
| 5 — Reports & Polish | Reports, analytics, printable output | Dashboard widgets per institution type, Reports (attendance, fees, exam performance, expenses) + CSV export, printable receipts & certificates, institution-type-aware sidebar | All |

**Shared core (all types):** Auth/Login, Dashboard, Students, Teachers, Classes & Subjects, Attendance, Tuition/Payments.

### Roadmap

**Phase 1 — Multi-Institution Foundation**
- `Institution` entity with `InstitutionType` (School/University/Coaching)
- `AcademicYear` entity
- Extend `SchoolClass` to link to Program, Batch and Academic Year
- Settings page / seed data to select the institution type

**Phase 2 — University Modules**
- Departments, Programs, Academic Terms (Semesters), Courses (code, credit hours, grading)
- Enrollment / Semester Registration, Grading Scheme, GPA/CGPA calculation
- Transcripts

**Phase 3 — School Exams, Results & Remaining Modules**
- Exams & Results (mark entry, grade computation)
- Assignments & Submissions
- Class Routine / Timetable
- Guardians & Messages (communication)
- Notices & Events
- Expenses
- Documents & Certificates
- System Settings

**Phase 4 — Coaching Modules**
- Batches (name, timing, room, capacity)
- Batch fee plans
- Mock tests & batch performance reports
- Batch-wise class routines
- SMS/email notifications for parents/guardians

**Phase 5 — Reports, Analytics & Polish**
- Dashboard widgets per institution type
- Reports: attendance, fee collection, exam performance, expenses
- Export to Excel/PDF, printable receipts & certificates
- Navigation/layout adapting to the configured institution type

### Implementation Order

Each phase ends with a successful build (`dotnet build`) and an EF Core migration.

1. Phase 1 — foundation entities + migration
2. Phase 2 — university modules
3. Phase 3 — school modules (closes existing gap)
4. Phase 4 — coaching modules
5. Phase 5 — reports & polish

---

## Phase 6 — SaaS / Multi-Tenant (sell one system to many clients)

### The goal

You (the **System Admin**) sell one copy of EduManager to many clients. Each client is an **institution** of exactly one type (School, University, or Coaching). You:

1. Create the client institution and choose its type → this **enables only that client's module group**.
2. Create an **Admin account** for that institution and hand it to the client.
3. That institution's Admin then manages their own students, teachers, classes, fees, etc.
4. Every institution sees **only its own data** — data is isolated between tenants.

### Roles

| Role | Who | Sees |
|------|-----|------|
| `SystemAdmin` (new) | You | All institutions, create clients, create institution Admins, enable/disable modules |
| `Admin` | Institution owner | Only their own institution's modules & data |
| `Teacher` / `Student` / `Accountant` / `OfficeAssistant` | Institution staff/students | Only data inside their own institution |

### Module groups per client type

| Client type | Enabled modules (what their sidebar shows) |
|-------------|---------------------------------------------|
| School | Classes, Subjects, Students, Attendance, Exams, Results, Assignments, Class Routines, Guardians, Messages, Notices, Events, Expenses, Documents, Certificates, Tuition/Payments |
| University | Departments, Programs, Courses, Academic Terms, Enrollments, Course Enrollments, Grading Schemes, Semester Results, Students, Teachers, Tuition/Payments |
| Coaching | Batches, Batch Fee Plans, Mock Tests, Batch Routines, Notifications, Students, Teachers, Payments |

### Implementation steps (in order)

1. **Add `SystemAdmin` to `UserRole`** (`EduManager.Domain/Enums/UserRole.cs`).

2. **Add `InstitutionId` to `User`** — a `Guid?` foreign key to `Institution`. This is the tenant key; the migration adds `InstitutionId` to the `Users` table.

3. **Seed a System Admin** — an `AuthService`/`SystemSettings` one-time seed that creates a `SystemAdmin` login (email + password) so you can get in on a fresh DB. Update the README "Test logins" section with it.

4. **Session carries the tenant** — add `InstitutionId` to `UserSession` and `SessionManager`; `AuthService.LoginAsync` returns the user's `InstitutionId`; `AuthController` stores it in session.

5. **Make `InstitutionService` tenant-aware** — stop using `FirstOrDefault()`. Add `GetByIdAsync(Guid)` and a way to resolve "the current user's institution" from the session (e.g. `GetCurrentAsync()`). The `_Layout.cshtml` already reads the institution type for nav; point it at the *current user's* institution, not the first row.

6. **New System Admin area** — controllers + views for:
   - `SystemAdmin/Institutions` — list, create (name + type + contact), edit, activate/deactivate clients.
   - Creating an institution **Admin user** together with the institution (email + password + role `Admin` bound to that `InstitutionId`).
   - `SystemAdmin/Dashboard` — client count, active clients, quick links.

7. **Tenant isolation on queries** — every service/query filters by the logged-in user's `InstitutionId`. Two options:
   - **Option A (recommended): `InstitutionId` column on the main data tables** (Student, Teacher, Class, Course, Batch, Payment, Result, etc.) and a `TenantScope` helper that every service applies.
   - **Option B: separate database per client** — cleaner isolation, but more deployment/infra overhead.
   - Start with **A**: add `InstitutionId` to `User` now; add it to the data entities as you enable each module group. Gate the whole feature behind "SystemAdmin creates client → client Admin exists → that Admin's users are all scoped".

8. **Restrict public registration** — turn off open `AuthController.Register` for normal users; new accounts are created by an institution Admin inside their own tenant (or by SystemAdmin during onboarding). Only the seeded SystemAdmin and institution Admins create users.

9. **Server-side module gating** — the sidebar already hides coaching links by institution type; add the same check to controllers (`[EduAuthorize]` + an institution-type check) so a School client cannot hit `/Batches` even by URL.

10. **Polish** — show the client's institution name/logo in the header (from their `Institution` record), and make the login page tenant-friendly.

### Suggested data model changes

```csharp
public enum UserRole { SystemAdmin, Admin, Teacher, Student, Accountant, OfficeAssistant }

public class User : BaseEntity
{
    public Guid? InstitutionId { get; set; }   // NEW — tenant key
    public Institution? Institution { get; set; }
    // ...existing fields...
}

// Optional once per data entity (Student, Teacher, SchoolClass, Course, Batch, Payment, ...):
public Guid InstitutionId { get; set; }
public Institution? Institution { get; set; }
```

### Workflow for onboarding a client

1. You log in as `SystemAdmin`.
2. "Institutions" → "Create client" → enter name, choose type (School/University/Coaching), save.
3. "Create Admin" on that client → enter name, email, password → a `User` with role `Admin` + that `InstitutionId` is created.
4. Give the client the login URL + credentials.
5. Client Admin logs in → sees only their module group, creates students/teachers/classes/fees.
6. SystemAdmin can deactivate a client anytime (set `IsActive = false` → login blocked).

### Build / verify

- Run `dotnet build EduManager.slnx` — keep 0 warnings / 0 errors.
- Each step ends with an EF Core migration: `dotnet ef migrations add <Name> --project EduManager.Infrastructure --startup-project EduManager.Web` then `dotnet ef database update --project EduManager.Infrastructure --startup-project EduManager.Web`.
- Test: create one School + one Coaching client, log into each, confirm each sees only its own data and module links.
