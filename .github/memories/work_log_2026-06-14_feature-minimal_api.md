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
