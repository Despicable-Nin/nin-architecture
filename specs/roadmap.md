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

## Phase 2 — Auth Enforcement (NEXT)

- [ ] Enable JWT auth middleware on all business endpoints
- [ ] Add `[Authorize]` to controllers that need it (match espasyo.WebAPI source)
- [ ] Wire role-based access control (Admin role already seeded)
- [ ] Update `appsettings.json` with production JWT secret
- [ ] Verify login/refresh flows end-to-end

## Phase 3 — Frontend Type Sync

- [ ] Audit all DTOs in `espasyo.API/Models/` against `espasyo/nextjs-auth-app/src/types/`
- [ ] Update frontend types to match migrated DTO shapes
- [ ] Verify no breaking changes for the frontend consumer

## Phase 4 — Integration Testing

- [ ] Write integration tests for all 48 endpoints against Swagger/OpenAPI spec
- [ ] Cover happy path + error paths (invalid input, not found, unauthorized)
- [ ] Add service-level unit tests for Incident, ForecastRun, Manpower, and remaining services (currently only UserService/JwtTokenService have tests)
- [ ] Target: 100% endpoint coverage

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
