# Gia Sach API

Clean Architecture backend for "Gia sach cua toi".

## Projects

- `GiaSach.Domain`: entities, enums, result pattern.
- `GiaSach.Application`: use-case abstractions, DTOs, response models.
- `GiaSach.Infrastructure`: EF Core PostgreSQL, JWT, password hashing, file storage, image processing.
- `GiaSach.Api`: HTTP API, versioning, auth, middleware, controllers.

## Run locally

```powershell
docker compose -f ..\..\deploy\compose\docker-compose.yml up -d postgres
dotnet restore GiaSach.slnx
dotnet run --project src\GiaSach.Api
```

Health endpoint:

```txt
GET http://localhost:5000/api/v1/health
```
