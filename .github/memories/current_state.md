# Current Project State

_Hot tier — reflects ONLY the current state. Overwritten each session, never appended to.
Full session-by-session history lives in `work_log_*.md` (cold tier, not read by default)._

**Last updated**: Session 12 (June 21, 2026) — branch `feature/get-orders-pagination`

## Last Completed Work (Session 12 — "GET /orders with pagination")
- Added `GET /orders` endpoint with pagination (`page`, `pageSize` query-string params, defaults 1/10, max pageSize=100)
- New `PagedResultDto<T>` in `Service.Application/Common/Dtos/`
- Extended `IOrderRepository.GetAllAsync` (tuple return) + implemented in `OrderRepository`
- `GetOrdersQuery` / `GetOrdersValidator` / `GetOrdersHandler` in one file (ADR-014 convention)
- `FakeOrderRepository.GetAllAsync` implemented for API integration tests
- `OrderConfiguration.CreatedAtUtc` now converts `DateTimeOffset` → `long` (UTC ticks) for SQLite ORDER BY compatibility while remaining lossless on PostgreSQL
- All tests green: Domain.Tests 23, Application.Tests 44, Infrastructure.Tests 13, API.Tests 23

## Project Structure (Current)
```
src/
├── Service.API/
│   ├── Common/{Models,Extensions,Logging,ExceptionHandling}
│   ├── Extensions/ServiceExtension.cs (AddApiServices)
│   ├── Orders/{Requests,OrderEndpoints.cs}  (GET /orders + GET /{id} + 5 command endpoints)
│   └── Program.cs
├── Service.Application/
│   ├── Common/{Behaviors,Logging,Messaging,Exceptions,Dtos/PagedResultDto.cs}
│   ├── Orders/{Commands,Queries/GetOrdersQuery.cs+GetOrderByIdQuery.cs,Dtos,Mappings}
│   └── Extensions/ServiceExtension.cs (AddApplication)
├── Service.Domain/        (Order aggregate; IOrderRepository now includes GetAllAsync)
└── Service.Infrastructure/
    ├── Common/Logging/
    ├── EventStore/ (Marten)
    ├── Extensions/ServiceExtension.cs (AddInfrastructure)
    └── Persistence/ (EF Core: Configurations, Migrations, Repositories/OrderRepository)
tests/
├── Service.API.Tests/           (23 tests, incl. GetOrders endpoint tests)
├── Service.Application.Tests/   (44 tests, incl. GetOrdersHandler + GetOrdersValidator)
├── Service.Domain.Tests/         (23 tests)
└── Service.Infrastructure.Tests/ (13 tests, incl. GetAllAsync repository tests)
```

## Next Up
- `docker-compose up -d` + `dotnet ef database update` — enables end-to-end manual testing against real Postgres
- `ARCHITECTURE.md`, `CONTRIBUTING.md`, `LICENSE` — README references these as "planned"
- Two remaining open `pending_decisions.md` items (IDE0290, CA1062) — non-blocking style diagnostics

## Ready to Proceed
Yes — GET /orders pagination complete; build 0 warnings, all 103 tests green.
