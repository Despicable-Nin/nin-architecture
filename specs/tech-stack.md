# Tech Stack

## Runtime & Framework

| Item | Value |
|------|-------|
| Language | C# |
| Target framework | .NET 10.0 (net10.0) |
| API framework | ASP.NET Core Web API |
| Auth | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer` v10.0.0) |
| ORM | EF Core 10.0 (`Microsoft.EntityFrameworkCore.Sqlite`, `EFCore.SqlServer`) |
| Identity | ASP.NET Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore` v10.0.0) |
| Token library | `Microsoft.IdentityModel.Tokens` v8.14.0 |
| API docs | OpenAPI / Swagger (`Microsoft.AspNetCore.OpenApi` v10.0.0) |
| Validation | FluentValidation (add direct reference, currently only transitive at v11.11.0) |
| Analytics | `Microsoft.ML` 4.0.2, `Microsoft.ML.TimeSeries` 4.0.2 |
| Runtime ports | `http://localhost:5041`, `https://localhost:7007` (https profile also binds `http://localhost:5041`) |
| Testing | xUnit (project: `espasyo.API.Tests`) |
| Orchestration | Aspire (`nin-architecture.AppHost`, `nin-architecture.ServiceDefaults`) |

**NuGet notes:**
- EF Core packages at 10.0.0 — update to 10.0.7 when ready (transitive pull already present)
- `Microsoft.EntityFrameworkCore.SqlServer` kept for dual DB support (runtime-switched via config)
- `Microsoft.EntityFrameworkCore.Tools` is dev-only; remove from production builds if needed
- `Microsoft.EntityFrameworkCore.InMemory` used for test fixtures

## Solution Shape (Clean Architecture for legacy projects; espasyo.API standalone)

```
espasyo.Domain          → Entities, enums, value objects, domain interfaces  (no deps)
espasyo.Application     → Use cases, DTOs, repository/service interfaces    (→ Domain)
espasyo.Infrastructure  → EF Core, repositories, ML service                 (→ Application + Domain)
espasyo.WebAPI          → Legacy production API — reference only until decommission (→ Application + Infrastructure)
espasyo.API             → Target production API — standalone single project (no Domain/Application/Infrastructure refs)
espasyo_console         → Seeder tool                                      (→ espasyo.API)
nin-architecture.AppHost   → Aspire app host (starts legacy espasyo.WebAPI + espasyo_console)
nin-architecture.ServiceDefaults → Shared service defaults
```

**Rules:**
- **`espasyo.API` is the target production API and stays a single self-sufficient project.** No new projects or layers; everything lives in `Controllers/`, `Services/`, `Models/`, `Entities/`, `Data/`. Never reference `espasyo.Domain`, `espasyo.Application`, or `espasyo.Infrastructure`.
- **Legacy projects are reference only** until decommission (deferred until after parity sign-off). The inward-dependency rule applies to the legacy projects only: dependencies point inward, never inverted.
- **Contract parity:** the legacy `espasyo.WebAPI` contract (endpoints + DTO shapes, read from legacy controller/Application code) is the reference for `espasyo.API`; where docs disagree with code, code wins. Any DTO or endpoint change updates both backend (`espasyo.API/Models/`) and frontend types (`espasyo/nextjs-auth-app/src/types/`) in the same session.

## espasyo.API — Coding Standards

### File Layout (per controller)

```
espasyo.API/
├── Controllers/<Name>Controller.cs      ← Thin HTTP layer only
├── Services/I<Name>Service.cs           ← Interface (contract)
├── Services/<Name>Service.cs            ← Implementation (business logic)
├── Models/<Name>Dto.cs                  ← DTOs, commands, responses
├── Entities/<Entity>.cs                 ← Local EF Core entities
├── Data/ApplicationDbContext.cs         ← DbContext + DbSet + OnModelCreating
└── Middleware/                          ← Cross-cutting HTTP middleware (global exception handling)

espasyo.API.Tests/                       ← Separate test project (services, controllers, integration)
```

### Entity Rule — No Domain References

- **Never reference `espasyo.Domain` from `espasyo.API`.** Create local entities in `espasyo.API/Entities/`.
- Local entities are simple EF Core classes: public setters for EF, private constructor or factory method.
- Do not copy domain event logic (`BaseEntity`, `BaseEvent`) — espasyo.API is a standalone API project.
- **Permanent standalone rule:** `espasyo.API` never promotes entities or services into `espasyo.Domain` / `espasyo.Infrastructure` and never adds new projects or layers. Ported business/ML logic stays in `espasyo.API/Services/` behind interfaces; local entities stay in `espasyo.API/Entities/`.

### DTO Rule — Extract to Models/

- **Never inline DTOs in service files.** Every controller gets its own `Models/<Name>Dto.cs`.
- Use `record` types with `init` properties for immutable DTOs.

### Service Rule — Interface-First + DbContext

- Define `I<Name>Service` interface before implementation.
- Inject `ApplicationDbContext` via constructor (not static, not in-memory Dictionary).
- Use `context.<DbSet>` when the DbSet is declared on ApplicationDbContext.
- Throw typed exceptions (`ArgumentException`, `UnauthorizedAccessException`) — never generic `Exception`.

### Controller Rule — Thin + Typed Results

- Primary constructor injection: `public class <Name>Controller(I<Name>Service service) : ControllerBase`.
- Add `[ProducesResponseType(typeof(T), 200)]` and `[ProducesResponseType(typeof(BadRequestResult), 400)]` on every endpoint.
- Check `ModelState.IsValid` at the start of POST/PUT actions for shape validation; use FluentValidation for business-constraint validation (never rely on `ModelState` alone).
- No generic `catch (Exception)` in controllers — let the global exception middleware map typed exceptions to HTTP status codes (`ArgumentException`/`ValidationException` → 400, `NotFoundException` → 404, `UnauthorizedAccessException` → 401).
- Clamp pagination parameters server-side (`page >= 1`, `1 <= pageSize <= 100`).

### DI Registration (Program.cs)

```csharp
builder.Services.AddScoped<I<Name>Service, <Name>Service>();
```

### DbContext Rule — DbSet + Configuration

- Every entity used by a service needs a `DbSet<T>` property on ApplicationDbContext.
- Configure the entity in `OnModelCreating`: table name, keys, FK relationships, indexes.

### Auth Rule — Enforced (overrides legacy source)

- **JWT auth is enforced on all business controllers** (`[Authorize]` via a global authorization filter or per-controller attribute).
- **Only `UserController` login/refresh endpoints are `[AllowAnonymous]`.**
- Enforcement applies even where the legacy `espasyo.WebAPI` controller has `[Authorize]` commented out — the legacy source does not govern auth.

## Enforced Rules

1. **Controllers are thin.** HTTP plumbing, model binding, and `IActionResult` mapping only. Business logic lives in `espasyo.API/Services/` behind `I<Name>Service` interfaces; data access goes through `ApplicationDbContext` inside services — never in controllers.
2. **Analytics logic lives in `espasyo.API/Services/`** behind interfaces (ported ML, forecast, and manpower services from legacy `espasyo.Infrastructure` / `espasyo.Application`). Do not implement clustering/forecasting/manpower logic in controllers, and never push ML params or business math into the frontend. Legacy `espasyo.Application` / `espasyo.Infrastructure` code is reference only.
3. **Domain purity:** entities/enums/value objects only; no EF attributes, no HTTP types in `espasyo.Domain`.
4. **Dual DB support:** `DatabaseProvider` config key switches between SQLite (dev) and SQL Server (prod) at runtime. Default is SQLite.
5. **No secrets in code.** Connection strings and JWT secret live in `appsettings.json` — never commit real values.
6. **Global exception handling.** All APIs must use a global exception handler middleware (`UseExceptionHandler` or custom middleware). Controllers should not catch generic `Exception` to return 400/500; let the middleware handle it and map to appropriate HTTP status codes.
7. **Input validation standards.** Pagination parameters (`page`, `pageSize`) must be clamped/validated server-side (e.g., `page >= 1`, `1 <= pageSize <= 100`). Use FluentValidation for complex DTOs; never rely solely on `ModelState.IsValid` for business logic constraints.

## Conventions

- **Naming:** PascalCase for types/methods, camelCase for JSON properties (via ASP.NET Core defaults).
- **Guids** as primary keys for all entities.
- **Enum fields stored as strings** in EF Core entities — no Domain enum dependency.
- **DateTimeOffset** for timestamps; `DateTime` only where source requires it.
- **Nullable reference types enabled** (`<Nullable>enable</Nullable>`).
- **Implicit usings enabled** (`<ImplicitUsings>enable</ImplicitUsings>`).
- **DTOs:** Use `record` types with `init` properties for immutable DTOs. Never use mutable classes.
- **Exception handling:** Define custom exception types per domain (e.g., `NotFoundException`, `ConflictException`, `ValidationException`) — never throw generic `Exception`. Map to appropriate HTTP status codes in the global exception middleware; controllers do not catch generic `Exception`.

## Constraints

1. **Aspire (legacy orchestration):** AppHost keeps starting `espasyo.WebAPI` + `espasyo_console` in order; the console waits for the API. `espasyo.API` runs standalone (not orchestrated by AppHost); AppHost rewiring is deferred to legacy decommission, and `espasyo_console` / `espasyo.API` compatibility must be verified before cutover. Keep orchestration concerns in AppHost/ServiceDefaults, not in the API.
2. **SQL Server is external Docker container** (port 1433); Aspire orchestrates processes only and must not provision SQL.
3. **Stray files:** `identifier.sqlite`, `espasyo.db`, `espasyo_dev.db` at repo root are debris — leave them unless asked.
4. **Stale README path:** `README.md` references an old `D:\hobby\nin-architecture`; canonical workspace is `D:\loa\sir_regie`. Don't propagate the old path.
5. **Spec first.** Review existing code and generate its counterpart spec before modifying it; carry out new specs once reviewed. See AGENTS.md §"Agent operating rules".
6. **Legacy projects are reference only.** `espasyo.Domain`, `espasyo.Application`, `espasyo.Infrastructure`, and `espasyo.WebAPI` are not modified except where explicitly approved; `espasyo.API` never references them (see Solution Shape).
