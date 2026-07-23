# Testing Prompts

## Integration Test Generation

Prompt: Write xUnit integration tests using WebApplicationFactory that prove:
- All 5 valid status transitions return 200
- Invalid transitions return 400 with "Invalid status transition" message
- Invalid user on create returns 400
- Search + filter returns matching tickets

Outcome: 18 tests in `TicketStateMachineIntegrationTests.cs`, all passing.
