# Requirements

## Technical Needs

| Need | Detail |
|------|--------|
| Test framework | xUnit (already in solution) |
| Assertion library | FluentAssertions (recommended for readable assertions) |
| Hosting | `WebApplicationFactory<Program>` from `espasyo.API` |
| Database | EF Core InMemory provider — one database per test class, disposed after each test |
| HTTP client | `HttpClient` from factory's `CreateClient()` with base URL |
| DI override | Override `DatabaseProvider` config key to `"Sqlite"` in the test factory |
| Test isolation | Each test class gets a fresh `WebApplicationFactory` instance; DbContext disposed per test |

## Constraints

1. **No Docker required** — InMemory provider means tests run without SQL Server or SQLite files.
2. **No real secrets** — JWT secret and connection strings must use test-safe values (never commit real ones).
3. **Auth disabled during discovery** — Since `[Authorize]` is commented out on business endpoints, integration tests do not need to handle auth tokens yet.
4. **ML placeholders preserved** — Cluster generation, anomaly detection, forecasting endpoints return placeholder responses; tests verify HTTP status and response shape, not ML logic.
5. **No Domain references** — Tests must not reference `espasyo.Domain` types directly; use DTOs from `espasyo.API/Models/`.
6. **Max 3 files per task group** — Each task group touches at most 3 files to keep changes reviewable.

## Out of Scope

- **Auth/integration tests** — Deferred to Phase 3 (Auth Enforcement). No JWT token handling in this phase.
- **All 48 endpoints** — Only IncidentController, ForecastRunController, and ManpowerController covered in this iteration. Remaining controllers deferred.
- **Performance/load testing** — Out of scope; not applicable for integration tests.
- **Frontend type sync** — Deferred to Phase 4. Tests verify API contracts, not frontend consumption.
- **Production readiness** — SQL Server migration strategy tested separately in Phase 5.
