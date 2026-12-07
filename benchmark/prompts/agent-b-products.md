# Agent B — Products CRUD

## Goal

Implement the Products CRUD API in the existing TaskManager project.

## Requirements

Implement:

- GET /api/products
- GET /api/products/{id}
- POST /api/products
- PUT /api/products/{id}
- DELETE /api/products/{id}

Use the existing project architecture, SQLite configuration, validation conventions, and Problem Details error handling.

Add tests covering the Products API.

## Boundaries

- Do not implement Users or Tasks.
- Do not change global API conventions.
- Do not modify benchmark scripts.

## Acceptance Criteria

- All five endpoints work.
- Invalid input is handled consistently.
- A missing product returns the appropriate HTTP status.
- Tests pass.
- The solution builds successfully.
