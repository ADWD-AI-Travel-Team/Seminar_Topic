# F5 — Several Agents in Parallel with Git Worktrees

CSC13114 · 23KTPM1 · Seminar study

This repository uses a small ASP.NET Core TaskManager API as the shared
fixture for a controlled comparison of sequential and parallel AI coding
agents. The study measures completion time and the cost of conflicts and
integration; it must report measured results, not assumed benefits.

## Research question

> Does running multiple AI coding agents in parallel using Git Worktrees
> reduce development time compared with running the same agents
> sequentially, and what is the cost in merge conflicts and integration
> effort?

## Benchmark base commit

The team-designated starting snapshot for benchmark runs is:

```text
BASE_COMMIT=395642ebd08b9584c2c8fa0fea7c31768aeec991
```

Start every run and all task worktrees from this exact commit. Use the same
snapshot, agent prompts, task acceptance criteria, agent/model configuration,
integration procedure, merge order, and tests in both conditions. To isolate
scheduling, use the same worktree isolation in both: run tasks one at a time
for the sequential baseline, and concurrently for the parallel condition.
Record any approved deviation and its effect on comparability.

## TaskManager fixture

The starter provides shared infrastructure only; the feature tasks below
are intentionally left for the agents.

- ASP.NET Core Web API with controller routing.
- SQLite configuration and an EF Core `TaskManagerDbContext`.
- Automatic database creation with `EnsureCreated`.
- Problem Details error handling and OpenAPI in Development.
- `GET /health` as the starter endpoint.
- Infrastructure smoke tests in `tests/TaskManager.Api.Tests/`.

### Agent tasks

| Agent | Assigned task |
| --- | --- |
| A | Users CRUD |
| B | Products CRUD |
| C | Tasks CRUD and status filtering |

Define and freeze equivalent task instructions and acceptance criteria before
official runs. Keep each agent in its own worktree when running in parallel;
never let agents write to the same working directory concurrently. Select and
document a deterministic integration order before collecting results.

## Prerequisites

- Git with Git Worktree support.
- .NET 10 SDK.

## Clone, test, and run the starter

Clone the repository, then check out the designated base commit in that clean
clone:

```powershell
git clone <repository-url> Seminar_Topic
Set-Location Seminar_Topic
git switch --detach 395642ebd08b9584c2c8fa0fea7c31768aeec991
dotnet test tests/TaskManager.Api.Tests/TaskManager.Api.Tests.csproj
dotnet run --project sample-project --urls http://localhost:5000
```

The API listens at `http://localhost:5000`; its starter endpoint is
`GET /health`. OpenAPI JSON is available at `/openapi/v1.json` in the
Development environment. The SQLite database file is created under the
application content root.

The test host uses a separate in-memory SQLite connection and checks API
startup/database connectivity, the OpenAPI health route, and Problem Details
for an unknown route. These are fixture smoke tests, not tests for the agents'
resource implementations.

## Measurement and results

The two conditions should differ only in task scheduling:

| Condition | Task execution |
| --- | --- |
| Baseline | The same agent tasks run sequentially in separate worktrees. |
| Parallel | The same agent tasks run concurrently, each in its own worktree. |

Before official runs, define the start and finish events for total completion
time, the counting rule for merge conflicts, and the start and end events for
integration effort. Report units, all attempts (including failures), median,
and spread; retain raw logs and environment/configuration metadata under
`results/`.

The `dotnet test` command above verifies the starter only; it is not the
benchmark measurement command. A reproducible measurement command and raw
run artifacts must be provided before reporting official results. No
benchmark results are claimed by this README.

## Known limitations

The starter has no Users, Products, or Tasks implementation, authentication,
authorization, or seed data. It uses `EnsureCreated` to keep the fixture
simple; this is not a production migration strategy. The task acceptance
criteria, conflict-counting rule, and measurement runner must be finalized
before official data collection.
