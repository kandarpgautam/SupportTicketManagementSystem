# Debugging Notes

## Issue: Integration tests failed with "no such table: Users"

**Symptom:** All 18 integration tests failed on startup with SQLite error.

**Cause:** In-memory SQLite (`Data Source=:memory:`) creates a separate database per connection. The test factory and application startup used different connections.

**Fix:** `SupportTicketWebApplicationFactory` uses a shared `SqliteConnection` opened against a temp file path, registered as a singleton with EF Core.

## Issue: EF Core package version mismatch

**Symptom:** `NU1202` — EF Core 10.x not compatible with net8.0.

**Fix:** Pinned `Microsoft.EntityFrameworkCore.Sqlite` to `8.0.11`.

## Issue: Frontend API calls during dev

**Approach:** Vite proxy forwards `/api` to `http://localhost:5000`; `VITE_API_URL` defaults to empty string for relative URLs.
