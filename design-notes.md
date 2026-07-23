# Design Notes

## Architecture

```
React UI  →  REST API (Controllers)  →  Services  →  EF Core DbContext  →  SQLite
```

Controllers delegate to services; services own business rules including the state machine.

## Entities

- **User** — Seeded reference data for creators, assignees, and comment authors.
- **Ticket** — Core aggregate with status, priority, and relationships.
- **Comment** — Child of Ticket; cascade delete on ticket removal.

## State Machine

Implemented as a static rules map in `TicketStateMachine`:

- Terminal states: `Closed`, `Cancelled` (no outbound transitions).
- `ValidateTransition` throws `InvalidStatusTransitionException`; controller maps to HTTP 400.

## API Design

- Status updates use `PATCH /api/tickets/{id}/status` to separate lifecycle changes from field edits.
- Search is case-insensitive substring match on title and description.
- Errors return `{ "message": "..." }` for consistent frontend handling.

## Frontend

- Single-page layout: sidebar (list + filters) + detail panel.
- Status action buttons derived from `STATUS_TRANSITIONS` map (mirrors backend rules).
- Loading, empty, success, and error states for list, detail, and transitions.

## Trade-offs

- **SQLite** chosen for zero-config persistence; easy to swap for PostgreSQL later.
- **EnsureCreated** instead of migrations for assessment simplicity.
- **No auth** — users selected from seeded list in UI (stretch goal deferred).
