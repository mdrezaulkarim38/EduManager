# EduManager - School & Tuition Management System

A comprehensive school management system built with ASP.NET Core MVC following Clean Architecture principles. Manages students, teachers, admissions, attendance, tuition fees, exams, assignments, and more.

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
