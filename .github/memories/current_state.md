# Current Project State

_Hot tier — reflects ONLY the current state. Overwritten each session, never appended to.
Full session-by-session history lives in `work_log_*.md` (cold tier, not read by default)._

**Last updated**: Session 9 (June 14, 2026) — branch `feature/minimal_api`

## Last Completed Work (Session 9 — OpenAPI Documentation & Swagger UI)
- `src/API/API.csproj` — added `Swashbuckle.AspNetCore.SwaggerUI` v10.2.1
- `src/API/Program.cs` — `AddOpenApi(options => options.AddDocumentTransformer(...))` sets
  `OpenApiInfo` (Title "Order Management API", Version "v1", Description); `app.UseSwaggerUI(...)`
  added inside `IsDevelopment()` block, pointing at `/openapi/v1.json`
- `src/API/Properties/launchSettings.json` — `launchBrowser: true`, `launchUrl: "swagger"` for
  both http/https profiles
- `src/API/Orders/OrderEndpoints.cs` — all 6 endpoints now have `.WithSummary()`,
  `.WithDescription()`, `.Produces<T>(statusCode)` for every response shape (success + 400/404/409
  as applicable per ADR-016)
- `.github/user_preference.md` — new "OpenAPI / Swagger Documentation" subsection: convention
  that every endpoint declares `.WithName/.WithSummary/.WithDescription/.Produces<T>` so
  `/openapi/v1.json` + Swagger UI stay accurate automatically
- `tests/API.Tests/OpenApi/OpenApiDocumentationTests.cs` — 3 new tests (`/openapi/v1.json`,
  `/swagger/index.html`, `GET /` → 302 redirect to `/swagger`)
- `src/API/Program.cs` — `app.MapGet("/", () =>
  Results.Redirect("/swagger")).ExcludeFromDescription();` added inside `IsDevelopment()`, since
  plain `dotnet run` does not reliably honor `launchSettings.json`'s `launchBrowser`/`launchUrl`
  (that's mainly an IDE behavior) — so the app's base URL now redirects to Swagger UI
- ADR-016 added (see `architectural_decisions.md`)
- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: Domain.Tests 23/23, Application.Tests
  38/38, Infrastructure.Tests 11/11, API.Tests 18/18 (90/90 total). Manually verified
  `/swagger/index.html` (200), `/openapi/v1.json` (200, custom title/description, documented
  Orders paths), and `GET /` → redirects to `/swagger/index.html` (200) via
  `dotnet run --project src/API`.

## Project Structure (Current)
```
src/
├── API/
│   ├── Common/{Models,Extensions,Logging,ExceptionHandling}
│   ├── Extensions/ServiceExtension.cs (AddApiServices)
│   ├── Orders/{Requests,OrderEndpoints.cs}  (OpenAPI-documented, ADR-016)
│   └── Program.cs (AddApplication + AddInfrastructure + AddApiServices, AddOpenApi w/
│       document transformer, MapOpenApi + UseSwaggerUI in Development, MapOrderEndpoints)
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
├── API.Tests/           (18 tests, WebApplicationFactory + fakes + OpenApi tests)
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
Yes — OpenAPI documentation + Swagger UI is wired up, existing Orders endpoints are documented,
and all 89 tests pass.
