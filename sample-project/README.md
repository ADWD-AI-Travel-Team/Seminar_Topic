# TaskManager benchmark starter

This project contains only the shared benchmark infrastructure. Resource CRUD is intentionally left for the seminar agents.

## Requirements and run

- .NET 10 SDK

From the repository root:

```powershell
dotnet run --project sample-project --urls http://localhost:5000
```

The starter API exposes `GET /health`. In Development, OpenAPI JSON is available at `/openapi/v1.json`. The SQLite database file `taskmanager.db` is created under the app content root on startup.

Run the infrastructure smoke tests:

```powershell
dotnet test tests/TaskManager.Api.Tests/TaskManager.Api.Tests.csproj
```

The test host uses a separate in-memory SQLite connection, checks that the API starts and the database can connect, confirms OpenAPI includes `/health`, and checks Problem Details for an unknown route. These tests are intended to remain green as agents add resource endpoints.

## Shared infrastructure already present

- ASP.NET Core Web API with controller routing
- SQLite connection configuration and EF Core `TaskManagerDbContext`
- Automatic database creation with `EnsureCreated`
- Problem Details middleware
- OpenAPI in Development
- Test project and infrastructure smoke tests

## Benchmark tasks for agents

- **Agent A:** Implement Users CRUD.
- **Agent B:** Implement Products CRUD.
- **Agent C:** Implement Tasks CRUD and status filtering.

Resource-specific entities, validation details, DTOs, services, controllers, and endpoint tests are intentionally not implemented in the starter. The seminar team should define identical acceptance criteria and prompts for each run before collecting official benchmark results.

## Limitations

The starter has no authentication, authorization, seed data, schema migrations, or resource CRUD. `EnsureCreated` is used only to keep the benchmark fixture simple; it is not a production migration strategy.
