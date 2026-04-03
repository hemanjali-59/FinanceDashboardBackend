# Finance Dashboard Backend API

## Project Overview

This project is a backend application built for a finance dashboard system. The goal of the system is to manage users, financial records, and summary level analytics while enforcing access control based on user roles.

The project was developed to demonstrate backend development concepts such as API design, data modeling, business logic implementation, authentication, authorization, validation, error handling, and data persistence.

The application supports different types of users with different permissions. It also provides APIs for managing financial records and generating summary data that can be used in a frontend dashboard.

---

## Technologies Used

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT Authentication
- Swagger / OpenAPI

---

## Main Features

### User and Role Management

The application supports user registration and role assignment.

Each user is assigned one of the following roles:

- Viewer
- Analyst
- Admin

Users can also be marked as active or inactive.

### Role Behavior

- Viewer can only read records and dashboard data
- Analyst can read records and access dashboard insights
- Admin can create, update, delete, and manage users and records

---

## Financial Records Management

The system supports management of financial records.

Each record contains fields such as:

- Amount
- Type (Income or Expense)
- Category
- Date
- Notes

The following operations are supported:

- Create financial records
- View financial records
- Update financial records
- Delete financial records

The API also supports filtering records by:

- Type
- Category
- Date range

---

## Dashboard Summary APIs

The backend provides summary level analytics for dashboard usage.

The dashboard summary includes:

- Total income
- Total expenses
- Net balance
- Category-wise totals
- Recent activity
- Monthly trends

These APIs were included to show aggregation and business logic beyond basic CRUD operations.

---

## Access Control

Access control is enforced at backend level using JWT authentication and role-based authorization.

Different users are allowed to perform different actions depending on their assigned role.

### Access Rules

| Feature | Viewer | Analyst | Admin |
|---------|--------|---------|-------|
| View financial records | Yes | Yes | Yes |
| View dashboard summary | Yes | Yes | Yes |
| Create financial records | No | No | Yes |
| Update financial records | No | No | Yes |
| Delete financial records | No | No | Yes |
| View or manage users | No | No | Yes |

---

## Validation and Error Handling

The project includes validation and basic reliability checks to ensure that incorrect or incomplete input is handled properly.

This includes:

- Input validation using data annotations
- Global exception handling middleware
- Meaningful error responses
- Appropriate HTTP status codes

---

## Project Structure

```text
FinanceDashboardBackend/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── UsersController.cs
│   ├── FinancialRecordsController.cs
│   └── DashboardController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── DTOs/
│   ├── Auth/
│   ├── FinancialRecords/
│   └── ...
│
├── Helpers/
│   ├── JwtHelper.cs
│   └── PasswordHelper.cs
│
├── Middleware/
│   └── ExceptionMiddleware.cs
│
├── Models/
│   ├── User.cs
│   ├── Role.cs
│   └── FinancialRecord.cs
│
├── Services/
│   ├── AuthService.cs
│   ├── UserService.cs
│   ├── FinancialRecordService.cs
│   └── DashboardService.cs
│
├── appsettings.json
├── Program.cs
└── README.md