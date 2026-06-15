# Current Project State

_Hot tier — reflects ONLY the current state. Overwritten each session, never appended to.
Full session-by-session history lives in `work_log_*.md` (cold tier, not read by default)._

**Last updated**: Session 10 (June 14, 2026) — branch `refacto/project_name`

## Last Completed Work (Session 10 — "Service." Project Naming Prefix + Using-Directive Formatting)
- All 8 projects renamed with a `Service.` prefix — directories, `.csproj` files, C#
  namespaces/usings, `.slnx`, `ProjectReference`s, `InternalsVisibleTo`, EF migration snapshot
  entity-name strings, and docs (`README.md`, `agent.md`, `user_preference.md`) all updated. See
  ADR-017 for the full mapping and rationale.
- `.gitignore` — added `*.lscache`; stale tracked OmniSharp cache files removed.
- `.editorconfig` — added `dotnet_sort_system_directives_first = true` /
  `dotnet_separate_import_directive_groups = false` (alphabetical `using` ordering) and
  `dotnet_diagnostic.IDE0005.severity = warning` (unused usings now build warnings).
- `Directory.Build.props` — added `<GenerateDocumentationFile>true</GenerateDocumentationFile>`
  (required for IDE0005 to surface on build); suppressed the resulting `CS1591` via
  `.editorconfig` since XML comments are only required on public contracts (per
  `user_preference.md`).
- Fixed the 2 real unused-using findings (`Service.API/Common/Extensions/ResultExtensions.cs`,
  `Service.Infrastructure/Persistence/Migrations/20260610181722_InitialCreate.cs`) and 1
  `CS1574` (unresolved `cref` to `WebApplicationFactory<TEntryPoint>` in `Program.cs`, now plain
  `<c>` text instead of `<see cref>`).
- Ran `dotnet format` across the solution to apply alphabetical `using` ordering to all existing
  files.
- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: 90/90 passing. `dotnet ef migrations
  has-pending-model-changes`: no pending changes.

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
- ARCHITECTURE.md, CONTRIBUTING.md
- Two remaining open `pending_decisions.md` items (IDE0290, CA1062) — non-blocking style
  diagnostics

## Ready to Proceed
Yes — all projects renamed to the `Service.*` convention, build is clean, and all 90 tests pass.
