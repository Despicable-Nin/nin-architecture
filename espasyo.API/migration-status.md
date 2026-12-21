# Migration Status — espasyo.WebAPI → espasyo.API

## Infrastructure (Identity + EF Core)

| # | Component | File | Status |
|---|-----------|------|--------|
| I.1 | NuGet packages | `espasyo.API.csproj` | ✅ Added (`Identity.EntityFrameworkCore`, `EFCore.Sqlite`, `EFCore.SqlServer`, `EFCore.Tools`) |
| I.2 | Connection string + JWT config | `appsettings.json` | ✅ Added (`ConnectionStrings:DefaultConnection`, `JwtSettings`, `DatabaseProvider`) |
| I.3 | Identity DbContext | `Data/ApplicationDbContext.cs` | ✅ New — extends `IdentityDbContext<IdentityUser>`, SQLite provider |
| I.4 | DI registration | `Program.cs` | ✅ EF Core + Identity + JWT auth middleware + admin seeding |
| I.5 | Admin user seeding | `Program.cs` (startup) | ✅ Creates Admin role + `admin@example.com` / `Admin@123` |
| I.6 | Dual DB support | `Program.cs` | ✅ Conditional DbContext registration based on `DatabaseProvider` config key |

### Completed
- **DbContext:** `ApplicationDbContext` extends `IdentityDbContext<IdentityUser>` with SQLite, mirrors Identity table key configuration from Infrastructure layer
- **Identity DI:** `services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>()`
- **JWT auth:** `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer()` with config-driven issuer/audience/secret
- **Admin seeding:** Startup creates Admin role + admin user (same pattern as espasyo.WebAPI)
- **Self-contained:** No reference to espasyo.WebAPI or espasyo.Infrastructure
- **Dual DB:** `DatabaseProvider` config key switches between SQLite and SQL Server at runtime — mirrors espasyo.WebAPI pattern

---

## 1. UserController (api/user)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 1.1 | Login | POST / | **yes** |
| 1.2 | RefreshToken | POST /refresh | **yes** |

### Completed
- DTOs: `LoginRequest`, `LoginResponse`, `RefreshTokenRequest`, `RefreshTokenResponse` ✅
- Interface: `IUserService` ✅
- Implementation: `JwtTokenService`, `UserService` (real ASP.NET Identity — `UserManager<IdentityUser>`) ✅
- Controller: `UserController` (thin, delegates to `IUserService`) ✅
- Test project + `UserServiceTests` (6 tests, passing) ✅
- Test project + `JwtTokenServiceTests` (3 tests, passing) ✅
- DI registered in `Program.cs` ✅
- **Auth flow:** `FindByEmailAsync` → `CheckPasswordAsync` → `GetRolesAsync` → build claims from Identity user (`NormalizedEmail`, `Id`, `UserName`, joined roles) → JWT + refresh token ✅
- **Refresh flow:** Validate token → re-fetch user via `FindByNameAsync` → re-resolve roles fresh → new JWT + refresh token ✅

---

## 2. IncidentController (api/incident)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 2.1 | Post | POST / | **yes** |
| 2.2 | BulkCreate | POST /bulk | **yes** |
| 2.3 | GetPaginated | GET / | **yes** |
| 2.4 | GetById | GET /{id:guid} | **yes** |
| 2.5 | GetEnums | GET /enums | **yes** |
| 2.6 | GenerateClusters | PUT /clusters | **yes** |
| 2.7 | GenerateGroupedClusters | PUT /grouped-clusters | **yes** |
| 2.8 | Delete | DELETE / | **yes** |
| 2.9 | GenerateStatisticalForecast | POST /forecast/statistical | **yes** |
| 2.10 | ValidateForecastModel | POST /forecast/validate | **yes** |
| 2.11 | AssessDataQuality | POST /forecast/assess-data-quality | **yes** |
| 2.12 | PredictHotspots | POST /forecast/hotspots | **yes** |
| 2.13 | DetectAnomalies | POST /anomalies | **yes** |

### Completed
- DTOs: `IncidentDto`, `CreateIncidentCommand`, `ClusterGroup`, `StatisticalForecastRequest`, etc. ✅
- Entity: `Incident` in `Entities/Incident.cs` (local EF Core entity) ✅
- Service: `IncidentService` (EF Core — `ApplicationDbContext`) ✅
- Controller: `IncidentController` (13 endpoints, `[ProducesResponseType]`, interface injection) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced in-memory `static List<IncidentDto>` with EF Core SQLite ✅
- **DbContext:** Added `DbSet<Incident>` + entity configuration (`Incident` table, PK `Id`, FK `PrecinctId`, index `IX_Incident_TimeStamp`) ✅
- **ML endpoints:** 6 placeholder methods preserved (GenerateClusters, GenerateGroupedClusters, GenerateStatisticalForecast, ValidateForecastModel, AssessDataQuality, PredictHotspots, DetectAnomalies) — no ML infrastructure in espasyo.API

---

## 3. AnalysisRunController (api/analysis-runs)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 3.1 | Create | POST / | **yes** |
| 3.2 | GetAll | GET / | **yes** |
| 3.3 | GetById | GET /{id:guid} | **yes** |
| 3.4 | Delete | DELETE /{id:guid} | **yes** |

### Completed
- DTOs: `AnalysisRunDto`, `CreateAnalysisRunRequest` ✅
- Entity: `AnalysisRun` in `Entities/AnalysisRun.cs` (local EF Core entity) ✅
- Service: `AnalysisRunService` (EF Core — `ApplicationDbContext`) ✅
- Controller: `AnalysisRunController` (4 endpoints, `[ProducesResponseType]`, interface injection) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced in-memory `static List<AnalysisRunDto>` with EF Core SQLite ✅
- **DbContext:** Added `DbSet<AnalysisRun>` + entity configuration (`AnalysisRun` table, PK `Id`, index `IX_AnalysisRun_CreatedAt`, `CreatedById` max 450) ✅

---

## 4. ForecastRunController (api/forecastrun)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 4.1 | SaveForecastRun | POST / | **yes** |
| 4.2 | SaveSnapshot | POST /snapshot | **yes** |
| 4.3 | GetForecastRuns | GET / | **yes** |
| 4.4 | GetForecastResults | GET /{id:guid}/results | **yes** |
| 4.5 | GetSpatialData | GET /{id:guid}/spatial-data | **yes** |
| 4.6 | GetTimeOfDayData | GET /{id:guid}/time-of-day-data | **yes** |
| 4.7 | GetMonthlyRiskPeriods | GET /{id:guid}/monthly-risk-periods | **yes** |
| 4.8 | GetHistoricalData | GET /{id:guid}/historical-data | **yes** |
| 4.9 | EvaluateForecastRun | GET /{id:guid}/evaluate | **yes** |
| 4.10 | DeleteForecastRun | DELETE /{id:guid} | **yes** |

### Completed
- DTOs: `ForecastRunDto` (expanded to match Domain shape), `SaveForecastRunCommand`, `SaveForecastSnapshotCommand` ✅
- Entities: `ForecastRun`, `ForecastResult`, `SpatialForecastResult`, `SeasonalDecompositionResult` in `Entities/` (local EF Core entities) ✅
- Service: `ForecastRunService` (EF Core — `ApplicationDbContext`) ✅
- Controller: `ForecastRunController` (10 endpoints, `[ProducesResponseType]`, interface injection) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced 5 static collections (`List<ForecastRunDto>`, `Dictionary<Guid, List<object>>`, etc.) with EF Core SQLite ✅
- **DbContext:** Added `DbSet<ForecastRun>` + `DbSet<ForecastResult>` + `DbSet<SpatialForecastResult>` + `DbSet<SeasonalDecompositionResult>` + entity configs (PKs, FKs, indexes) ✅

---

## 5. ForecastPreferencesController (api/forecast/preferences)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 5.1 | GetPreferences | GET /{userId} | **yes** |
| 5.2 | UpdatePreferences | PUT /{userId} | **yes** |

### Completed
- DTOs: `ForecastPreferencesDto`, `UpdatePreferencesRequest` ✅
- Entity: `UserForecastPreference` in `Entities/UserForecastPreference.cs` (local EF Core entity) ✅
- Service: `ForecastPreferencesService` (EF Core — `ApplicationDbContext`) ✅
- Controller: `ForecastPreferencesController` (2 endpoints, `[ProducesResponseType]`, interface injection) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced in-memory `static Dictionary<string, ForecastPreferencesDto>` with EF Core SQLite ✅
- **DbContext:** Added `DbSet<UserForecastPreference>` + entity configuration (`UserForecastPreference` table, PK `Id`, unique index on `UserId`) ✅

---

## 6. ManpowerController (api/manpower)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 6.1 | GetManpower | GET / | **yes** |
| 6.2 | CreateManpower | POST / | **yes** |
| 6.3 | UpsertManpower | POST /upsert | **yes** |
| 6.4 | GetManpowerById | GET /{id:guid} | **yes** |
| 6.5 | GetManpowerByPrecinct | GET /precinct/{precinctId:guid} | **yes** |
| 6.6 | UpdateManpower | PUT /{id:guid} | **yes** |
| 6.7 | AnalyzeManpowerNeeds | POST /analyze | **yes** |
| 6.8 | CalculateDynamicAllocation | POST /allocate-dynamic | **yes** |
| 6.9 | GetManpowerSummary | GET /summary/{year} | **yes** |
| 6.10 | GetPrecincts | GET /precincts | **yes** |
| 6.11 | UpsertPrecincts | POST /precincts/upsert | **yes** |
| 6.12 | GetAvailableShifts | GET /shifts | **yes** |

### Completed
- DTOs: `ManpowerDto`, `CreateManpowerCommand`, `UpdateManpowerCommand`, etc. ✅
- Entities: `Manpower` + `PrecinctMetadata` in `Entities/` (local EF Core entities) ✅
- Service: `ManpowerService` (EF Core — `ApplicationDbContext`) ✅
- Controller: `ManpowerController` (12 endpoints, `[ProducesResponseType]`, interface injection) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced 2 static collections (`Dictionary<Guid, ManpowerDto>`, `Dictionary<string, PrecinctData>`) with EF Core SQLite ✅
- **DbContext:** Added `DbSet<Manpower>` + `DbSet<PrecinctMetadata>` + entity configs (PKs, indexes) ✅

---

## 7. PrecinctsController (api/precincts)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 7.1 | GetAllPrecinctStreets | GET /streets | **yes** |
| 7.2 | GetPrecinctStreets | GET /{code}/streets | **yes** |

### Completed
- DTOs: `PrecinctStreetsResponse`, `PrecinctStreetsSummary` ✅
- Entity: `Precinct` in `Entities/Precinct.cs` (string code as PK, display name) ✅
- Service: `PrecinctsService` (EF Core — `ApplicationDbContext`, JSON file seeding) ✅
- Controller: `PrecinctsController` (2 endpoints) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced in-memory Dictionary with EF Core SQLite + JSON file seeding ✅
- **Street FK:** Updated `Street.PrecinctId` (Guid) → `Street.PrecinctCode` (string) to match source data codes ✅
- **DbContext:** Added `DbSet<Precinct>` + entity configuration + Street→Precinct relationship ✅

---

## 8. StreetController (api/street)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 8.1 | Get | GET / | **yes** |
| 8.2 | Post | POST / | **yes** |

### Completed
- DTOs: `StreetResult`, `GetStreetsResponse`, `CreateStreetCommand` in `Models/StreetDto.cs` ✅
- Interface: `IStreetService` ✅
- Implementation: `StreetService` (EF Core — `ApplicationDbContext`) ✅
- Entity: `Street` in `Entities/Street.cs` (local, no espasyo.Domain reference) ✅
- DbContext: `DbSet<Street>` + entity configuration in `OnModelCreating` ✅
- Controller: `StreetController` (ActionResult typed, `[ProducesResponseType]`, ModelState validation) ✅
- DI registered in `Program.cs` ✅
- **Persistence:** Replaced in-memory Dictionary with EF Core SQLite ✅

---

## 9. GeocodingController (api/geocoding)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 9.1 | Geocode | GET /?address=... | **yes** |

### Completed
- Interface: `IGeocodeService` ✅
- Implementation: `GeocodeService` (mock) ✅
- Controller: `GeocodingController` (1 endpoint) ✅
- DI registered in `Program.cs` ✅

---

## Migration Complete — All 9 controllers migrated ✅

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
| **Total** | | **48 endpoints** | **All migrated** |

---

## Standard Pattern — Template for Each Controller/Service Pair

Use this pattern when adding or updating any controller in `espasyo.API`. Every endpoint should follow the same structure:

### File Layout (per controller)

```
espasyo.API/
├── Controllers/
│   └── <Name>Controller.cs          ← Thin HTTP layer only
├── Services/
│   ├── I<Name>Service.cs            ← Interface (contract)
│   └── <Name>Service.cs             ← Implementation (business logic)
├── Models/
│   └── <Name>Dto.cs                 ← DTOs, commands, responses
└── Tests/
    └── <Name>ServiceTests.cs        ← Unit tests (TDD)
```

### Controller Rules
1. **Thin layer only** — HTTP plumbing, model binding, `IActionResult` mapping
2. **No business logic** — delegate to service interface (`I<Name>Service`)
3. **Constructor injection** — accept `I<Name>Service` via primary constructor
4. **Return typed results** — `Ok(response)`, `BadRequest(message)`, `NotFound()`, etc.

### Service Rules
1. **Interface-first** — define `I<Name>Service` with all public methods
2. **Dependency injection** — accept dependencies via primary constructor (e.g., `UserManager<IdentityUser>`, `ApplicationDbContext`)
3. **Return domain types or DTOs** — never leak EF entities to controllers
4. **Handle errors explicitly** — throw typed exceptions (`UnauthorizedAccessException`, `ArgumentException`), let controller map to HTTP status

### Test Rules (TDD)
1. **Write tests before implementation** — red → green → refactor
2. **Mock external dependencies** — `UserManager<IdentityUser>`, `ApplicationDbContext`, etc.
3. **Test happy path + error paths** — valid input, invalid input, not found, unauthorized
4. **One test per scenario** — descriptive names: `LoginAsync_WithValidCredentials_ReturnsLoginResponse`

### DI Registration (Program.cs)
```csharp
builder.Services.AddScoped<I<Name>Service, <Name>Service>();
```

### Auth Pattern (for identity-aware endpoints)
```csharp
// In service:
var user = await _userManager.FindByEmailAsync(request.Email);
if (user == null) throw new UnauthorizedAccessException("Invalid email or password");
var roles = await _userManager.GetRolesAsync(user);
var claims = new List<Claim>
{
    new(ClaimTypes.Email, user.NormalizedEmail),
    new(ClaimTypes.NameIdentifier, user.Id),
    new(ClaimTypes.Name, user.UserName),
    new(ClaimTypes.Role, string.Join(",", roles)),
};
```

---

## Code Coverage Report

**Scope:** All 9 controllers (48 endpoints), 10 service classes, and supporting infrastructure in `espasyo.API` vs. test coverage in `espasyo.API.Tests`.

### A. Endpoint Coverage by Controller

| # | Controller | Route Prefix | Endpoints Claimed | Endpoints Verified in Code | Status |
|---|-----------|-------------|-------------------|--------------------------|--------|
| 1 | UserController | `/api/user` | 2 | 2 | ✅ Match |
| 2 | IncidentController | `/api/incident` | 13 | 13 | ✅ Match |
| 3 | AnalysisRunController | `/api/analysis-run` | 4 | 4 | ✅ Match |
| 4 | ForecastRunController | `/api/forecastrun` | 10 | 10 | ✅ Match |
| 5 | ForecastPreferencesController | `/api/forecast/preferences` | 2 | 2 | ✅ Match |
| 6 | ManpowerController | `/api/manpower` | 12 | 12 | ✅ Match |
| 7 | PrecinctsController | `/api/precincts` | 2 | 2 | ✅ Match |
| 8 | StreetController | `/api/street` | 2 | 2 | ✅ Match |
| 9 | GeocodingController | `/api/geocoding` | 1 | 1 | ✅ Match |
| | **Total** | | **48** | **48** | **✅ All migrated** |

### B. Endpoint Detail — Coverage per Method

#### 1. UserController (2 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 1.1 | `POST /api/user` | Login | ✅ Present | `UserService.LoginAsync` | ✅ 6 tests |
| 1.2 | `POST /api/user/refresh` | RefreshToken | ✅ Present | `UserService.RefreshTokenAsync` | ✅ 6 tests |

#### 2. IncidentController (13 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 2.1 | `POST /api/incident` | Post | ✅ Present | `IncidentService.CreateAsync` | ❌ No test |
| 2.2 | `POST /api/incident/bulk` | BulkCreate | ✅ Present | `IncidentService.BulkCreateAsync` | ❌ No test |
| 2.3 | `GET /api/incident` | GetPaginated | ✅ Present | `IncidentService.GetPaginatedAsync` | ❌ No test |
| 2.4 | `GET /api/incident/{id}` | GetById | ✅ Present | `IncidentService.GetByIdAsync` | ❌ No test |
| 2.5 | `GET /api/incident/enums` | GetEnums | ✅ Present | `IncidentService.GetEnumsAsync` | ❌ No test |
| 2.6 | `PUT /api/incident/clusters` | GenerateClusters | ✅ Present | `IncidentService.GenerateClustersAsync` | ❌ No test |
| 2.7 | `PUT /api/incident/grouped-clusters` | GenerateGroupedClusters | ✅ Present | `IncidentService.GenerateGroupedClustersAsync` | ❌ No test |
| 2.8 | `DELETE /api/incident` | Delete | ✅ Present | `IncidentService.ClearAsync` | ❌ No test |
| 2.9 | `POST /api/incident/forecast/statistical` | GenerateStatisticalForecast | ✅ Present | `IncidentService.GenerateStatisticalForecastAsync` | ❌ No test |
| 2.10 | `POST /api/incident/forecast/validate` | ValidateForecastModel | ✅ Present | `IncidentService.ValidateForecastModelAsync` | ❌ No test |
| 2.11 | `POST /api/incident/forecast/assess-data-quality` | AssessDataQuality | ✅ Present | `IncidentService.AssessDataQualityAsync` | ❌ No test |
| 2.12 | `POST /api/incident/forecast/hotspots` | PredictHotspots | ✅ Present | `IncidentService.PredictHotspotsAsync` | ❌ No test |
| 2.13 | `POST /api/incident/anomalies` | DetectAnomalies | ✅ Present | `IncidentService.DetectAnomaliesAsync` | ❌ No test |

#### 3. AnalysisRunController (4 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 3.1 | `POST /api/analysis-run` | Create | ✅ Present | `AnalysisRunService.CreateAsync` | ❌ No test |
| 3.2 | `GET /api/analysis-run` | GetAll | ✅ Present | `AnalysisRunService.GetAllAsync` | ❌ No test |
| 3.3 | `GET /api/analysis-run/{id}` | GetById | ✅ Present | `AnalysisRunService.GetByIdAsync` | ❌ No test |
| 3.4 | `DELETE /api/analysis-run/{id}` | Delete | ✅ Present | `AnalysisRunService.DeleteAsync` | ❌ No test |

#### 4. ForecastRunController (10 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 4.1 | `POST /api/forecastrun` | SaveForecastRun | ✅ Present | `ForecastRunService.CreateAsync` | ❌ No test |
| 4.2 | `POST /api/forecastrun/snapshot` | SaveSnapshot | ✅ Present | `ForecastRunService.SaveSnapshotAsync` | ❌ No test |
| 4.3 | `GET /api/forecastrun` | GetForecastRuns | ✅ Present | `ForecastRunService.GetAllAsync` | ❌ No test |
| 4.4 | `GET /api/forecastrun/{id}/results` | GetForecastResults | ✅ Present | `ForecastRunService.GetResultsAsync` | ❌ No test |
| 4.5 | `GET /api/forecastrun/{id}/spatial-data` | GetSpatialData | ✅ Present | `ForecastRunService.GetSpatialDataAsync` | ❌ No test |
| 4.6 | `GET /api/forecastrun/{id}/time-of-day-data` | GetTimeOfDayData | ✅ Present | `ForecastRunService.GetTimeOfDayDataAsync` | ❌ No test |
| 4.7 | `GET /api/forecastrun/{id}/monthly-risk-periods` | GetMonthlyRiskPeriods | ✅ Present | `ForecastRunService.GetRiskPeriodsAsync` | ❌ No test |
| 4.8 | `GET /api/forecastrun/{id}/historical-data` | GetHistoricalData | ✅ Present | `ForecastRunService.GetHistoricalDataAsync` | ❌ No test |
| 4.9 | `GET /api/forecastrun/{id}/evaluate` | EvaluateForecastRun | ✅ Present | `ForecastRunService.EvaluateAsync` | ❌ No test |
| 4.10 | `DELETE /api/forecastrun/{id}` | DeleteForecastRun | ✅ Present | `ForecastRunService.DeleteAsync` | ❌ No test |

#### 5. ForecastPreferencesController (2 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 5.1 | `GET /api/forecast/preferences/{userId}` | GetPreferences | ✅ Present | `ForecastPreferencesService.GetAsync` | ❌ No test |
| 5.2 | `PUT /api/forecast/preferences/{userId}` | UpdatePreferences | ✅ Present | `ForecastPreferencesService.UpdateAsync` | ❌ No test |

#### 6. ManpowerController (12 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 6.1 | `GET /api/manpower` | GetManpower | ✅ Present | `ManpowerService.GetAllAsync` | ❌ No test |
| 6.2 | `POST /api/manpower` | CreateManpower | ✅ Present | `ManpowerService.CreateAsync` | ❌ No test |
| 6.3 | `POST /api/manpower/upsert` | UpsertManpower | ✅ Present | `ManpowerService.UpsertAsync` | ❌ No test |
| 6.4 | `GET /api/manpower/{id}` | GetManpowerById | ✅ Present | `ManpowerService.GetByIdAsync` | ❌ No test |
| 6.5 | `GET /api/manpower/precinct/{precinctId}` | GetManpowerByPrecinct | ✅ Present | `ManpowerService.GetByPrecinctAsync` | ❌ No test |
| 6.6 | `PUT /api/manpower/{id}` | UpdateManpower | ✅ Present | `ManpowerService.UpdateAsync` | ❌ No test |
| 6.7 | `POST /api/manpower/analyze` | AnalyzeManpowerNeeds | ✅ Present | `ManpowerService.AnalyzeManpowerAsync` | ❌ No test |
| 6.8 | `POST /api/manpower/allocate-dynamic` | CalculateDynamicAllocation | ✅ Present | `ManpowerService.CalculateDynamicAllocationAsync` | ❌ No test |
| 6.9 | `GET /api/manpower/summary/{year}` | GetManpowerSummary | ✅ Present | `ManpowerService.GetSummaryAsync` | ❌ No test |
| 6.10 | `GET /api/manpower/precincts` | GetPrecincts | ✅ Present | `ManpowerService.GetPrecinctsAsync` | ❌ No test |
| 6.11 | `POST /api/manpower/precincts/upsert` | UpsertPrecincts | ✅ Present | `ManpowerService.UpsertPrecinctsAsync` | ❌ No test |
| 6.12 | `GET /api/manpower/shifts` | GetAvailableShifts | ✅ Present | `ManpowerService.GetAvailableShiftsAsync` | ❌ No test |

#### 7. PrecinctsController (2 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 7.1 | `GET /api/precincts/streets` | GetAllPrecinctStreets | ✅ Present | `PrecinctsService.GetAllPrecinctStreetsAsync` | ❌ No test |
| 7.2 | `GET /api/precincts/{code}/streets` | GetPrecinctStreets | ✅ Present | `PrecinctsService.GetPrecinctStreetsAsync` | ❌ No test |

#### 8. StreetController (2 endpoints)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 8.1 | `GET /api/street` | Get | ✅ Present | `StreetService.GetAllAsync` | ❌ No test |
| 8.2 | `POST /api/street` | Post | ✅ Present | `StreetService.CreateAsync` | ❌ No test |

#### 9. GeocodingController (1 endpoint)

| # | Route | Method | Controller Action | Service Method | Test Coverage |
|---|-------|--------|-------------------|---------------|-------------|
| 9.1 | `GET /api/geocoding?address=...` | Geocode | ✅ Present | `GeocodeService.GetLatLongAsync` | ❌ No test |

### C. Service & Infrastructure Coverage

| # | Type | Name | Public Methods | Test Coverage |
|---|------|------|---------------|-------------|
| 1 | Interface | `IUserService` | 2 (`LoginAsync`, `RefreshTokenAsync`) | ✅ Mocked in tests |
| 2 | Class | `UserService` | 2 | ✅ 9 tests (mock-based) |
| 3 | Class | `JwtTokenService` | 2 (`GenerateToken`, `ValidateToken`) | ✅ 3 tests |
| 4 | Class | `IncidentService` | 10 | ❌ No test |
| 5 | Class | `AnalysisRunService` | 4 | ❌ No test |
| 6 | Class | `ForecastRunService` | 8 | ❌ No test |
| 7 | Class | `ForecastPreferencesService` | 2 | ❌ No test |
| 8 | Class | `ManpowerService` | 10 (+ 2 private helpers) | ❌ No test |
| 9 | Class | `PrecinctsService` | 2 | ❌ No test |
| 10 | Class | `StreetService` | 2 | ❌ No test |
| 11 | Interface + Class | `IGeocodeService` / `GeocodeService` | 1 | ❌ No test |

### D. DTOs & Models Inventory

| # | File | Types Defined | Test Coverage |
|---|------|--------------|-------------|
| 1 | `LoginRequest.cs` | `LoginRequest` | ✅ Used in tests |
| 2 | `LoginResponse.cs` | `LoginResponse` | ✅ Used in tests |
| 3 | `RefreshTokenRequest.cs` | `RefreshTokenRequest` | ✅ Used in tests |
| 4 | `RefreshTokenResponse.cs` | `RefreshTokenResponse` | ✅ Used in tests |
| 5 | `IncidentDto.cs` | `IncidentDto`, `CreateIncidentCommand`, `BulkCreateIncidentsCommand`, `BulkCreateResult`, `PaginatedResult<T>`, `ClusterGroup`, `StatisticalForecastRequest`, `ValidateForecastModelCommand`, `DetectAnomaliesCommand`, `PredictHotspotsCommand` + more | ❌ No test |
| 6 | `AnalysisRunDto.cs` | `AnalysisRunDto`, `CreateAnalysisRunRequest` | ❌ No test |
| 7 | `ForecastRunDto.cs` | `ForecastRunDto`, `SaveForecastRunCommand`, `SaveForecastSnapshotCommand` + more | ❌ No test |
| 8 | `ForecastPreferencesDto.cs` | `ForecastPreferencesDto`, `UpdatePreferencesRequest` | ❌ No test |
| 9 | `ManpowerDto.cs` | `ManpowerDto`, `CreateManpowerCommand`, `UpdateManpowerCommand`, `ManpowerAnalysisRequest`, `DynamicAllocationRequest`, `DynamicAllocationResponse`, `AllocationRecommendation`, `ManpowerSummary`, `PrecinctBreakdown`, `UpsertPrecinctsRequest`, `ShiftInfo` + more | ❌ No test |
| 10 | `PrecinctsDto.cs` | `PrecinctStreetsResponse`, `PrecinctStreetsSummary`, `PrecinctData` | ❌ No test |

### E. Summary Metrics

| Metric | Count | Covered | Uncovered | Coverage % |
|--------|-------|---------|-----------|------------|
| **Endpoints** | 48 | 0 | 48 | **0%** |
| **Service classes** | 9 | 1 (UserService) | 8 | **11.1%** |
| **Service methods** | ~53 | 2 | ~51 | **~3.8%** |
| **DTOs / types** | ~40+ | 4 | ~36+ | **~10%** |
| **Test files** | — | 2 (`UserServiceTests.cs`, `JwtTokenServiceTests.cs`) | — | — |
| **Test methods** | — | 9 | — | — |

### F. Key Observations (factual, no suggestions)

1. **`migration-status.md` claims "Test project + UserServiceTests (2 tests, passing)"** — updated: now 9 tests across 2 test files (`UserServiceTests.cs` + `JwtTokenServiceTests.cs`), all passing.
2. **All 48 endpoints are implemented in code** and match the migration-status.md inventory exactly.
3. **Zero endpoint-level or service-level tests exist** for controllers 2–9 (Incident through Geocoding).
4. **`JwtTokenService` now has 3 tests** covering token generation, validation, and expired-token handling ✅
5. **`GeocodeService` is a mock** returning deterministic dummy coordinates — it has no test coverage.
6. **The `UserService` now uses real ASP.NET Identity** (`UserManager<IdentityUser>`) instead of accepting any credentials — auth flow mirrors espasyo.WebAPI exactly.
7. **Infrastructure layer added:** `ApplicationDbContext` (Identity + SQLite), NuGet packages, JWT config, admin seeding — all self-contained in espasyo.API with no reference to espasyo.WebAPI or espasyo.Infrastructure.
