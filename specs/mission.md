# Mission

espasyo is a **crime forecasting and manpower allocation system** for Philippine police precincts. It ingests incident data, applies ML-driven forecasting (K-Means clustering, seasonal decomposition, statistical models), and produces actionable manpower recommendations per precinct, shift, and time period.

## Vision

Provide data-driven crime prediction and resource optimization so that police commanders can allocate manpower proactively rather than reactively — reducing response times and preventing hotspots before they materialize.

## Target Audience

- **Primary:** Police precinct commanders and operations staff in the Philippines
- **Secondary:** Data analysts and ML engineers building forecasting models
- **Tertiary:** System administrators managing user accounts, precincts, and street data

## Success Criteria

1. **Integration tests** covering all 48 endpoints against Swagger/OpenAPI spec
2. **All 48 endpoints** from espasyo.WebAPI migrated to espasyo.API with full EF Core persistence (no in-memory storage) — ✅ Phase 1 complete
3. **JWT auth enforced** on all business endpoints (only `UserController` login/refresh are `[AllowAnonymous]`)
4. **Frontend type sync** — DTOs in espasyo.API match `espasyo/nextjs-auth-app/src/types/` exactly
5. **Production readiness** — SQL Server connection, seeding strategy, migration pipeline verified
