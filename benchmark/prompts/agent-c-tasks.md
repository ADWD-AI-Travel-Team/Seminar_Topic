# Agent C — Tasks CRUD and Status Filtering

## Goal

Implement the Tasks API in the existing TaskManager project.

## Requirements

Implement:

- GET /api/tasks
- GET /api/tasks/{id}
- POST /api/tasks
- PUT /api/tasks/{id}
- DELETE /api/tasks/{id}

A task must support these statuses:

- Todo
- InProgress
- Done

Implement status filtering:

- GET /api/tasks?status=Todo
- GET /api/tasks?status=InProgress
- GET /api/tasks?status=Done

Use the existing project architecture, SQLite configuration, validation conventions, and Problem Details error handling.

Add tests covering CRUD and status filtering.

## Boundaries

- Do not implement Users or Products.
- Do not change global API conventions.
- Do not modify benchmark scripts.

## Acceptance Criteria

- All CRUD endpoints work.
- Status filtering returns only matching tasks.
- Invalid status input is handled consistently.
- Tests pass.
- The solution builds successfully.
