# Reflection

## What Went Well

- The state machine requirement was a natural fit for a dedicated service class with explicit transition map and integration tests.
- SQLite provided friction-free persistence without external database setup.
- React + Vite allowed rapid UI development with clear loading/error states.

## Challenges

- SQLite in-memory testing required careful connection management; file-based temp DB resolved it.
- .NET SDK was not pre-installed in the environment; installed via `dotnet-install.sh`.

## What I Would Do Differently

- Use EF migrations from the start for production readiness.
- Add Swagger for API discoverability (stretch).
- Extract a small `UserService` to keep controllers fully free of DbContext.

## Learning

Enforcing business rules (state machine) at the service layer with integration tests through the HTTP pipeline gives high confidence that API consumers cannot bypass validation.

## AI Usage

AI assisted with scaffolding, boilerplate, documentation, and test case enumeration. All outputs were validated via `dotnet test` and `npm run build`.
