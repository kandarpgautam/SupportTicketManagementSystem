# Cursor Rules / Instructions

## General

- Maintain persistent context across lifecycle phases
- No secrets in repository
- Clean, readable code following existing patterns
- Document all lifecycle artifacts
- Capture prompt history in `ai-prompts/`

## Backend

- Enforce state machine transitions strictly in service layer
- Validate required fields; reject invalid records
- No direct DbContext usage in controllers (except read-only users endpoint)

## Frontend

- Show loading, empty, success, and error states
- Handle rejected status transitions gracefully with user-visible messages
- Implement search and status filter

## Database

- Persistence mandatory via SQLite
- Schema created on startup; seed data for users
- Document setup in `database/setup-notes.md`

## Testing

- Integration tests for state machine transitions (mandatory)
- Record results in `test-results.md`

## Repository

- Follow required structure with all lifecycle markdown files
- Clean commit history
- Work on feature branches; never push directly to main
