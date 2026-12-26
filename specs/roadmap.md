# Roadmap

## Phase 1 — EF Core Persistence (✅ COMPLETE)

All 9 controllers migrated from in-memory storage to EF Core SQLite.

| # | Controller | Endpoints | Status |
|---|------------|-----------|--------|
| 1 | UserController | 2 | ✅ |
| 2 | IncidentController | 13 | ✅ |
| 3 | AnalysisRunController | 4 | ✅ |
| 4 | ForecastRunController | 10 | ✅ |
| 5 | ForecastPreferencesController | 2 | ✅ |
| 6 | ManpowerController | 12 | ✅ |
| 7 | PrecinctsController | 2 | ✅ |
| 8 | StreetController | 2 | ✅ |
| 9 | GeocodingController | 1 | ✅ |
| **Total** | | **48 endpoints** | **✅ All migrated** |

## Phase 2 — Integration Testing

### Completed (on `feat/integration-testing` branch)

| Item | Status |
|------|--------|
| Test infrastructure (`TestWebApplicationFactory`, `IntegrationTestBase`, `TestDbContextFactory`) | ✅ |
| Service unit tests (Incident, ForecastRun, Manpower, Precincts, Street, Geocode, ForecastPreferences, AnalysisRun, UserService, JwtTokenService) | ✅ |
| Controller tests (Incident, ForecastRun, Manpower, Precincts, Street, Geocoding, ForecastPreferences, AnalysisRun, UserController) | ✅ |

### Remaining

- [ ] Write integration tests for all 48 endpoints against Swagger/OpenAPI spec
- [ ] Cover happy path + error paths (invalid input, not found, unauthorized)
- [ ] Target: 100% endpoint coverage

**Blocker:** `ApplicationDbContext.OnModelCreating` has an incompatible FK relationship — `Incident.PrecinctId` (Guid) cannot target `Precinct.Code` (string). All tests using `TestDbContextFactory.Create()` fail at model validation. See `specs/backlog/integration-testing-build-failures.md`.

## Phase 7 — EF Core Model Validation Fix

- [ ] Enable JWT auth middleware on all business endpoints (all business controllers require auth; only `UserController` login/refresh are `[AllowAnonymous]`)
- [ ] Enforce `[Authorize]` on all business controllers — overrides legacy source, where `[Authorize]` may be commented out
- [ ] Wire role-based access control (Admin role already seeded)
- [ ] Update `appsettings.json` with production JWT secret
- [ ] Verify login/refresh flows end-to-end

## Phase 4 — Frontend Type Sync

- [ ] Audit all DTOs in `espasyo.API/Models/` against `espasyo/nextjs-auth-app/src/types/`
- [ ] Update frontend types to match migrated DTO shapes
- [ ] Verify no breaking changes for the frontend consumer

## Phase 5 — Production Readiness

- [ ] SQL Server connection string configured for production
- [ ] Migration strategy verified (EF Core migrations → SQL Server)
- [ ] Admin seeding tested with production credentials
- [ ] CORS updated for production frontend domain
- [ ] HTTPS enforcement in non-dev environments
- [ ] Logging and error handling reviewed

## Phase 6 — Legacy Deprecation

- [ ] Feature-flag espasyo.API alongside espasyo.WebAPI
- [ ] Redirect frontend traffic to espasyo.API
- [ ] Monitor for issues, then decommission espasyo.WebAPI
- [ ] Archive legacy project or remove from solution
