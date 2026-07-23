# Tool Workflow

## AI Tool Used

Cursor Cloud Agent

## Workflow Phases

1. **Planning** — Parsed project requirements and acceptance criteria from the user brief.
2. **Design** — Defined entities, API contract, state machine rules, and UI layout.
3. **Implementation** — Built .NET API, React frontend, and SQLite persistence.
4. **Testing** — Wrote and ran 18 integration tests for state machine transitions.
5. **Documentation** — Created lifecycle artifacts, README, and setup notes.

## Validation Approach

- Ran `dotnet build` and `dotnet test` (18/18 passed).
- Ran `npm run build` for frontend TypeScript compilation.
- Verified no secrets in configuration or source files.

## Prompt History

Captured in `ai-prompts/` by lifecycle phase.

## Human Review Points

- State machine rules match specification exactly.
- Integration tests cover all valid and invalid transitions.
- Frontend surfaces API validation and transition errors to users.
