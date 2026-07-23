# Design Prompts

## Entity Design

Prompt: Define User, Ticket, Comment entities with appropriate relationships and enum types for status, priority, and role.

Outcome: EF Core models with string-stored enums, foreign keys, and cascade rules.

## State Machine Design

Prompt: Implement strict transition map matching specification; reject all other transitions with clear error messages.

Outcome: `TicketStateMachine` static class with `ValidateTransition` method.

## API Design

Prompt: RESTful endpoints with separate PATCH for status changes; consistent error response DTO.
