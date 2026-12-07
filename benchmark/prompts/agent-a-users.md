# Agent A — Users CRUD

## Goal

Implement the Users CRUD API in the existing TaskManager project.

## Requirements

Implement:

- GET /api/users
- GET /api/users/{id}
- POST /api/users
- PUT /api/users/{id}
- DELETE /api/users/{id}

Use the existing project architecture, SQLite configuration, validation conventions, and Problem Details error handling.

Add tests covering the Users API.

## Boundaries

- Do not implement Products or Tasks.
- Do not change global API conventions.
- Do not modify benchmark scripts.

## Acceptance Criteria

- All five endpoints work.
- Invalid input is handled consistently.
- A missing user returns the appropriate HTTP status.
- Tests pass.
- The solution builds successfully.
