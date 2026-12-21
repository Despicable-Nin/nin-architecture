# Plan

## Approach

Integration testing for espasyo.API using `WebApplicationFactory<T>` with in-memory SQLite. This approach:

- Starts the full ASP.NET Core pipeline (DI, middleware, controllers) without Docker or a real database.
- Uses EF Core's in-memory provider per test class to isolate data between tests.
- Targets the **complex controllers first** (IncidentController, ForecastRunController, ManpowerController) as they have the most endpoints and business logic.
- Covers happy paths + error paths (invalid input, not found, validation errors).

**Test project:** `espasyo.API.Tests` (already exists per tech-stack.md).

## Task Group 1 — Test Infrastructure Setup

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/espasyo.API.Tests.csproj` | Add project reference to `espasyo.API`; add `Microsoft.EntityFrameworkCore.InMemory` if not present |
| `espasyo.API.Tests/TestWebApplicationFactory.cs` | Create — factory that configures in-memory SQLite, overrides `DatabaseProvider` config |
| `espasyo.API.Tests/IntegrationTestBase.cs` | Create — abstract base class with `HttpClient`, shared setup/teardown per test class |

**Actions:**
1. Ensure test project references `espasyo.API` and has xUnit + EF Core InMemory packages.
2. Create `TestWebApplicationFactory` that builds the app, overrides `DatabaseProvider` to `"Sqlite"`, and configures an in-memory connection string.
3. Create `IntegrationTestBase<T>` (generic per controller) with a constructor that instantiates the factory and creates an `HttpClient`.

## Task Group 2 — IncidentService Unit Tests

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/Services/IncidentServiceTests.cs` | Create — unit tests for IncidentService with mocked DbContext |
| `espasyo.API.Tests/TestDbContextFactory.cs` | Create — helper to build in-memory DbContext instances for service-level tests |
| `espasyo.API/Services/IIncidentService.cs` | Review — ensure interface is testable (no static dependencies) |

**Actions:**
1. Create `TestDbContextFactory` that builds an ApplicationDbContext with InMemory provider for unit testing.
2. Write unit tests for IncidentService covering: CRUD operations, cluster generation placeholder, anomaly detection placeholder, data quality validation.
3. Verify interface is clean and testable; flag any issues.

## Task Group 3 — ForecastRunService Unit Tests

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/Services/ForecastRunServiceTests.cs` | Create — unit tests for ForecastRunService with mocked DbContext |
| `espasyo.API.Tests/TestDbContextFactory.cs` | Reuse from Task Group 2 |
| `espasyo.API/Services/IForecastRunService.cs` | Review — ensure interface is testable |

**Actions:**
1. Reuse `TestDbContextFactory` from Task Group 2 (already created).
2. Write unit tests for ForecastRunService covering: CRUD operations, result retrieval, spatial data queries, risk period aggregation, monthly evaluation.
3. Verify interface is clean and testable; flag any issues.

## Task Group 4 — IncidentController Integration Tests

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/Controllers/IncidentControllerTests.cs` | Create — integration tests for all 13 endpoints |
| `espasyo.API.Tests/TestWebApplicationFactory.cs` | Reuse from Task Group 1 |
| `espasyo.API.Tests/IntegrationTestBase.cs` | Reuse from Task Group 1 |

**Actions:**
1. Reuse infrastructure from Task Groups 1–2.
2. Write integration tests for IncidentController covering:
   - **Happy paths:** POST create, GET all, GET by ID, PUT update, DELETE, cluster generation, anomaly detection.
   - **Error paths:** invalid model binding (missing required fields), not found (GET/PUT/DELETE non-existent), validation errors.
3. Assert HTTP status codes match `[ProducesResponseType]` declarations.

## Task Group 5 — ForecastRunController Integration Tests

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/Controllers/ForecastRunControllerTests.cs` | Create — integration tests for all 10 endpoints |
| `espasyo.API.Tests/TestWebApplicationFactory.cs` | Reuse from Task Group 1 |
| `espasyo.API.Tests/IntegrationTestBase.cs` | Reuse from Task Group 1 |

**Actions:**
1. Reuse infrastructure from Task Groups 1–2.
2. Write integration tests for ForecastRunController covering:
   - **Happy paths:** POST create, GET all, GET by ID, DELETE, results retrieval, spatial data, risk periods, evaluation.
   - **Error paths:** invalid model binding, not found, validation errors.
3. Assert HTTP status codes match `[ProducesResponseType]` declarations.

## Task Group 6 — Remaining Controllers (Manpower + others)

**Target files (3):**

| File | Action |
|------|--------|
| `espasyo.API.Tests/Controllers/ManpowerControllerTests.cs` | Create — integration tests for ManpowerController (12 endpoints) |
| `espasyo.API.Tests/Services/ManpowerServiceTests.cs` | Create — unit tests for ManpowerService |
| `espasyo.API.Tests/TestDbContextFactory.cs` | Reuse from Task Group 2 |

**Actions:**
1. Write integration tests for ManpowerController (CRUD + analyze + allocate-dynamic + summary + precincts + shifts).
2. Write unit tests for ManpowerService (business logic: dynamic allocation formula, analysis).
3. Remaining controllers (AnalysisRun, ForecastPreferences, Precincts, Street, Geocoding, User) deferred to next iteration.
