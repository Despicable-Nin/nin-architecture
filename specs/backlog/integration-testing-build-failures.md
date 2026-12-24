# Integration Testing Build Failures — Root Cause Analysis

## Question

Why does `espasyo.API.Tests` fail to build with 37 errors after implementing Phase 2 integration tests?

## Constraints

- Project: `espasyo.API.Tests` (net10.0, xUnit, EF Core InMemory)
- Source of truth for service contracts: `espasyo.API/Services/*.cs`
- Source of truth for entity shapes: `espasyo.API/Entities/*.cs`
- No source code edits planned — this is a research spike only

## Root Cause Analysis (verified from build output)

### Category 1: Missing seed helpers (~10 errors)

**Files affected:**
- `Services/ForecastRunServiceTests.cs` — calls `SeedForecastRuns(context, N)` which does not exist
- `Services/ManpowerServiceTests.cs` — calls `SeedManpower(context, N)` and `SeedManpowerByPrecinct(context, id, N)` which do not exist

**Root cause:** Seed helper methods were written in the controller test files (`ForecastRunControllerTests.cs`, `ManpowerControllerTests.cs`) but are not visible to the service test files. The service tests reference them as if they were in scope.

### Category 2: Entity constructor/property access issues (~8 errors)

**Files affected:**
- `Controllers/ForecastRunControllerTests.cs` line 67 — `new ForecastResult()` uses inaccessible default constructor (private/internal)
- `Controllers/ForecastRunControllerTests.cs` lines 68+ — attempts to assign to read-only properties (`ForecastRunId`, `Month`, `Year`, etc.)

**Root cause:** The entity classes in `espasyo.API/Entities/` use private parameterless constructors (EF Core requirement) and auto-properties without setters. Tests cannot instantiate them directly with object initializer syntax. Must use factory methods or the public constructor parameters.

### Category 3: Pre-existing compilation errors from earlier branch work (~5 errors)

**Files affected:**
- `Controllers/AnalysisRunControllerTests.cs` line 18 — `new AnalysisRunService()` missing required `ApplicationDbContext` parameter
- `Services/AnalysisRunServiceTests.cs` line 12 — same issue
- `Controllers/ForecastPreferencesControllerTests.cs` line 20 — `new ForecastPreferencesService()` missing required `ApplicationDbContext` parameter
- `Services/ForecastPreferencesServiceTests.cs` line 11 — same issue
- `Controllers/PrecinctsControllerTests.cs` line 19 — `new PrecinctsService()` missing required `ApplicationDbContext, IHostEnvironment` parameters
- `Services/PrecinctsServiceTests.cs` line 12 — same issue

**Root cause:** These test files were created on the feature branch before the services were migrated to EF Core. The service constructors changed from parameterless/in-memory to requiring `ApplicationDbContext`, but the tests were not updated to match.

### Category 4: Type inference issues (~3 errors)

**Files affected:**
- `Services/ForecastRunServiceTests.cs` lines 66, 73 — `FirstAsync()` and `AnyAsync()` cannot infer type arguments from context
- `Controllers/IncidentControllerTests.cs` line 304 — `PostJsonAsync<T>()` cannot infer generic type from `null!` argument

**Root cause:** Generic type inference fails when the compiler cannot determine the type parameter from the method arguments alone. Requires explicit type specification (e.g., `.FirstAsync<Entities.Incident>()` or `<object>PostJsonAsync(...)`).

### Category 5: Null literal to non-nullable reference type warnings (~6 warnings)

**Files affected:**
- `UserServiceTests.cs` line 18 — multiple null literals passed to non-nullable parameters
- `Services/IncidentServiceTests.cs` lines 95, 141, 142, 410 — null literals in nullable contexts

**Root cause:** Nullable reference types are enabled (`<Nullable>enable</Nullable>`). Tests pass `null` where the compiler expects a non-nullable type. These are warnings (not errors) but indicate test code does not match the strict nullability contract.

## Recommendation

**Immediate fix priority:**
1. **Category 3** (pre-existing errors) — highest impact, blocks build entirely. Fix by updating constructor calls in AnalysisRun/ForecastPreferences/Precincts test files to pass `TestDbContextFactory.Create()`.
2. **Category 2** (entity access) — fix by using entity factory methods or the public constructors with all required parameters.
3. **Category 1** (missing helpers) — either move seed helpers to a shared static class in the test project root, or inline them in each test file.
4. **Category 4** (type inference) — add explicit type arguments where inference fails.
5. **Category 5** (nullability warnings) — suppress with `#nullable disable` or use `default!` / `null!` consistently.

## Open Questions

- Should seed helpers be moved to a shared `TestDataFactory` class in the test project root?
- Are the pre-existing test files (AnalysisRun, ForecastPreferences, Precincts) part of Phase 2 scope or deferred per the spec?
- Should nullable warnings be suppressed globally for tests (`<Nullable>disable</Nullable>` in csproj) or fixed per-file?

## Candidate Roadmap Trigger

Promote to roadmap when:
- All 37 errors are resolved and `dotnet build espasyo.API.Tests` returns 0 errors
- `dotnet test espasyo.API.Tests` passes with 0 failures
- Validation scorecard items 1-2 (build + tests) can be marked PASS
