# Validation

## Scorecard

| # | Criterion | Pass Condition | Status |
|---|-----------|---------------|--------|
| 1 | Build succeeds | `dotnet build espasyo.API.Tests` returns 0 errors | ⬜ |
| 2 | All tests pass | `dotnet test espasyo.API.Tests` — 0 failures | ⬜ |
| 3 | IncidentService unit tests | ≥ 15 tests covering CRUD + ML placeholders | ⬜ |
| 4 | ForecastRunService unit tests | ≥ 15 tests covering CRUD + result queries | ⬜ |
| 5 | ManpowerService unit tests | ≥ 10 tests covering CRUD + allocation logic | ⬜ |
| 6 | IncidentController integration tests | ≥ 20 tests (happy + error paths for all 13 endpoints) | ⬜ |
| 7 | ForecastRunController integration tests | ≥ 15 tests (happy + error paths for all 10 endpoints) | ⬜ |
| 8 | ManpowerController integration tests | ≥ 15 tests (happy + error paths for all 12 endpoints) | ⬜ |
| 9 | Error path coverage | Invalid input → 400, not found → 404, validation → 400/422 | ⬜ |
| 10 | No real secrets in tests | Connection strings and JWT secret use test-safe values | ⬜ |
| 11 | No Docker dependency | Tests run with InMemory provider only | ⬜ |
| 12 | Test isolation | Each test class uses fresh factory; no shared mutable state | ⬜ |

## Test Criteria

### Happy Path Criteria
- Every tested endpoint returns the expected HTTP status code (200, 201, 204).
- Response body matches the expected DTO shape (correct fields, correct types).
- CRUD operations persist data correctly and retrieve it in subsequent calls within the same test class.

### Error Path Criteria
- **Invalid model binding:** Missing required fields or wrong types → `400 Bad Request`.
- **Not found:** GET/PUT/DELETE with non-existent ID → `404 Not Found`.
- **Validation errors:** Domain rule violations → `400 Bad Request` or `422 Unprocessable Entity`.

### Service-Level Criteria
- Unit tests use in-memory DbContext — no real database connections.
- Service methods are tested in isolation (no controller layer).
- Edge cases covered: empty collections, null inputs, boundary values.

### Integration Criteria
- Full pipeline exercised: HTTP request → model binding → controller → service → DbContext → response.
- Response headers include `Content-Type: application/json`.
- Swagger/OpenAPI spec matches actual endpoint behavior (verified by test coverage).
