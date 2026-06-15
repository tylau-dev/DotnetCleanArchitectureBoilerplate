# Current Project State

_Hot tier — reflects ONLY the current state. Overwritten each session, never appended to.
Full session-by-session history lives in `work_log_*.md` (cold tier, not read by default)._

**Last updated**: Session 11 (June 15, 2026) — branch `docs/readme-coherence`

## Last Completed Work (Session 11 — "README Coherence Review")
- Reviewed `README.md` for accuracy against `agent.md`, `user_preference.md`,
  `Directory.Build.props`, and `src/Service.API/Properties/launchSettings.json`. Fixed:
  - `.github/AGENT.md` → `.github/agent.md` (casing, broken on case-sensitive filesystems)
  - "StyleCop and FxCop analysis" (3 occurrences) → "Roslyn analyzers
    (`Microsoft.CodeAnalysis.NetAnalyzers`) and AsyncFixer" to match the actual configured
    analyzers
  - App URLs `https://localhost:5001`/`http://localhost:5000` → actual
    `https://localhost:7279`/`http://localhost:5238` from `launchSettings.json`; added a note
    that `/swagger` (Swagger UI) and `/openapi/v1.json` (OpenAPI doc) are available in
    Development (ADR-016)
  - Softened dangling links to non-existent `CONTRIBUTING.md`, `ARCHITECTURE.md`, `LICENSE`
    (Contributing, Support & Help, License, Maintainers sections) to note these files are
    planned rather than implying they exist
- No code changes; no build/test run needed (README-only).

## Project Structure (Current)
```
src/
├── Service.API/
│   ├── Common/{Models,Extensions,Logging,ExceptionHandling}
│   ├── Extensions/ServiceExtension.cs (AddApiServices)
│   ├── Orders/{Requests,OrderEndpoints.cs}  (OpenAPI-documented, ADR-016)
│   └── Program.cs (AddApplication + AddInfrastructure + AddApiServices, AddOpenApi w/
│       document transformer, MapOpenApi + UseSwaggerUI in Development, MapOrderEndpoints)
├── Service.Application/
│   ├── Common/{Behaviors,Logging,Messaging,Exceptions}
│   ├── Orders/{Commands,Queries,Dtos,Mappings}
│   └── Extensions/ServiceExtension.cs (AddApplication, ADR-012)
├── Service.Domain/        (Order Management aggregate)
└── Service.Infrastructure/
    ├── Common/Logging/
    ├── EventStore/ (Marten)
    ├── Extensions/ServiceExtension.cs (AddInfrastructure, ADR-012)
    └── Persistence/ (EF Core: Configurations, Migrations, Repositories)
tests/
├── Service.API.Tests/           (18 tests, WebApplicationFactory + fakes + OpenApi tests)
├── Service.Application.Tests/   (38 tests)
├── Service.Domain.Tests/         (23 tests)
└── Service.Infrastructure.Tests/ (11 tests)
```

## Next Up
- `docker-compose up -d` + `dotnet ef database update` (manual, not yet run) — enables
  end-to-end manual testing against a real Postgres
- `ARCHITECTURE.md`, `CONTRIBUTING.md`, `LICENSE` — README now references these as "planned";
  creating them is still outstanding
- Two remaining open `pending_decisions.md` items (IDE0290, CA1062) — non-blocking style
  diagnostics

## Ready to Proceed
Yes — README.md is now accurate; no build/test impact (docs-only change).
