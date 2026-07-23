# Specification

See repository root `requirements-analysis.md`, `api-contract.md`, and `acceptance-criteria.md` for full details.

## Entities

- User (seeded): id, name, email, role
- Ticket: id, title, description, priority, status, assignedTo, createdBy, createdAt, updatedAt
- Comment: id, ticketId, message, createdBy, createdAt

## State Machine

- Open → In Progress
- In Progress → Resolved
- Resolved → Closed
- Open → Cancelled
- In Progress → Cancelled

## Mandatory Tests

Integration tests for all valid and invalid status transitions.
