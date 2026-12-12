# Changelog

## Unreleased
- Projects are scoped to the signed-in user.
- JWT auth: register and login, protected Projects endpoints.
- PostgreSQL persistence with EF Core 10 and an initial migration (in-memory fallback when no connection string is set).
- ProblemDetails error handling for validation, conflict and unauthorised errors.
- Integration tests for auth and protected endpoints.
- Initial skeleton: layers, Projects sample, tests.
