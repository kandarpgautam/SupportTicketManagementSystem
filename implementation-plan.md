# Implementation Plan

## Phase 1: Backend Foundation

1. Scaffold .NET 8 solution (API + Tests).
2. Define entities: User, Ticket, Comment.
3. Configure EF Core with SQLite and seed data.
4. Implement `TicketStateMachine` service.

## Phase 2: API Layer

1. `TicketService` and `CommentService` (no DbContext in controllers).
2. REST endpoints for tickets, comments, users.
3. Validation and error responses for invalid input/transitions.

## Phase 3: Frontend

1. React + TypeScript + Vite scaffold.
2. Ticket list with search/filter.
3. Ticket detail with status transitions and comments.
4. Create ticket modal with error handling.

## Phase 4: Testing & Documentation

1. Integration tests for all valid/invalid state transitions.
2. Lifecycle artifacts and README.
3. Record test results.

## Dependencies

- .NET 8 SDK
- Node.js 20+
- No additional backend NuGet packages beyond EF Core and test tooling.
