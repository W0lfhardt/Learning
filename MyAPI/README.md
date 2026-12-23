# Product API — ASP.NET Core

<img src="https://raw.githubusercontent.com/W0lfhardt/w0lfhardt/main/assets/portfolio-learning.jpg" width="600" alt="Developer workspace" />

A small layered educational CRUD API: Controller / DTO → BLL → DAL → SQL Server or optional ephemeral demo storage.

## Quick start (no database)

Requires .NET 10 SDK. From this directory:

```bash
DemoMode=true ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://127.0.0.1:5080
```

Open http://127.0.0.1:5080/swagger. This is a local demonstration without authentication; do not expose it on the internet. Demo mode stores data in memory and resets on restart.

For SQL Server, apply [schema.sql](schema.sql) to a dedicated database and provide a valid connection string via user secrets or the ConnectionStrings__DefaultConnection environment variable; do not commit credentials. DemoMode is disabled by default.

## Validation

```bash
dotnet build MyAPI.sln
python3 smoke_test.py
dotnet list MyAPI.sln package --vulnerable --include-transitive
```

The smoke test checks HTTP CRUD, filtering, validation and missing-resource responses in demo mode. SQL Server integration has not been validated in this maintenance pass.

## Authorship

Original coursework by Anthony Mets. December 2026 maintenance with Leona / ChatGPT: duplicate controller repair, dependency updates, demo repository, SQL schema, smoke tests and documentation.

## Engineering checks

`dotnet build MyAPI.sln -warnaserror:NU1901,NU1902,NU1903,NU1904` builds
all projects and rejects NuGet vulnerability warnings. `dotnet format
whitespace MyAPI.sln --verify-no-changes` checks formatting.

`dotnet test MyAPI.sln --collect:"XPlat Code Coverage"` verifies the product
service, repository contract, immutable storage snapshots, filters, pagination,
updates, deletion and missing-product behaviour. Coverlet produces Cobertura
coverage reports; CI archives the artifact. The HTTP smoke test independently
exercises the running API in its isolated in-memory demo mode.

SQL Server is a separate persistence adapter. The automated tests do not
establish SQL Server integration compatibility; a configured disposable SQL
Server instance is needed for that. This is a learning project, not a publicly
deployed authenticated product service. Quality tooling and added tests were
AI-assisted.
