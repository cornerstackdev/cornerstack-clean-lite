# Cornerstack Clean Lite

A free, minimal Clean Architecture starter for **.NET 10**: Domain, Application, Infrastructure and Api layers, plain handlers (no MediatR), and a Projects/Tasks sample.

## Quick start
```bash
git clone https://github.com/cornerstackdev/cornerstack-clean-lite.git
cd cornerstack-clean-lite
dotnet test
dotnet user-secrets init --project src/Cornerstack.Api
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -hex 32)" --project src/Cornerstack.Api
dotnet run --project src/Cornerstack.Api
```
You need the .NET 10 SDK, but no database: without a connection string the API uses an in-memory store. Then open `http://localhost:5143/health`. On Windows, run these commands in Git Bash or WSL.

## Authentication (JWT)
`POST /api/auth/register` and `POST /api/auth/login` return a short-lived access token (15 minutes). `/api/projects` requires `Authorization: Bearer <token>`. Passwords are hashed with the ASP.NET Core Identity hasher.

The API will not start without a signing key of at least 32 characters. The quick start stores it in user-secrets, which keeps it out of source control. In CI or containers, set `Jwt__SigningKey` from your secret store. Tests generate a throwaway key per run.

## PostgreSQL
Bring your own PostgreSQL 14+ and set the connection string (user-secrets or an environment variable, never in `appsettings`):
```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Database=cornerstack;Username=...;Password=..." --project src/Cornerstack.Api
dotnet tool install --global dotnet-ef    # once
dotnet ef database update -p src/Cornerstack.Infrastructure -s src/Cornerstack.Api
dotnet run --project src/Cornerstack.Api
```

## Structure
```
src/
  Cornerstack.Domain          entities and rules, no dependencies
  Cornerstack.Application     handlers (IHandler<TRequest,TResponse>), DTOs, interfaces
  Cornerstack.Infrastructure  EF Core 10 + PostgreSQL (in-memory fallback), JWT and password hashing
  Cornerstack.Api             minimal API endpoints
tests/
  Domain.Tests, Application.Tests, Api.IntegrationTests
```
Dependencies point inward: Domain <- Application <- Infrastructure and Api.

## Lite vs full kit
| | Lite (free) | Full kit |
|---|---|---|
| .NET 10 layers + sample feature | yes | yes |
| Auth | JWT (access token) | JWT + rotating refresh tokens |
| Database | PostgreSQL | PostgreSQL and SQL Server |
| Angular client | no | yes |
| Docker, CI pipelines | no | yes |
| Decision records | [3](docs/adr) | 9 |
| C4 diagrams, AI rules files | no | yes |

**Full kit:** coming soon.

## License
MIT. See [LICENSE](LICENSE).
