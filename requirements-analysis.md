# Requirements Analysis

## Problem Statement

Build a support ticket management system that lets users create and track tickets through a defined lifecycle, add comments, search/filter tickets, and persist data across restarts.

## Functional Requirements

### Core

1. **Tickets** — CRUD operations with title, description, priority, status, assignment, and audit timestamps.
2. **Comments** — Add and list comments on tickets.
3. **Search & Filter** — Keyword search on title/description; filter by status.
4. **State Machine** — Enforce valid status transitions only.
5. **Persistence** — SQLite database survives restarts.
6. **Validation** — Reject invalid records and transitions at the API layer.

### Users

- Seeded reference users only (no full user CRUD in core scope).

### Non-Functional

- Service layer between controllers and data access.
- Integration tests for state machine.
- No secrets in repository.
- Lifecycle documentation artifacts.

## State Machine Rules

| From | To |
|------|-----|
| Open | In Progress |
| In Progress | Resolved |
| Resolved | Closed |
| Open | Cancelled |
| In Progress | Cancelled |

All other transitions are invalid.

## Out of Scope (Stretch)

- Authentication and role-based access control
- Advanced filters (priority, assignee), sorting, pagination
- Swagger/OpenAPI, Docker, CI
