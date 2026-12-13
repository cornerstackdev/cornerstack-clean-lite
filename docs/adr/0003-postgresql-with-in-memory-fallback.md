# 3. PostgreSQL, with an in-memory fallback

Status: accepted

## Context
The starter needs real persistence, but trying it should not require installing a database.

## Decision
With `ConnectionStrings:Default` set, the API uses PostgreSQL through EF Core 10. Without it, it uses in-memory repositories.

## Consequences
Tests and a first run need only the .NET SDK. The in-memory stores are for trying the code only: data is lost on restart, and they do not enforce the database's constraints. Always set a connection string in a deployed environment.
