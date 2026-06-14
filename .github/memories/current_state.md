# Current Project State

_Hot tier — reflects ONLY the current state. Overwritten each session, never appended to.
Full session-by-session history lives in `work_log_*.md` (cold tier, not read by default)._

**Last updated**: Session 8 (June 14, 2026) — branch `feature/minimal_api`

## Last Completed Work (Session 8 — API Layer: Minimal API Endpoints)
- `src/API/Common/Models/Result.cs` — `Result<T>` (ADR-002) with `Ok`/`Failure` factories
- `src/API/Common/Extensions/ResultExtensions.cs` — `ToHttpResult<T>()`
- `src/API/Common/Logging/LoggingExtensions.cs` — API-layer log IDs (2101-2103, 3101)
- `src/API/Common/ExceptionHandling/GlobalExceptionHandler.cs` — `ValidationException`→400,
  `NotFoundException`→404, `InvalidOrderStateException`→409, else→500
- `src/API/Extensions/ServiceExtension.cs` — `AddApiServices()`
- `src/API/Orders/Requests/{CreateOrderRequest,AddOrderItemRequest}.cs`
- `src/API/Orders/OrderEndpoints.cs` — `MapOrderEndpoints` (6 endpoints under `/orders`)
- `src/API/Program.cs` — wired `AddApiServices`/`UseExceptionHandler`/`MapOrderEndpoints`,
  removed WeatherForecast template, added `public partial class Program;`
- New `tests/API.Tests/` (WebApplicationFactory + in-memory `IOrderRepository`/`IUnitOfWork`
  fakes) — 15 new tests
- ADR-015 added (see `architectural_decisions.md`); both "API-Layer Mapping..." pending items
  resolved and archived
- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: Domain.Tests 23/23, Application.Tests
  38/38, Infrastructure.Tests 11/11, API.Tests 15/15 (87/87 total).

## Project Structure (Current)
```
src/
├── API/
│   ├── Common/{Models,Extensions,Logging,ExceptionHandling}
│   ├── Extensions/ServiceExtension.cs (AddApiServices)
│   ├── Orders/{Requests,OrderEndpoints.cs}
│   └── Program.cs (AddApplication + AddInfrastructure + AddApiServices, MapOrderEndpoints)
├── Application/
│   ├── Common/{Behaviors,Logging,Messaging,Exceptions}
│   ├── Orders/{Commands,Queries,Dtos,Mappings}
│   └── Extensions/ServiceExtension.cs (AddApplication, ADR-012)
├── Domain/        (Order Management aggregate)
└── Infrastructure/
    ├── Common/Logging/
    ├── EventStore/ (Marten)
    ├── Extensions/ServiceExtension.cs (AddInfrastructure, ADR-012)
    └── Persistence/ (EF Core: Configurations, Migrations, Repositories)
tests/
├── API.Tests/           (15 tests, WebApplicationFactory + fakes)
├── Application.Tests/   (38 tests)
├── Domain.Tests/         (23 tests)
└── Infrastructure.Tests/ (11 tests)
```

## Next Up
- `docker-compose up -d` + `dotnet ef database update` (manual, not yet run) — enables
  end-to-end manual testing against a real Postgres
- ARCHITECTURE.md, CONTRIBUTING.md
- Two remaining open `pending_decisions.md` items (IDE0290, CA1062) — non-blocking style
  diagnostics

## Ready to Proceed
Yes — Minimal API layer (Result<T>, exception handling, Orders endpoints, API.Tests) is
complete and verified.
