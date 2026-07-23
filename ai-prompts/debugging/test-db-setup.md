# Debugging Prompts

## SQLite In-Memory Test Failure

Problem: `no such table: Users` during integration test startup.

Resolution: Shared `SqliteConnection` with temp file path in custom `WebApplicationFactory`.

## EF Core Version

Problem: Package 10.x incompatible with net8.0.

Resolution: Pin Microsoft.EntityFrameworkCore.* to 8.0.11.
