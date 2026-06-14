# Work Log: 2026-06-14 — feature/minimal_api

## Session Goal
Build `src/API/` — Minimal API endpoints mapping HTTP requests to the Order CQRS
commands/queries (ADR-014) via MediatR, returning the standardized `Result<T>` wrapper
(ADR-002), with API-layer exception handling for `ValidationException`, `NotFoundException`,
and `InvalidOrderStateException`.

## Completed

### Common (`src/API/Common/`)
- `Models/Result.cs` — sealed record `Result<T>` (Success, Data, Errors, StatusCode) with
  static factories `Ok(data, statusCode = 200)` / `Failure(errors, statusCode)`. Factory named
  `Ok` (not `Success`) to avoid a member-name collision (CS0102) with the `Success` property.
- `Extensions/ResultExtensions.cs` — `ToHttpResult<T>()` → `Results.Json(result, statusCode:
  result.StatusCode)`.
- `Logging/LoggingExtensions.cs` — new API-layer (digit `1`) logging extensions:
  `LogValidationFailed` (2101), `LogResourceNotFound` (2102), `LogInvalidOrderState` (2103),
  `LogUnhandledException` (3101), following ADR-011.
- `ExceptionHandling/GlobalExceptionHandler.cs` — `IExceptionHandler` mapping
  `ValidationException`→400, `NotFoundException`→404, `InvalidOrderStateException`→409,
  else→500 (generic message, full exception logged).

### Extensions (`src/API/Extensions/ServiceExtension.cs`)
- `AddApiServices()` — `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()`,
  following ADR-012.

### Orders (`src/API/Orders/`)
- `Requests/CreateOrderRequest.cs`, `Requests/AddOrderItemRequest.cs` — API-local request
  records decoupling the HTTP contract from the MediatR commands.
- `OrderEndpoints.cs` — `MapOrderEndpoints` registers `/orders` group with `POST /`,
  `GET /{id:guid}`, `POST /{id:guid}/items`, `/place`, `/ship`, `/cancel`. Each handler injects
  `ISender` + `CancellationToken` and returns a `Result<T>`-wrapped `IResult`.

### `Program.cs`
- Removed the WeatherForecast template endpoint.
- Added `AddApiServices()`, `app.UseExceptionHandler()` (before endpoint mapping),
  `app.MapOrderEndpoints()`.
- Added `public partial class Program;` so `WebApplicationFactory<Program>` can host it.

### New `tests/API.Tests` project
- `API.Tests.csproj` — mirrors `Application.Tests.csproj` + `Microsoft.AspNetCore.Mvc.Testing`;
  references `src/API/API.csproj`; `appsettings.json` copied to output.
- `appsettings.json` — placeholder `ConnectionStrings:Database` (same non-functional pattern as
  `Infrastructure.Tests`), only needed to satisfy `AddInfrastructure`'s non-null check.
- `TestSupport/ApiWebApplicationFactory.cs` — `WebApplicationFactory<Program>` that loads the
  test `appsettings.json` (overriding the empty connection string from `src/API/appsettings.json`)
  and replaces `IOrderRepository`/`IUnitOfWork` with in-memory fakes via `RemoveAll` +
  `AddSingleton`, keeping `ApplicationDbContext`/Marten/Npgsql out of the request path entirely
  (no Docker/Postgres needed for these tests).
- `TestSupport/FakeOrderRepository.cs` — `ConcurrentDictionary<Guid, Order>`-backed
  `IOrderRepository`.
- `TestSupport/FakeUnitOfWork.cs` — no-op `IUnitOfWork.SaveChangesAsync`.
- `Common/ResultTests.cs` — 3 unit tests for `Result<T>.Ok`/`Failure` factory defaults.
- `Orders/*EndpointTests.cs` (6 files, one per endpoint) — full-pipeline integration tests via
  `IClassFixture<ApiWebApplicationFactory>` + `CreateClient()`:
  - `CreateOrderEndpointTests` — 201 + `Location` header + `Result<Guid>`; 400 with validation
    errors for empty `CustomerId`/`Street`.
  - `GetOrderByIdEndpointTests` — 200 + `Result<OrderDto>`; 404 for unknown id.
  - `AddOrderItemEndpointTests` — 200 for an existing draft order; 404 for unknown order id.
  - `PlaceOrderEndpointTests` — 200 after adding an item; 409 when placing with no items.
  - `ShipOrderEndpointTests` — 200 after placing; 409 when shipping a draft order.
  - `CancelOrderEndpointTests` — 200 for a draft order; 404 for unknown order id.
- 15 new tests; `API.Tests` 15/15.

### Solution
- Added `tests/API.Tests/API.Tests.csproj` to `DotnetCleanCodeBoilerplate.slnx`.

## Verification
- `dotnet build`: 0 errors, 0 warnings (all 8 projects).
- `dotnet test`: Domain.Tests 23/23, Application.Tests 38/38, Infrastructure.Tests 11/11,
  API.Tests 15/15 — 87/87 total.
- Manual smoke test (`dotnet run --project src/API`, no local Postgres running):
  - `POST /orders` with empty `CustomerId`/`Street` → `400` with
    `{"success":false,"data":null,"errors":["'Customer Id' must not be empty.","'Street' must
    not be empty."],"statusCode":400}` — confirms `ValidationException` → 400 mapping.
  - `POST /orders` with a valid body and `GET /orders/{id}` both → `500` with
    `{"success":false,"data":null,"errors":["An unexpected error occurred."],"statusCode":500}`
    because no Postgres is running locally (`Npgsql... Connection refused`) — confirms the
    catch-all 500 branch doesn't leak exception details. Full create/get/place/ship/cancel
    happy-path + 404/409 flows are covered by `API.Tests` against the in-memory fakes instead.

## Decisions Made
- `Result<T>` factory methods named `Ok`/`Failure` (not `Success`/`Failure`) — see "Issue
  Encountered" below.
- `InvalidOrderStateException` → 409 Conflict (not explicitly tracked in `pending_decisions.md`
  but identified as needed for `AddOrderItem`/`Place`/`Ship`/`Cancel` to ever return anything
  other than 500 on a domain-rule violation).
- Both "API-Layer Mapping..." pending items moved to `pending_decisions_archive.md` — see
  ADR-015.

## Issue Encountered & Fixed
- Initial `Result<T>` had a static factory method also named `Success`, colliding with the
  `Success` property (CS0102 "type already contains a definition for 'Success'"). Renamed the
  factory to `Ok`.

## Next Up
- `docker-compose up -d` + `dotnet ef database update` (manual, not yet run) — needed for the
  app to serve real requests end-to-end (the 500s observed in the manual smoke test above are
  purely a local-Postgres-not-running issue, not a code issue).
- ARCHITECTURE.md, CONTRIBUTING.md (carried over from Session 7).
- Resolve the two remaining open `pending_decisions.md` items (IDE0290, CA1062) whenever
  convenient.

## Ready to Proceed
Yes — Minimal API layer (Result<T>, exception handling, Orders endpoints, API.Tests) is
complete and verified.

---

# Session 9 — OpenAPI Documentation & Swagger UI

## Session Goal
Add OpenAPI/Swagger documentation that stays up to date as new endpoints are added, document
the existing 6 Orders endpoints, and open the Swagger UI automatically on `dotnet run`.

## Completed
- `src/API/API.csproj` — added `Swashbuckle.AspNetCore.SwaggerUI` (v10.2.1).
- `src/API/Program.cs`:
  - `AddOpenApi(options => options.AddDocumentTransformer(...))` sets `OpenApiInfo` (Title =
    "Order Management API", Version = "v1", Description). Note: `OpenApiInfo` is in namespace
    `Microsoft.OpenApi` (not `Microsoft.OpenApi.Models`) in `Microsoft.OpenApi` v2.0.0.
  - Inside the existing `app.Environment.IsDevelopment()` block (after `app.MapOpenApi()`):
    `app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Order Management
    API v1"));`
- `src/API/Properties/launchSettings.json` — both `http`/`https` profiles now have
  `"launchBrowser": true` and `"launchUrl": "swagger"`.
- `src/API/Orders/OrderEndpoints.cs` — every endpoint now has `.WithSummary(...)`,
  `.WithDescription(...)`, and `.Produces<T>(statusCode)` for each response shape:
  - `CreateOrder`: 201 `Result<Guid>`, 400 `Result<object?>`
  - `GetOrderById`: 200 `Result<OrderDto>`, 404 `Result<object?>`
  - `AddOrderItem`/`PlaceOrder`/`ShipOrder`/`CancelOrder`: 200 `Result<object?>`, 400, 404, 409
- `.github/user_preference.md` — added "OpenAPI / Swagger Documentation" subsection (under
  Architecture & Design → API Layer) documenting the `AddOpenApi`/`MapOpenApi` +
  `UseSwaggerUI` setup and the per-endpoint convention (`.WithName`/`.WithSummary`/
  `.WithDescription`/`.Produces<T>`) that keeps `/openapi/v1.json` and Swagger UI accurate for
  future endpoints without extra wiring.
- `tests/API.Tests/OpenApi/OpenApiDocumentationTests.cs` — 2 new tests:
  - `GET /openapi/v1.json` → 200, `application/json`, contains `/orders` and `/orders/{id}`
    paths.
  - `GET /swagger/index.html` → 200, `text/html`.
- ADR-016 added (OpenAPI documentation + Swagger UI setup and convention).

## Verification
- `dotnet build`: 0 errors, 0 warnings (all 8 projects).
- `dotnet test`: Domain.Tests 23/23, Application.Tests 38/38, Infrastructure.Tests 11/11,
  API.Tests 17/17 — 89/89 total.
- Manual run (`dotnet run --project src/API --launch-profile https`,
  `ASPNETCORE_ENVIRONMENT=Development`):
  - `GET /swagger/index.html` → 200.
  - `GET /openapi/v1.json` → 200, `info.title` = "Order Management API", `info.description` set,
    `/orders` POST has `summary`/`description`/`responses: [201, 400]`, `/orders/{id}` GET has
    `responses: [200, 404]`.

## Issue Encountered & Fixed
- A stale `API` process from an earlier session was still holding ports 5238/7279, causing the
  first manual run attempt to fail with "address already in use" and the curl checks to hit the
  old binary (missing Swagger UI, default OpenAPI title). Killed the stale process (PID 56313)
  and re-ran against the freshly built binary.

## Follow-up: `dotnet run` did not auto-open Swagger
- User reported that `cd src/API && dotnet run` did not automatically open/redirect to
  `/swagger/index.html` as expected, despite `launchSettings.json`'s
  `launchBrowser`/`launchUrl: "swagger"`. Confirmed: plain `dotnet run` from the CLI applies the
  `ASPNETCORE_ENVIRONMENT`/`applicationUrl` from `launchSettings.json` but does not reliably
  launch a browser (that's primarily an IDE/Visual Studio behavior).
- Fix: added `app.MapGet("/", () =>
  Results.Redirect("/swagger")).ExcludeFromDescription();` inside the `IsDevelopment()` block in
  `src/API/Program.cs`, so `GET /` → 302 → `/swagger` → 301 → `/swagger/index.html`. Verified
  manually: `curl -sL http://localhost:5238/` resolves to `/swagger/index.html` (200).
- Added `Should_RedirectToSwagger_When_RequestingRoot` to
  `tests/API.Tests/OpenApi/OpenApiDocumentationTests.cs` (uses
  `factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false })` to
  assert the 302 + `Location: /swagger`).
- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: 90/90 total (API.Tests 18/18).
- ADR-016 updated with this addition and rationale.

## Next Up
- `docker-compose up -d` + `dotnet ef database update` (manual, not yet run) — enables
  end-to-end manual testing against a real Postgres (carried over from Session 8).
- ARCHITECTURE.md, CONTRIBUTING.md (carried over from Session 7/8).
- Two remaining open `pending_decisions.md` items (IDE0290, CA1062) — non-blocking style
  diagnostics (carried over).

## Ready to Proceed
Yes — OpenAPI documentation + Swagger UI is wired up, existing Orders endpoints are documented,
and all 89 tests pass.
