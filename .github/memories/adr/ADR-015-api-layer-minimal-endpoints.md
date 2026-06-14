# ADR-015: API Layer — Minimal API Endpoints, `Result<T>`, Global Exception Handler

**Date**: June 14, 2026
**Status**: Accepted

## Context
`src/API/` previously only contained the default WeatherForecast template endpoint. The
Application layer (ADR-014) exposes 5 commands and 1 query for the `Order` aggregate via
MediatR. ADR-002 mandates a standardized `Result<T>` response wrapper (Success, Data, Errors,
StatusCode) for all API responses, and `pending_decisions.md` had two open items: mapping
`FluentValidation.ValidationException` to `Result<T>` 400 and
`Application.Common.Exceptions.NotFoundException` to `Result<T>` 404. A third case,
`Domain.Common.InvalidOrderStateException` (thrown by `Order.AddItem/Place/Ship/Cancel` when
the aggregate is in the wrong status), had no API-layer mapping either.

## Decision
1. **`API.Common.Models.Result<T>`** — sealed record with `Success`, `Data`, `Errors`
   (`IReadOnlyCollection<string>`), `StatusCode`, plus static factories `Ok(data, statusCode =
   200)` and `Failure(errors, statusCode)`. (`Success` as a factory name collides with the
   `Success` property — hence `Ok`/`Failure`.)
2. **`API.Common.Extensions.ResultExtensions.ToHttpResult<T>()`** — `Results.Json(result,
   statusCode: result.StatusCode)`.
3. **`API.Common.ExceptionHandling.GlobalExceptionHandler`** (`IExceptionHandler`, registered via
   `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()` in
   `API/Extensions/ServiceExtension.cs::AddApiServices()`, activated via
   `app.UseExceptionHandler()`):
   - `FluentValidation.ValidationException` → 400, `Errors` = validator failure messages
   - `Application.Common.Exceptions.NotFoundException` → 404, `Errors` = [exception.Message]
   - `Domain.Common.InvalidOrderStateException` → 409, `Errors` = [exception.Message]
   - anything else → 500, `Errors` = ["An unexpected error occurred."] (no exception details
     leaked), logged via the new API-layer `LoggingExtensions.LogUnhandledException` (3101)
   All branches write `Result<object?>.Failure(errors, statusCode)` as JSON.
4. **`API/Orders/OrderEndpoints.cs::MapOrderEndpoints`** — `app.MapGroup("/orders")` with 6
   endpoints (`POST /`, `GET /{id:guid}`, `POST /{id:guid}/items`, `/place`, `/ship`,
   `/cancel`), each a private static handler injecting `ISender` + `CancellationToken`. Request
   bodies use small API-local records (`Orders/Requests/CreateOrderRequest`,
   `AddOrderItemRequest`) decoupling the HTTP contract from the MediatR commands.
   `CreateOrder` returns `Results.Created("/orders/{id}", Result<Guid>.Ok(id, 201))`; the void
   commands (`AddOrderItem`/`Place`/`Ship`/`Cancel`) return `Result<object?>.Ok(null)` (200);
   `GetOrderById` returns `Result<OrderDto>.Ok(...)` (200) or `Result<OrderDto?>.Failure([...],
   404)` directly (the query returns `null` rather than throwing, per ADR-014).
5. **`API/Common/Logging/LoggingExtensions.cs`** — new API-layer file (digit `1`) with
   `LogValidationFailed` (2101), `LogResourceNotFound` (2102), `LogInvalidOrderState` (2103),
   `LogUnhandledException` (3101), following ADR-011.
6. The WeatherForecast template endpoint was removed from `Program.cs`.
7. `Program.cs` gains `public partial class Program;` so `WebApplicationFactory<Program>` in the
   new `API.Tests` project can host it.

## Rationale
- Keeps the `Result<T>` envelope and status-code decisions centralized in one exception handler
  rather than scattered try/catch in every endpoint.
- `InvalidOrderStateException` → 409 Conflict follows REST convention for "operation not valid
  given the resource's current state" and was the missing piece for `AddOrderItem`/`Place`/
  `Ship`/`Cancel` to ever return anything other than 500 on a domain-rule violation.
- API-local request records avoid coupling the HTTP contract directly to MediatR command shapes.

## Consequences
- Resolves both open "API-Layer Mapping..." items in `pending_decisions.md` (moved to
  `pending_decisions_archive.md`).
- New `tests/API.Tests` project (WebApplicationFactory + in-memory `IOrderRepository`/
  `IUnitOfWork` fakes — see `TestSupport/`) adds 15 tests, bringing the total to 87
  (Domain.Tests 23, Application.Tests 38, Infrastructure.Tests 11, API.Tests 15).
- Future bounded contexts follow the same `Orders/` → `<Feature>Endpoints.cs` +
  `Requests/*.cs` layout, reusing `Result<T>`, `ResultExtensions`, and `GlobalExceptionHandler`
  unchanged.
