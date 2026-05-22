# Multi-Tenant Order Management System API

A scalable REST API built with ASP.NET Core 10, PostgreSQL, and Redis.

## Tech Stack
- ASP.NET Core 10
- PostgreSQL + EF Core (Code First)
- Redis (Distributed Caching)
- JWT Authentication + Refresh Tokens
- Serilog, FluentValidation, Swagger

## Getting Started

### Prerequisites
- .NET 10 SDK
- PostgreSQL
- Redis

### Run Locally
```bash
dotnet run --project OrderManagement.API
```

### Run with Docker
```bash
docker-compose up --build
```

### Default Credentials
- Admin: `admin@example.com` / `Admin@123`
- Tenant ID: `fe4d6d27-06eb-4af1-9b3d-5fdb6686a34e`

## Architecture
OrderManagement.API          → Controllers, Middleware
OrderManagement.Application  → DTOs, Interfaces, Validators
OrderManagement.Domain       → Entities, Enums
OrderManagement.Infrastructure → EF Core, Services, Redis
OrderManagement.Tests        → Unit Tests

## Design Decisions
- PostgreSQL used instead of SQL Server (functionally identical with EF Core)
- Global EF Core query filters enforce tenant isolation automatically
- Refresh tokens are rotated on each use (security best practice)
- Soft delete — records are never physically removed
- Redis cache invalidated on every product write
