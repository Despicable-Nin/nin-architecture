# AGENTS.md — Espasyo Backend (`nin-architecture/`)

**Audience:** AI coding agents. Human setup steps live in `README.md` (per-project, not duplicated here). This file governs **agent behavior, constraints, and required initial reads**.

---

## Solution shape (Clean Architecture — strict)

| Project | Layer | Depends on |
|---------|-------|------------|
| `espasyo.Domain` | Entities, enums, value objects, domain interfaces | nothing |
| `espasyo.Application` | Use cases, DTOs, repository/service interfaces, ML contracts (`IMachineLearningService`) | Domain only |
| `espasyo.Infrastructure` | EF Core (`ApplicationDbContext`, migrations), repositories, `MachineLearningService` (K-Means / SSA / anomalies / risk thresholds) | Application + Domain |
| `espasyo.WebAPI` | Controllers, Swagger, DI composition root, middleware | Application + Infrastructure |

Plus: `espasyo_console` (seeder), `nin-architecture.AppHost` + `nin-architecture.ServiceDefaults` (Aspire orchestration), and tests `Domain.Tests/`, `Infrastructure.Data.Repositories.Tests/`.

**Rule:** dependencies point inward only. Never invert them (e.g., Domain must not reference EF Core types).

## Commands (repo root unless noted)

| Task | Command |
|------|---------|
| Run API (port 5041, Swagger at `/swagger`) | `dotnet run --project espasyo.WebAPI` |
| Build solution | `dotnet build nin-architecture.sln` |
| Run all tests | `dotnet test nin-architecture.sln` |
| Add migration | `dotnet ef migrations add <name> --project espasyo.Infrastructure/espasyo.Infrastructure.csproj --startup-project espasyo.WebAPI/espasyo.WebAPI.csproj --context <...>.Data.ApplicationDbContext --configuration Debug` |
| Apply migrations | `dotnet ef database update --project espasyo.Infrastructure/... --startup-project espasyo.WebAPI/... --context <...>.Data.ApplicationDbContext` |
| Run seeder (interactive) | `dotnet run --project espasyo_console` (waits 60s for API) |
| Run seeder (non-interactive) | `dotnet run --project espasyo_console -- -n` |
| Custom seeder wait | `dotnet run --project espasyo_console -- --wait=30` |

Notes:
- Migrations are managed from `espasyo.Infrastructure` but applied via the **WebAPI startup project** — keep that shape when automating.
- SQL Server is an **external Docker container** (port 1433); Aspire orchestrates processes only and must not provision SQL.
- API start-up applies migrations and seeds the admin user (`admin@example.com` / `Admin@123` per README).

## Environment & secrets

- Connection string in `espasyo.WebAPI/appsettings.json` (`ConnectionStrings:DefaultConnection`) — do not commit real secrets; leave the file as-is unless asked.
- `NEXTAUTH_SECRET` must match the frontend's value (shared JWT signing/validation). **Never commit it.**

## API surface (controllers)

`espasyo.WebAPI/Controllers/` — `IncidentController`, `AnalysisRunController`, `ForecastRunController`, `ForecastPreferencesController`, `ManpowerController`, `PrecinctsController`, `StreetController`, `UserController` (auth).

Frontend types mirror these DTOs by hand — **any DTO/endpoint change requires updating `espasyo/nextjs-auth-app/src/types/` the same day** (see root `AGENTS.md`).

## Session Hand-off: espasyo.API Migration (2026-12-14)

**Status:** All 9 controllers from espasyo.WebAPI migrated to espasyo.API — 48 endpoints total. In-memory storage for discovery phase. TDD approach used where applicable.

### Project distinction
| Project | Role |
|---------|------|
| `espasyo.API/` | **New main API project** — all 9 controllers migrated with in-memory storage. Swagger enabled at `/swagger`. Port 5041. |
| `espasyo.WebAPI/` | Legacy production API — source of truth for endpoint contracts. Not touched during migration. |

### espasyo.API inventory (current state)
- **9 controllers** migrated from espasyo.WebAPI:
  - `UserController` — POST `/login`, POST `/refresh` (JWT auth)
  - `IncidentController` — 13 endpoints (CRUD + clusters + forecasting + anomalies)
  - `AnalysisRunController` — 4 endpoints (CRUD)
  - `ForecastRunController` — 10 endpoints (CRUD + results + evaluation)
  - `ForecastPreferencesController` — 2 endpoints (GET/PUT by userId)
  - `ManpowerController` — 12 endpoints (CRUD + analysis + dynamic allocation + precincts + shifts)
  - `PrecinctsController` — 2 endpoints (street data lookup)
  - `StreetController` — 2 endpoints (GET/POST)
  - `GeocodingController` — 1 endpoint (GET geocode)
- **DI registered** in `Program.cs` for all services ✅
- **Swagger enabled** at `/swagger` ✅
- **Build:** 0 errors, 3 warnings (all `_nextId` unused field warnings from prior slices)
- **NuGet packages added:** `Microsoft.AspNetCore.Authentication.JwtBearer` (10.0.0), `Microsoft.IdentityModel.Tokens` (8.14.0)

### espasyo.WebAPI inventory (reference — source of truth, not modified)
| Controller | Route prefix | Endpoints | Auth |
|------------|-------------|-----------|------|
| `UserController` | `api/user` | POST `/login`, POST `/refresh` | None |
| `IncidentController` | `api/incident` | POST/GET/PUT/DELETE + `/forecast/*`, `/anomalies` | None (Authorize commented out) |
| `AnalysisRunController` | `api/analysis-runs` | CRUD on analysis runs | None |
| `ForecastRunController` | `api/forecastrun` | POST/GET/DELETE + `/results`, `/spatial-data`, `/time-of-day-data`, `/monthly-risk-periods`, `/historical-data`, `/evaluate` | None |
| `ForecastPreferencesController` | `api/forecast/preferences` | GET/PUT by userId | None |
| `ManpowerController` | `api/manpower` | CRUD + `/analyze`, `/allocate-dynamic`, `/summary/{year}`, `/precincts`, `/precincts/upsert`, `/shifts` | None |
| `PrecinctsController` | `api/precincts` | GET `/streets`, GET `/{code}/streets` (file-based JSON) | None |
| `StreetController` | `api/street` | GET/POST | None (Authorize commented out) |
| `GeocodingController` | `api/geocoding` | GET `/?address=...` | None |

**Total:** 9 controllers, 48 endpoints across espasyo.WebAPI — all mirrored in espasyo.API.

### Key findings
1. **Auth is disabled on all business endpoints** — `[Authorize]` commented out or absent; JWT infrastructure exists but unused.
2. **Dual DB support** — SQL Server + SQLite contexts injected; runtime config selects provider.
3. **CQRS via MediatR** — Most endpoints delegate to commands/queries in Application layer.
4. **Startup behavior** — Auto-migrates DB, seeds admin user (`admin@example.com` / `Admin@123`).
5. **CORS** — Allows `localhost:3000`, `localhost:17001` and HTTPS variants.
6. **espasyo.API uses in-memory storage** — all services are `static Dictionary`-backed for discovery phase. No EF Core, no DB connections.

### Migration details
| Controller | Endpoints | DTOs | Service | Status |
|------------|-----------|------|---------|--------|
| UserController | 2 | 4 types | UserService + JwtTokenService | ✅ |
| IncidentController | 13 | 6+ types | IncidentService | ✅ |
| AnalysisRunController | 4 | 2 types | AnalysisRunService | ✅ |
| ForecastRunController | 10 | 5+ types | ForecastRunService | ✅ |
| ForecastPreferencesController | 2 | 2 types | ForecastPreferencesService | ✅ |
| ManpowerController | 12 | 10 types | ManpowerService | ✅ |
| PrecinctsController | 2 | 3 types | PrecinctsService | ✅ |
| StreetController | 2 | 2 types | StreetService | ✅ |
| GeocodingController | 1 | — | GeocodeService (mock) | ✅ |

### Remaining work
- **Database integration** — Replace in-memory storage with EF Core / repository pattern
- **Auth enforcement** — Enable `[Authorize]` on all business endpoints, wire JWT middleware
- **Frontend type sync** — Update `espasyo/nextjs-auth-app/src/types/` to match migrated DTOs
- **Integration tests** — End-to-end verification against Swagger/OpenAPI spec
- **Production readiness** — Connection string config, seeding, migration strategy

### Next steps (pending user direction)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: espasyo.API Final Slice + Commit (2026-12-14)

**Status:** All remaining controllers committed to `master` — 22 files changed, 1114 insertions, 75 deletions. Pushed successfully.

### What was completed this session
| Slice | Controller | Endpoints | Files Created/Modified |
|-------|-----------|-----------|----------------------|
| 6 | ForecastPreferencesController | 2 | `ForecastPreferencesDto.cs` (fixed CS7036), `ForecastPreferencesService.cs`, `ForecastPreferencesController.cs` |
| 7 | ManpowerController | 12 | `ManpowerDto.cs`, `ManpowerService.cs`, `ManpowerController.cs` |
| 8 | PrecinctsController | 2 | `PrecinctsDto.cs`, `PrecinctsService.cs`, `PrecinctsController.cs` |
| 9 | StreetController | 2 | `StreetService.cs`, `StreetController.cs` |
| 10 | GeocodingController | 1 | `GeocodeService.cs`, `GeocodingController.cs` |

### Commit details
- **Branch:** `master`
- **Commit:** `2974f99` — "Migrate all 9 controllers from espasyo.WebAPI to espasyo.API — 48 endpoints with in-memory storage"
- **Files:** 22 changed (13 new files, 9 modified)
- **Push:** ✅ successful

### Known issues resolved this session
- **CS7036** — `ForecastPreferencesDto` record had all required positional parameters but was instantiated with only `userId`. Fixed by adding default values to all parameters after `UserId` plus a secondary constructor: `public ForecastPreferencesDto(string userId) : this(userId, 6, 0.95, "Linear", true, true, false, 10, null, null) { }`
- **CS0029** — `GeocodeService` return type mismatch (`double` vs `double?`). Fixed by casting to nullable: `(double?)lat, (double?)lng`.

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: AnalysisRun EF Core Migration (2026-12-18)

**Status:** AnalysisRunService migrated from in-memory `static List<AnalysisRunDto>` to EF Core SQLite. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | **NEW** `Entities/AnalysisRun.cs` | Local EF Core entity: `Guid Id`, `string ParametersJson`, `string ClusterGroupsJson`, `string QualityMetricsJson`, `string CreatedById`, `DateTimeOffset CreatedAt`. No Domain references. |
| 2 | `Data/ApplicationDbContext.cs` | Added `DbSet<AnalysisRun> AnalysisRuns` + entity config (table `AnalysisRun`, PK `Id`, index `IX_AnalysisRun_CreatedAt`, `CreatedById` max 450) |
| 3 | `Services/AnalysisRunService.cs` | Replaced `static List<AnalysisRunDto>` with `ApplicationDbContext context`. All methods now use EF Core (`Add`, `FindAsync`, `Remove`, `SaveChangesAsync`). DTO mapping via `MapToDto()` helper. |
| 4 | `Controllers/AnalysisRunController.cs` | Constructor changed to `IAnalysisRunService` (interface). Added `[ProducesResponseType]` on all 4 endpoints. Added `ModelState.IsValid` check on POST. Mapped `ArgumentException` → `BadRequest`. |

### Key design decisions
- **No Domain references:** Entity is local in `espasyo.API/Entities/`, following the Street/Precinct pattern. Zero imports from espasyo.Domain or espasyo.Infrastructure.
- **DTOs unchanged:** `AnalysisRunDto` keeps `CreatedBy` (string) and `CreatedAt` (DateTime). Mapping happens in service — no tight coupling.
- **`Clear()` preserved:** Uses `RemoveRange` without `SaveChangesAsync` to match original in-memory semantics (test-only method).

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern (Incident, ForecastRun, ForecastPreferences, Manpower still in-memory)
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: ForecastPreferences EF Core Migration (2026-12-18)

**Status:** ForecastPreferencesService migrated from in-memory `static Dictionary<string, ForecastPreferencesDto>` to EF Core SQLite. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | **NEW** `Entities/UserForecastPreference.cs` | Local EF Core entity: `Guid Id`, `string UserId`, `int DefaultHorizon`, `double DefaultConfidenceLevel`, `string DefaultModelType`, booleans, `PreferredTopN`, nullable strings. No Domain references. |
| 2 | `Data/ApplicationDbContext.cs` | Added `DbSet<UserForecastPreference>` + entity config (table `UserForecastPreference`, PK `Id`, unique index on `UserId`) |
| 3 | `Services/ForecastPreferencesService.cs` | Replaced `static Dictionary<string, ForecastPreferencesDto>` with `ApplicationDbContext context`. GET: find or create new with defaults. PUT: upsert pattern. DTO mapping via `MapToDto()` helper. |
| 4 | `Controllers/ForecastPreferencesController.cs` | Constructor changed to `IForecastPreferencesService` (interface). Added `[ProducesResponseType]` on both endpoints. Added `ModelState.IsValid` check on PUT. |

### Key design decisions
- **No Domain references:** Entity is local in `espasyo.API/Entities/`, following the Street/Precinct/AnalysisRun pattern. Zero imports from espasyo.Domain or espasyo.Infrastructure.
- **DTOs unchanged:** `ForecastPreferencesDto` keeps its record shape with defaults. Mapping happens in service — no tight coupling.
- **GET returns defaults on missing:** Mirrors source behavior — if no row exists, creates a new entity with default values and returns it (no save).

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern (Incident, ForecastRun, Manpower still in-memory)
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: Incident EF Core Migration (2026-12-18)

**Status:** IncidentService migrated from in-memory `static List<IncidentDto>` to EF Core SQLite. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | **NEW** `Entities/Incident.cs` | Local EF Core entity: `Guid Id`, `string? CaseId`, `string? Address`, `string? SanitizedAddress`, `string Severity`, `string CrimeType`, `string Motive`, `Guid PrecinctId`, `string? AdditionalInformation`, `string Weather`, `DateTimeOffset TimeStamp`. No Domain references. |
| 2 | `Data/ApplicationDbContext.cs` | Added `DbSet<Incident>` + entity config (table `Incident`, PK `Id`, FK `PrecinctId` → `Precinct`, index `IX_Incident_TimeStamp`) |
| 3 | `Services/IncidentService.cs` | Replaced `static List<IncidentDto>` with `ApplicationDbContext context`. CRUD uses EF Core (`Add`, `FindAsync`, `RemoveRange`, `SaveChangesAsync`). 6 ML placeholder methods preserved as-is. DTO mapping via `MapToDto()` helper. |
| 4 | `Controllers/IncidentController.cs` | Constructor changed to `IIncidentService` (interface). Added `[ProducesResponseType]` on all 13 endpoints. Added `ModelState.IsValid` checks on POST/PUT actions. |

### Key design decisions
- **No Domain references:** Entity is local in `espasyo.API/Entities/`, following the Street/Precinct/AnalysisRun pattern. Zero imports from espasyo.Domain or espasyo.Infrastructure.
- **Enum fields stored as strings:** Severity, CrimeType, Motive, Weather stored as string columns — no Domain enum dependency.
- **ML endpoints preserved as placeholders:** GenerateClusters, GenerateGroupedClusters, GenerateStatisticalForecast, ValidateForecastModel, AssessDataQuality, PredictHotspots, DetectAnomalies — all return placeholder responses. ML infrastructure lives in espasyo.Infrastructure (not espasyo.API).
- **DTOs unchanged:** `IncidentDto` keeps its record shape. Mapping happens in service — no tight coupling.

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern (Manpower still in-memory)
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: ForecastRun EF Core Migration (2026-12-18)

**Status:** ForecastRunService migrated from 5 static collections to EF Core SQLite. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | **NEW** `Entities/ForecastRun.cs` | Local EF Core entity: `Guid Id`, `Guid PrecinctId`, `string PrecinctName`, `DateTimeOffset RunAt`, `int Horizon`, `double ConfidenceLevel`, `string ModelType/RequestedModelType/EffectiveModelType`, `string? ModelFallbackReason`, `string HistoricalDataJson`, `string Status`, `int TotalSeries`, `string GeneratedById`, `string Name`. No Domain references. |
| 2 | **NEW** `Entities/ForecastResult.cs` | Local EF Core entity: `Guid Id`, `Guid ForecastRunId`, `string PrecinctName`, `string CrimeType`, `uint ClusterId`, `int Month/Year`, `double PredictedValue/LowerBound/UpperBound`, `double Confidence`, `string RiskLevel/Trend`, `string? Shift`. FK to ForecastRun. |
| 3 | **NEW** `Entities/SpatialForecastResult.cs` | Local EF Core entity: `Guid Id`, `Guid ForecastRunId`, `string PrecinctName`, `uint ClusterId`, `double? Lat/Lng`, `int Month/Year`, `double PredictedValue/LowerBound/UpperBound`, `double Confidence`, `string RiskLevel/Trend`. FK to ForecastRun. |
| 4 | **NEW** `Entities/SeasonalDecompositionResult.cs` | Local EF Core entity: `Guid Id`, `Guid ForecastRunId`, `string PrecinctName`, `string CrimeType`, `string TrendData/SeasonalData/ResidualData`, `double StrengthTrend/Seasonal`, `int PeakMonth/TroughMonth`. FK to ForecastRun. |
| 5 | `Data/ApplicationDbContext.cs` | Added 4 DbSets + entity configs (PKs, FK cascades, indexes on ForecastRunId) |
| 6 | `Models/ForecastRunDto.cs` | Expanded `ForecastRunDto` from `(Id, Name, CreatedAt)` to match Domain shape (10 fields) |
| 7 | `Services/ForecastRunService.cs` | Replaced 5 static collections with EF Core. CRUD uses `Add/FindAsync/Remove/SaveChangesAsync`. Result queries use EF Core (`Where`, `ToListAsync`). DTO mapping via `MapToDto()` helper. |
| 8 | `Controllers/ForecastRunController.cs` | Constructor changed to `IForecastRunService` (interface). Added `[ProducesResponseType]` on all 10 endpoints. Added `ModelState.IsValid` checks on POST actions. |

### Key design decisions
- **No Domain references:** All 4 entities are local in `espasyo.API/Entities/`. Zero imports from espasyo.Domain or espasyo.Infrastructure.
- **Enum fields stored as strings:** ModelType, Status, CrimeType, RiskLevel, Trend stored as string columns — no Domain enum dependency.
- **PrecinctId stored as plain Guid:** No FK navigation to Precinct entity (would require circular reference). `PrecinctName` stored as denormalized string.
- **DTO expanded:** `ForecastRunDto` now has 10 fields matching the Domain entity shape instead of the previous 3-field stub.
- **Result queries return typed objects:** `GetResultsAsync`, `GetSpatialDataAsync`, `GetRiskPeriodsAsync` query EF Core entities and project to anonymous objects for JSON serialization.

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Replace in-memory services with repository pattern (all in-memory services now migrated — only Geocoding mock remains)
4. Frontend type sync for all migrated DTOs
5. Integration testing against Swagger UI

## Session Hand-off: Manpower EF Core Migration (2026-12-18)

**Status:** ManpowerService migrated from 2 static collections to EF Core SQLite. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | **NEW** `Entities/Manpower.cs` | Local EF Core entity: `Guid Id`, `Guid PrecinctId`, `int Shift`, `int HeadCount`, `string Status`, `DateTimeOffset LastUpdated`. FK to Precinct via `PrecinctId`. No Domain references. |
| 2 | **NEW** `Entities/PrecinctMetadata.cs` | Local EF Core entity for precinct metadata: `string Code` (PK), `string Name`, nullable `Population/AreaKm2/Latitude/Longitude/Description/ContactInfo`. Separate from existing Precinct entity. |
| 3 | `Data/ApplicationDbContext.cs` | Added `DbSet<Manpower>` + `DbSet<PrecinctMetadata>` + entity configs (PKs, indexes) |
| 4 | `Services/ManpowerService.cs` | Replaced 2 static collections with EF Core. CRUD uses `Add/FindAsync/Remove/SaveChangesAsync`. Analysis/allocation methods preserved as business logic (no ML). DTO mapping via `MapToDto()` helper. |
| 5 | `Controllers/ManpowerController.cs` | Constructor changed to `IManpowerService` (interface). Added `[ProducesResponseType]` on all 12 endpoints. Added `ModelState.IsValid` checks on POST/PUT actions. |

### Key design decisions
- **No Domain references:** Both entities are local in `espasyo.API/Entities/`. Zero imports from espasyo.Domain or espasyo.Infrastructure.
- **Shift stored as int:** Matches current DTO contract (`int Shift`) — no Domain enum dependency.
- **PrecinctName not stored:** Manpower entity stores only `Guid PrecinctId` (denormalized name would require FK to Precinct which already exists). Controller passes precinct name from command input.
- **Analysis/allocation preserved:** `AnalyzeManpowerAsync` and `CalculateDynamicAllocationAsync` use business logic algorithms (simplified allocation formula) — no ML infrastructure needed.
- **PrecinctMetadata separate:** ManpowerService's `_precincts` dictionary stores metadata distinct from the Precinct entity (population, area, coordinates). Stored in its own table.

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API — **✅ DONE** (dual DB support via `DatabaseProvider` config key)
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Frontend type sync for all migrated DTOs
4. Integration testing against Swagger UI

## Session Hand-off: Dual DB Support + Remaining Tasks (2026-12-19)

**Status:** EF Core dual DB support wired up. Build passes — 0 errors.

### What was changed
| # | File | Change |
|---|------|--------|
| 1 | `appsettings.json` | Added `DatabaseProvider: "Sqlite"` config key + `SqliteConnection` string alongside existing `DefaultConnection` (SQL Server) |
| 2 | `espasyo.API.csproj` | Added `Microsoft.EntityFrameworkCore.SqlServer` v10.0.0 package reference |
| 3 | `Program.cs` | Conditional DbContext registration: reads `DatabaseProvider` config, uses SQLite or SQL Server accordingly — mirrors espasyo.WebAPI pattern |

### Key design decisions
- **Runtime switching:** `DatabaseProvider` config key (default "Sqlite") determines which connection string and provider to use at startup
- **Default is SQLite:** For local development, set `"DatabaseProvider": "Sqlite"` in appsettings.json or appsettings.Development.json
- **SQL Server ready:** Set `"DatabaseProvider": "SqlServer"` + update `DefaultConnection` string for production

### Remaining work (unchanged from prior hand-off)
1. Wire up EF Core + SQL Server connection in espasyo.API — ✅ DONE
2. Enable JWT auth middleware and `[Authorize]` on endpoints
3. Frontend type sync for all migrated DTOs
4. Integration testing against Swagger UI

## Constraints (enforced)

1. **Controllers are thin.** HTTP plumbing, model binding, and `IActionResult` mapping only. Business logic belongs in `espasyo.Application` use cases; data access behind repository interfaces.
2. **Analytics logic lives in `MachineLearningService` (Infrastructure)** behind `IMachineLearningService` (Application). Do not implement clustering/forecasting in controllers, and do not push ML params into the frontend.
3. **Domain purity:** entities/enums/value objects only; no EF attributes, no HTTP types in `espasyo.Domain`.
4. **Aspire:** AppHost starts `espasyo.WebAPI` + `espasyo_console` in order; the console waits for the API. Keep orchestration concerns in AppHost/ServiceDefaults, not in the API.
5. **Stray files:** `identifier.sqlite`, `espasyo.db`, `espasyo_dev.db` at repo root are debris — leave them unless the user asks.
6. **Stale README path:** `README.md` references an old `D:\hobby\nin-architecture`; canonical workspace is `D:\loa\sir_regie`. Don't propagate the old path.
7. **Spec first.** Review existing code and generate its counterpart spec before modifying it; carry out new specs once reviewed. See root `AGENTS.md` §"Agent operating rules".

## espasyo.API — Coding Standards

Apply these standards to every file created or modified in `espasyo.API/`. They are the pattern established by the UserController migration and StreetController alignment.

### File Layout (per controller)

```
espasyo.API/
├── Controllers/
│   └── <Name>Controller.cs          ← Thin HTTP layer only
├── Services/
│   ├── I<Name>Service.cs            ← Interface (contract)
│   └── <Name>Service.cs             ← Implementation (business logic + data access)
├── Models/
│   └── <Name>Dto.cs                 ← DTOs, commands, responses — never inline in service
├── Entities/
│   └── <Entity>.cs                  ← Local EF Core entities — no espasyo.Domain references
└── Data/
    └── ApplicationDbContext.cs      ← DbContext + DbSet + OnModelCreating config
```

### Entity Rule — No Domain References

- **Never reference `espasyo.Domain` from `espasyo.API`.** Create local entities in `espasyo.API/Entities/`.
- Local entities are simple EF Core classes: public setters for EF, private constructor or factory method.
- Do not copy domain event logic (`BaseEntity`, `BaseEvent`) — espasyo.API is a standalone API project, not part of the Clean Architecture solution.

### DTO Rule — Extract to Models/

- **Never inline DTOs in service files.** Every controller gets its own `Models/<Name>Dto.cs`.
- DTO names match source contracts exactly (field names, types, response shapes).
- Use `record` types with `init` properties for immutable DTOs.

### Service Rule — Interface-First + DbContext

- Define `I<Name>Service` interface before implementation.
- Inject `ApplicationDbContext` via constructor (not static, not in-memory Dictionary).
- Use `context.<DbSet>` (not `context.Set<T>()`) when the DbSet is declared on ApplicationDbContext.
- Throw typed exceptions (`ArgumentException`, `UnauthorizedAccessException`) — never generic `Exception`.

### Controller Rule — Thin + Typed Results

- Primary constructor injection: `public class <Name>Controller(I<Name>Service service) : ControllerBase`.
- Add `[ProducesResponseType(typeof(T), 200)]` and `[ProducesResponseType(typeof(BadRequestResult), 400)]` on every endpoint.
- Check `ModelState.IsValid` at the start of POST/PUT actions.
- Map exceptions to HTTP status codes: `ArgumentException` → `BadRequest`, `UnauthorizedAccessException` → `Unauthorized`.

### DI Registration (Program.cs)

```csharp
builder.Services.AddScoped<I<Name>Service, <Name>Service>();
```

### DbContext Rule — DbSet + Configuration

- Every entity used by a service needs a `DbSet<T>` property on ApplicationDbContext.
- Configure the entity in `OnModelCreating`: table name, keys, FK relationships, indexes.
- Match configuration to espasyo.WebAPI's `ApplicationDbContext` and EF migrations (table names, column names, constraints).

### Auth Rule — Match Source

- If source controller has `[Authorize]` commented out → leave it off in espasyo.API.
- If source has `[AllowAnonymous]` on specific endpoints → add it to espasyo.API.
- Do not enable auth unless explicitly requested.

### Migration Status Tracking

Update `espasyo.API/migration-status.md` when any controller's persistence layer changes from in-memory to EF Core. Mark the relevant row as **yes** under the "Database integration" section.

## Initial reads (before any code change)

1. `README.md` (run/test/migration commands, connection string, Aspire notes)
2. `architecture.md` (layer responsibilities + ML subsystem design)
3. `espasyo.WebAPI/Program.cs` (DI graph, middleware pipeline)
4. The relevant controller under `espasyo.WebAPI/Controllers/` for the task
5. `espasyo_console/Program.cs` when touching seeding (smart seeding targets 5000 incidents; respects rate limits)
6. `WARP.md`, `SQLITE_IMPLEMENTATION.md`, `forecast-plan.md`, `api-reference.md` for the specific subsystem
