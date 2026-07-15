# Product Management API

A RESTful Product Management API built using **ASP.NET Core 8** following **Clean Architecture** principles. This project demonstrates industry best practices including JWT Authentication, Repository Pattern, Dependency Injection, Validation, Logging, Exception Handling, API Versioning, Swagger Documentation, and Unit Testing.

---

## Features

- Product CRUD Operations
- Clean Architecture
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- SQL Server Database
- JWT Authentication
- Refresh Token Support
- Role-Based Authorization Ready
- Global Exception Handling Middleware
- Serilog Logging
- FluentValidation
- AutoMapper
- Swagger / OpenAPI Documentation
- API Versioning
- Action Filters
- XML API Documentation
- Unit Testing using xUnit

---

## Project Structure

```
ProductManagementAPI
│
├── API
│   ├── Controllers
│   ├── Middleware
│   ├── Filters
│   ├── Program.cs
│
├── Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Mapping
│   ├── Services
│   └── Validators
│
├── Domain
│   ├── Entities
│
├── Infrastructure
│   ├── Data
│   ├── Identity
│   ├── Logging
│   ├── Repositories
│
└── ProductManagementAPI.Tests
```

---

## Technologies Used

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- Serilog
- Swagger / OpenAPI
- FluentValidation
- AutoMapper
- xUnit
- Git & GitHub

---

## Architecture

The project follows **Clean Architecture**, separating responsibilities into independent layers.

- API Layer
- Application Layer
- Domain Layer
- Infrastructure Layer

This improves maintainability, scalability, and testability.

---

## Authentication

JWT Authentication has been implemented.

### Login

```
POST /api/Auth/Login
```

Returns

- Access Token
- Refresh Token

### Refresh Token

```
POST /api/Auth/RefreshToken
```

Generates a new Access Token using the Refresh Token.

### Logout

```
POST /api/Auth/Logout
```

Revokes the Refresh Token.

---

## Product APIs

| Method | Endpoint | Description |
|---------|----------|-------------|
| POST | `/api/Products` | Add Product |
| GET | `/api/Products` | Get All Products |
| GET | `/api/Products/{id}` | Get Product By Id |
| PUT | `/api/Products/{id}` | Update Product |
| DELETE | `/api/Products/{id}` | Delete Product |

---

## Validation

FluentValidation is used to validate incoming requests before they reach the business logic.

Examples:

- Product Name is required
- Product Price must be greater than zero
- Product Quantity cannot be negative

---

## Logging

Serilog has been integrated for application logging.

Features:

- Console Logging
- File Logging
- Request Logging
- Exception Logging

---

## Exception Handling

A custom Global Exception Middleware has been implemented.

It returns consistent JSON responses for unhandled exceptions.

Example:

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred."
}
```

---

## Swagger

Swagger UI is enabled for testing APIs.

Features:

- Interactive API Documentation
- JWT Authorization Support
- XML Comments

---

## Unit Testing

Unit tests are implemented using **xUnit**.

Tests cover:

- Product Service
- Repository Layer
- Business Logic

---

## Getting Started

### Clone Repository

```bash
git clone https://github.com/<your-username>/ProductManagementAPI.git
```

### Navigate

```bash
cd ProductManagementAPI
```

### Restore Packages

```bash
dotnet restore
```

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project API
```

---

## Configuration

Update the following in **appsettings.json**

```json
ConnectionStrings
JwtSettings
```

Configure:

- SQL Server Connection String
- JWT Secret Key
- Issuer
- Audience

---

## Design Patterns Used

- Clean Architecture
- Repository Pattern
- Dependency Injection
- SOLID Principles

---

## Future Enhancements

- Docker Support
- Redis Caching
- Pagination
- Filtering & Sorting
- Search
- Role-Based Authorization
- CI/CD Pipeline
- Azure Deployment

---

## Author

**Prachi Belhekar**

Software Engineer | .NET Developer

---

## License

This project was developed as part of a Technical Assessment for evaluation purposes.
