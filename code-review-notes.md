# Code Review Notes

## Strengths

- Clear separation: controllers → services → DbContext
- State machine centralized in `TicketStateMachine` with dedicated exception type
- Integration tests cover all specified transitions
- Frontend mirrors backend transition rules via `STATUS_TRANSITIONS`
- Consistent error response shape for API consumers

## Observations

1. **EnsureCreated vs Migrations** — Acceptable for assessment; migrations recommended for production.
2. **UsersController uses DbContext directly** — Minor deviation from "no DbContext in controllers" for read-only seeded users; low risk.
3. **Comment GET returns empty array for missing ticket** — Could return 404; current behavior is permissive.
4. **No pagination** — Fine for core scope; would be needed at scale.

## Security

- No secrets in repo ✅
- No authentication (documented stretch item)
- CORS limited to local dev origins

## Test Quality

- Good coverage of state machine (mandatory requirement met)
- Factory properly isolates test database
