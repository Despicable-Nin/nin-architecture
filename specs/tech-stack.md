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
| Testing | xUnit (project: `espasyo.API.Tests`) |
| Orchestration | Aspire (`nin-architecture.AppHost`, `nin-architecture.ServiceDefaults`) |

**NuGet notes:**
- EF Core packages at 10.0.0 — update to 10.0.7 when ready (transitive pull already present)
- `Microsoft.EntityFrameworkCore.SqlServer` kept for dual DB support (runtime-switched via config)
- `Microsoft.EntityFrameworkCore.Tools` is dev-only; remove from production builds if needed
- `Microsoft.EntityFrameworkCore.InMemory` used for test fixtures

## Solution Shape (Clean Architecture — strict)

```
espasyo.Domain          → Entities, enums, value objects, domain interfaces  (no deps)
espasyo.Application     → Use cases, DTOs, repository/service interfaces    (→ Domain)
espasyo.Infrastructure  → EF Core, repositories, ML service               (→ Application + Domain)
espasyo.WebAPI          → Legacy production API                             (→ Application + Infrastructure)
espasyo.API             → New main API — discovery/migration phase         (→ standalone, no Domain ref)
espasyo_console         → Seeder tool                                      (→ espasyo.API)
nin-architecture.AppHost   → Aspire app host
nin-architecture.ServiceDefaults → Shared service defaults
```

**Rule:** dependencies point inward only. Never invert them.

## espasyo.API — Coding Standards

### File Layout (per controller)

```
espasyo.API/
├── Controllers/<Name>Controller.cs      ← Thin HTTP layer only
├── Services/I<Name>Service.cs           ← Interface (contract)
├── Services/<Name>Service.cs            ← Implementation (business logic)
├── Models/<Name>Dto.cs                  ← DTOs, commands, responses
├── Entities/                            ← Local EF Core entities (discovery phase)
│   └── <Entity>.cs                      ← Local EF Core entities
├── Data/                                ← ApplicationDbContext only
│   └── ApplicationDbContext.cs          ← DbContext + DbSet + OnModelCreating
└── Tests/Services/<Name>ServiceTests.cs ← Unit tests (TDD)
```

### Entity Rule — No Domain References

- **Never reference `espasyo.Domain` from `espasyo.API`.** Create local entities in `espasyo.API/Entities/`.
- Local entities are simple EF Core classes: public setters for EF, private constructor or factory method.
- Do not copy domain event logic (`BaseEntity`, `BaseEvent`) — espasyo.API is a standalone API project.
- **Lifecycle note:** This exception applies during the discovery/migration phase (espasyo.API as a parallel API). Once espasyo.WebAPI is fully decommissioned and espasyo.API becomes the production API, entities should be evaluated for promotion to `espasyo.Domain` or `espasyo.Infrastructure` per Clean Architecture rules.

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
- Check `ModelState.IsValid` at the start of POST/PUT actions.
- Map exceptions to HTTP status codes: `ArgumentException` → `BadRequest`, `UnauthorizedAccessException` → `Unauthorized`.

### DI Registration (Program.cs)

```csharp
builder.Services.AddScoped<I<Name>Service, <Name>Service>();
```

### DbContext Rule — DbSet + Configuration

- Every entity used by a service needs a `DbSet<T>` property on ApplicationDbContext.
- Configure the entity in `OnModelCreating`: table name, keys, FK relationships, indexes.

### Auth Rule — Match Source

- If source controller has `[Authorize]` commented out → leave it off in espasyo.API.
- If source has `[AllowAnonymous]` on specific endpoints → add it to espasyo.API.
- Do not enable auth unless explicitly requested.

## Enforced Rules

1. **Controllers are thin.** HTTP plumbing, model binding, and `IActionResult` mapping only. Business logic belongs in `espasyo.Application` use cases; data access behind repository interfaces.
2. **Analytics logic lives in `MachineLearningService` (Infrastructure)** behind `IMachineLearningService`. Do not implement clustering/forecasting in controllers.
3. **Domain purity:** entities/enums/value objects only; no EF attributes, no HTTP types in `espasyo.Domain`.
4. **Dual DB support:** `DatabaseProvider` config key switches between SQLite (dev) and SQL Server (prod) at runtime. Default is SQLite.
5. **No secrets in code.** Connection strings and JWT secret live in `appsettings.json` — never commit real values.

## Conventions

- **Naming:** PascalCase for types/methods, camelCase for JSON properties (via ASP.NET Core defaults).
- **Guids** as primary keys for all entities.
- **Enum fields stored as strings** in EF Core entities — no Domain enum dependency.
- **DateTimeOffset** for timestamps; `DateTime` only where source requires it.
- **Nullable reference types enabled** (`<Nullable>enable</Nullable>`).
- **Implicit usings enabled** (`<ImplicitUsings>enable</ImplicitUsings>`).
- **DTOs:** Use `record` types with `init` properties for immutable DTOs. Never use mutable classes.
- **Exception handling:** Define custom exception types per domain (e.g., `NotFoundException`, `ConflictException`, `ValidationException`) — never throw generic `Exception`. Map to appropriate HTTP status codes in controllers.

## Constraints

1. **Aspire:** AppHost starts `espasyo.WebAPI` + `espasyo_console` in order; the console waits for the API. Keep orchestration concerns in AppHost/ServiceDefaults, not in the API.
2. **SQL Server is external Docker container** (port 1433); Aspire orchestrates processes only and must not provision SQL.
3. **Stray files:** `identifier.sqlite`, `espasyo.db`, `espasyo_dev.db` at repo root are debris — leave them unless asked.
4. **Stale README path:** `README.md` references an old `D:\hobby\nin-architecture`; canonical workspace is `D:\loa\sir_regie`. Don't propagate the old path.
5. **Spec first.** Review existing code and generate its counterpart spec before modifying it; carry out new specs once reviewed. See AGENTS.md §"Agent operating rules".
