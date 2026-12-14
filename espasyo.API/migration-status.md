ye# Migration Status — espasyo.WebAPI → espasyo.API

## 1. UserController (api/user)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 1.1 | Login | POST / | **yes** |
| 1.2 | RefreshToken | POST /refresh | **yes** |

### Completed
- DTOs: `LoginRequest`, `LoginResponse`, `RefreshTokenRequest`, `RefreshTokenResponse` ✅
- Interface: `IUserService` ✅
- Implementation: `JwtTokenService`, `UserService` ✅
- Controller: `UserController` (thin, delegates to `IUserService`) ✅
- Test project + `UserServiceTests` (2 tests, passing) ✅
- DI registered in `Program.cs` ✅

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
- Service: `IncidentService` (in-memory, self-contained) ✅
- Controller: `IncidentController` (13 endpoints) ✅
- DI registered in `Program.cs` ✅

## 3. AnalysisRunController (api/analysis-runs)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 3.1 | Create | POST / | **yes** |
| 3.2 | GetAll | GET / | **yes** |
| 3.3 | GetById | GET /{id:guid} | **yes** |
| 3.4 | Delete | DELETE /{id:guid} | **yes** |

### Completed
- DTOs: `AnalysisRunDto`, `CreateAnalysisRunRequest` ✅
- Service: `AnalysisRunService` (in-memory CRUD) ✅
- Controller: `AnalysisRunController` (4 endpoints) ✅
- DI registered in `Program.cs` ✅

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
- DTOs: `ForecastRunDto`, `SaveForecastRunCommand`, `SaveForecastSnapshotCommand`, etc. ✅
- Service: `ForecastRunService` (in-memory CRUD + results storage) ✅
- Controller: `ForecastRunController` (10 endpoints) ✅
- DI registered in `Program.cs` ✅

## 5. ForecastPreferencesController (api/forecast/preferences)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 5.1 | GetPreferences | GET /{userId} | **yes** |
| 5.2 | UpdatePreferences | PUT /{userId} | **yes** |

### Completed
- DTOs: `ForecastPreferencesDto`, `UpdatePreferencesRequest` ✅
- Service: `ForecastPreferencesService` (in-memory CRUD) ✅
- Controller: `ForecastPreferencesController` (2 endpoints) ✅
- DI registered in `Program.cs` ✅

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
- Service: `ManpowerService` (in-memory CRUD + analysis) ✅
- Controller: `ManpowerController` (12 endpoints) ✅
- DI registered in `Program.cs` ✅

## 7. PrecinctsController (api/precincts)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 7.1 | GetAllPrecinctStreets | GET /streets | **yes** |
| 7.2 | GetPrecinctStreets | GET /{code}/streets | **yes** |

### Completed
- DTOs: `PrecinctStreetsResponse`, `AllPrecinctStreetsSummary` ✅
- Service: `PrecinctsService` (in-memory precinct-street data) ✅
- Controller: `PrecinctsController` (2 endpoints) ✅
- DI registered in `Program.cs` ✅

## 8. StreetController (api/street)
| # | Method | Route | Status |
|---|--------|-------|--------|
| 8.1 | Get | GET / | **yes** |
| 8.2 | Post | POST / | **yes** |

### Completed
- DTOs: `StreetDto`, `CreateStreetCommand` ✅
- Service: `StreetService` (in-memory CRUD) ✅
- Controller: `StreetController` (2 endpoints) ✅
- DI registered in `Program.cs` ✅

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
