# Test Strategy

## Integration Tests (Mandatory)

**Location:** `backend/SupportTicket.Tests/TicketStateMachineIntegrationTests.cs`

### Valid Transitions (must succeed)

| From | To |
|------|-----|
| Open | InProgress |
| InProgress | Resolved |
| Resolved | Closed |
| Open | Cancelled |
| InProgress | Cancelled |

### Invalid Transitions (must return 400)

All other combinations from non-terminal states, plus any transition from `Closed` or `Cancelled`.

### Additional Coverage

- Create ticket with invalid user ID → 400
- Keyword + status filter returns matching tickets

## Test Infrastructure

- `SupportTicketWebApplicationFactory` — isolated SQLite database per factory
- `WebApplicationFactory<Program>` for full HTTP pipeline testing

## Manual Testing

1. Start API and frontend.
2. Create ticket, add comment, transition through valid states.
3. Attempt invalid transition via UI — error message displayed.
4. Restart API — data persists.

## Stretch (Not Implemented)

- Unit tests for `TicketStateMachine` in isolation
- Edge-case tests for empty search, max-length fields
