# Pull Request Description

## Summary

Implements a full-stack Support Ticket Management System per the project specification:

- .NET 8 Web API with ticket CRUD, comments, search/filter, and strict status state machine
- React + TypeScript frontend with ticket management UI
- SQLite persistence with seeded users
- 18 integration tests proving valid transitions succeed and invalid transitions fail
- Complete lifecycle documentation artifacts

## Changes

### Backend (`backend/`)

- Entities: User, Ticket, Comment with enums for status, priority, role
- `TicketStateMachine` enforces allowed transitions
- `TicketService` / `CommentService` service layer
- REST API controllers with validation and error handling
- EF Core + SQLite with seed data

### Frontend (`frontend/`)

- Ticket list with keyword search and status filter
- Ticket detail with inline edit, status transitions, and comments
- Create ticket modal with error handling

### Tests

- `TicketStateMachineIntegrationTests` — 18 tests, all passing

### Documentation

- README, database setup notes, API contract, test results
- Full lifecycle artifact set and `ai-prompts/` structure

## How to Test

```bash
cd backend && dotnet test
cd frontend && npm install && npm run build
```

Run API (`dotnet run --project SupportTicket.Api`) and frontend (`npm run dev`), then create a ticket and walk through status transitions.

## State Machine

Open → In Progress → Resolved → Closed; Open/In Progress → Cancelled. Invalid transitions return 400.
