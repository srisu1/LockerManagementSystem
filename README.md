# Locker Management System

A .NET 9 Web API for managing physical lockers and their assignments to users. Built during my internship at Global Square IT Company. The system supports user authentication with JWT, locker CRUD, assignment lifecycle, rate limiting and Swagger documentation.

## Tech stack

- C# 12
- .NET 9 Web API
- Microsoft SQL Server
- JWT Bearer authentication (`Microsoft.IdentityModel.Tokens`)
- AspNetCoreRateLimit  (IP based throttling)
- Swagger / OpenAPI with JWT bearer support
- API Versioning  (`Microsoft.AspNetCore.Mvc.Versioning`)

## Domain

Three core entities:

- **User**  ·  authenticated account holders (admin or user role)
- **Locker**  ·  the physical lockers, tracked by status (Available / Occupied)
- **LockerAssignment**  ·  the assignment of a locker to a user, with start and release dates

## Architecture

The project follows a layered Clean Architecture pattern within a single Web API project:

```
Controllers       ·  Auth, Lockers, Assignments
   ↓
Services          ·  AuthService, LockerService, AssignmentService  (with interfaces)
   ↓
Repositories      ·  UserRepository, LockerRepository, AssignmentRepository
   ↓
SQL Server
```

Cross-cutting concerns:
- `JwtHelper`  ·  issues and validates tokens
- `AspNetCoreRateLimit`  ·  10 requests / minute, 50 / hour per IP
- Swagger UI  ·  documents every endpoint and accepts a JWT bearer token

## How to run

1. Clone the repo
2. Restore packages: `dotnet restore`
3. Set up a SQL Server database and update the connection string in `appsettings.Development.json`
4. Run the API: `dotnet run`
5. Open Swagger at `http://localhost:5056/swagger`

```bash
git clone https://github.com/srisu1/LockerManagementSystem.git
cd LockerManagementSystem
dotnet restore
dotnet run
```

## Configuration

`appsettings.json` expects:

- `ConnectionStrings:DefaultConnection`  ·  SQL Server connection string
- `JwtSettings:SecretKey`  ·  HMAC-SHA256 signing key
- `JwtSettings:Issuer`  ·  token issuer
- `JwtSettings:Audience`  ·  token audience

## API endpoints (v1)

| Method | Route | Auth | Description |
|---|---|---|---|
| POST   | `/api/v1/auth/login`     | none      | Authenticate and receive a JWT |
| POST   | `/api/v1/auth/register`  | none      | Register a new user account |
| GET    | `/api/v1/lockers`        | required  | List all lockers |
| GET    | `/api/v1/lockers/{id}`   | required  | Get a single locker by id |
| POST   | `/api/v1/lockers`        | admin     | Create a new locker |
| PUT    | `/api/v1/lockers/{id}`   | admin     | Update a locker |
| DELETE | `/api/v1/lockers/{id}`   | admin     | Remove a locker |
| GET    | `/api/v1/assignments`    | required  | List assignments (admin sees all, user sees own) |
| POST   | `/api/v1/assignments`    | required  | Request a locker assignment |
| PATCH  | `/api/v1/assignments/{id}/release` | required | Release an active assignment |

## Project structure

```
LockerManagementSystem/
├── Controllers/
│   ├── AuthController.cs
│   ├── LockersController.cs
│   └── AssignmentsController.cs
├── Services/
│   ├── AuthService.cs
│   ├── LockerService.cs
│   └── AssignmentService.cs
├── Repositories/
│   ├── UserRepository.cs
│   ├── LockerRepository.cs
│   └── AssignmentRepository.cs
├── Models/
│   ├── User.cs
│   ├── Locker.cs
│   └── LockerAssignment.cs
├── DTOs/
├── Helpers/
│   └── JwtHelper.cs
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

## Security

- All passwords stored as BCrypt hashes
- JWT bearer tokens for stateless auth
- IP based rate limiting protects login and write endpoints
- `[Authorize]` attribute applied to every protected controller action

## What I learnt

- Building a fully wired .NET 9 Web API from scratch
- Setting up Clean Architecture inside a single project
- Configuring JWT authentication and validating tokens
- Wiring Swagger to accept and persist a JWT token in the UI
- Designing entity relationships for a real persistence layer
- Adding rate limiting as a non-intrusive cross cutting concern

## Author

Srisu Karki  ·  Backend Intern, Global Square IT Company  ·  December 2025
