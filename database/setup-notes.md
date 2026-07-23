# Database Setup Notes

## Provider

This project uses **SQLite** via Entity Framework Core for simple, file-based persistence that survives application restarts.

## Connection String

Configured in `backend/SupportTicket.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=supportticket.db"
}
```

The database file is created in the API working directory when the application starts.

## Schema

Tables are created automatically via `Database.EnsureCreated()` on startup:

- **Users** — seeded reference users (id, name, email, role)
- **Tickets** — support tickets with status, priority, assignment
- **Comments** — messages linked to tickets

Enum values (`TicketStatus`, `TicketPriority`, `UserRole`) are stored as strings.

## Seed Data

Three users are seeded on first run if the Users table is empty:

| ID | Name | Email | Role |
|----|------|-------|------|
| 1 | Alice Admin | alice@example.com | Admin |
| 2 | Bob Agent | bob@example.com | Agent |
| 3 | Carol Customer | carol@example.com | Customer |

Seed logic lives in `backend/SupportTicket.Api/Data/SeedData.cs`.

## Resetting the Database

Stop the API, delete `supportticket.db`, and restart. Tables and seed data will be recreated.

## Integration Tests

Tests use a temporary SQLite file per test factory instance. Test databases are deleted after tests complete.

## Switching to PostgreSQL or MySQL

1. Add the appropriate EF Core provider package.
2. Update the connection string in `appsettings.json`.
3. Replace `EnsureCreated()` with EF migrations for production use.

No secrets are stored in the repository.
