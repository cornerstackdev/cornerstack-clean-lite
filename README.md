# Cornerstack Clean Lite

A free, minimal Clean Architecture starter for **.NET 10**: Domain, Application, Infrastructure and Api layers, plain handlers (no MediatR), and a Projects/Tasks sample.

> Status: skeleton. JWT auth and PostgreSQL persistence are next.

## Quick start
```bash
git clone https://github.com/cornerstackdev/cornerstack-clean-lite.git
cd cornerstack-clean-lite
dotnet test
dotnet run --project src/Cornerstack.Api
```
Then `GET /health` and `GET /api/projects`.

## Structure
```
src/
  Cornerstack.Domain          entities and rules, no dependencies
  Cornerstack.Application     handlers (IHandler<TRequest,TResponse>), DTOs, interfaces
  Cornerstack.Infrastructure  persistence (in-memory for now)
  Cornerstack.Api             minimal API endpoints
tests/
  Domain.Tests, Application.Tests, Api.IntegrationTests
```
Dependencies point inward: Domain <- Application <- Infrastructure and Api.

## Lite vs full kit
| | Lite (free) | Full kit |
|---|---|---|
| .NET 10 layers + sample feature | yes | yes |
| Auth | JWT only | JWT + refresh tokens, Entra ID |
| Database | PostgreSQL | PostgreSQL and SQL Server |
| Angular client | no | yes |
| Docker, CI pipelines | no | yes |
| ADRs, C4, AI rules | 3 ADRs | full set |

**Get the full kit:** link coming soon.

## License
MIT. See [LICENSE](LICENSE).
