# ADR-018: Paginated GET /orders Endpoint

**Date**: June 21, 2026
**Status**: Accepted

## Context
The Orders bounded context had 6 endpoints (5 commands + `GET /{id:guid}`) but no way to list
all orders. Consumers need a paginated list for dashboards, reporting, and admin UIs. Three
design questions arose: how to represent the paginated response, where to place the shared DTO,
and how to pass pagination parameters via the Minimal API.

## Decision
1. **`GetAllAsync` returns a `(IReadOnlyList<Order> Items, int TotalCount)` tuple** — the tuple
   is returned directly from the repository so the application layer can construct the
   `PagedResultDto<T>` without a second round-trip count query. The `IReadOnlyList<T>` (not
   `IList<T>`) signals to callers that the result should not be mutated.
2. **`PagedResultDto<T>` lives in `Service.Application/Common/Dtos/`** — it is a generic,
   domain-agnostic wrapper (no Order-specific fields), so it belongs in `Common/Dtos/` rather
   than `Orders/Dtos/`, keeping it reusable across future bounded contexts without coupling.
3. **GET endpoints with simple query-string params use direct method parameters (no request
   record)** — Minimal API binds `int page = 1` and `int pageSize = 10` directly from the query
   string. An API-local request record would add noise for a two-parameter GET with defaults.
   This follows the same principle as `GetOrderByIdAsync` (single `Guid id` param) and is
   consistent with the pattern established in ADR-015.
4. **Default `page=1`, default `pageSize=10`, max `pageSize=100`** — validation enforced by
   `GetOrdersValidator` (`Page >= 1`; `PageSize >= 1`; `PageSize <= 100`). The
   `GlobalExceptionHandler` (ADR-015) maps `ValidationException` → 400, so no try/catch is
   needed in the endpoint handler.
5. **Stable ordering by `Order.CreatedAtUtc` ascending** — creation order is the natural,
   deterministic sort for an order list. Ascending means oldest orders appear first (natural
   chronological reading order).
6. **`DateTimeOffset` stored as UTC ticks (`long`)** — `OrderConfiguration` adds a
   `HasConversion(dto => dto.UtcTicks, ticks => new DateTimeOffset(ticks, TimeSpan.Zero))`
   for `CreatedAtUtc`. SQLite (used in Infrastructure tests) does not support `DateTimeOffset`
   in `ORDER BY` clauses; storing as `long` ticks is lossless, maintains sort order, and is
   compatible with both SQLite and PostgreSQL. This is a schema-level change (column type
   changes from timestamp to integer in SQLite; PostgreSQL `bigint` vs. `timestamptz` — a future
   migration is needed before deploying to production Postgres).
7. **API integration test isolation via separate fixture classes** — because `IClassFixture<T>`
   creates one factory instance per class and `FakeOrderRepository` is a singleton within that
   factory, tests that assert exact counts are placed in their own classes
   (`GetOrdersEndpointTests`, `GetOrdersEndpointWithTwoOrdersTests`,
   `GetOrdersEndpointPaginationTests`) so each class starts with an empty store.

## Rationale
- Tuple return from `GetAllAsync` avoids two separate DB queries (one for items, one for count)
  while keeping the repository interface clean — the caller knows exactly what was retrieved.
- `Common/Dtos/` placement follows the principle that cross-cutting application concerns (shared
  pagination, shared error models) live in `Common/`, not in bounded-context folders.
- Direct query-string parameters are the Minimal API idiomatic approach for simple GET endpoints;
  they appear in the OpenAPI document automatically and are bound with defaults natively.
- UTC ticks conversion resolves the SQLite ORDER BY limitation cleanly without diverging the
  infrastructure implementation from the production path.

## Consequences
- A new EF Core migration is required before deploying to production Postgres because
  `CreatedAtUtc` column type changes from `timestamptz` to `bigint`. Until the migration is
  applied, the existing data must be backfilled.
- `PagedResultDto<T>` is available for any future bounded context that needs a paginated list
  endpoint — no duplication needed.
- Future list endpoints follow the same pattern: `GetAllAsync(page, pageSize)` tuple + handler
  maps to `PagedResultDto<T>` + endpoint uses direct query-string params.

## Areas touched
- `src/Service.Domain/Orders/IOrderRepository.cs` — new `GetAllAsync` method
- `src/Service.Application/Common/Dtos/PagedResultDto.cs` — new file
- `src/Service.Application/Orders/Queries/GetOrdersQuery.cs` — new file (query + validator + handler)
- `src/Service.Infrastructure/Persistence/Repositories/OrderRepository.cs` — `GetAllAsync` impl
- `src/Service.Infrastructure/Persistence/Configurations/OrderConfiguration.cs` — UTC ticks conversion
- `src/Service.API/Orders/OrderEndpoints.cs` — `GET /orders` endpoint + handler method
- `tests/Service.API.Tests/TestSupport/FakeOrderRepository.cs` — `GetAllAsync` impl
- `tests/Service.API.Tests/Orders/GetOrdersEndpointTests.cs` — 5 new tests (3 classes)
- `tests/Service.Application.Tests/Orders/Queries/GetOrdersHandlerTests.cs` — 2 new tests
- `tests/Service.Application.Tests/Orders/Queries/GetOrdersValidatorTests.cs` — 4 new tests
- `tests/Service.Infrastructure.Tests/Persistence/Repositories/OrderRepositoryTests.cs` — 2 new tests
