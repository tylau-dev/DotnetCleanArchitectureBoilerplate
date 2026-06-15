# Work Log — 2026-06-14 — `refacto/project_name`

## Completed
- Cleaned `bin/`/`obj/` from all 8 project directories before renaming.
- `git mv`'d all 8 project directories and `.csproj` files to add a `Service.` prefix:
  - `src/API` → `src/Service.API` (`API.csproj` → `Service.API.csproj`)
  - `src/Application` → `src/Service.Application` (`Application.csproj` → `Service.Application.csproj`)
  - `src/Domain` → `src/Service.Domain` (`Domain.csproj` → `Service.Domain.csproj`)
  - `src/Infrastructure` → `src/Service.Infrastructure` (`Infrastructure.csproj` → `Service.Infrastructure.csproj`)
  - `tests/API.Tests` → `tests/Service.API.Tests`
  - `tests/Application.Tests` → `tests/Service.Application.Tests`
  - `tests/Domain.Tests` → `tests/Service.Domain.Tests`
  - `tests/Infrastructure.Tests` → `tests/Service.Infrastructure.Tests`
- Updated `DotnetCleanCodeBoilerplate.slnx` (all 8 `<Project Path>` entries).
- Updated `ProjectReference` paths in all 8 csproj files, and
  `InternalsVisibleTo Include="Infrastructure.Tests"` → `"Service.Infrastructure.Tests"` in
  `Service.Infrastructure.csproj`.
- Bulk-renamed the leading namespace segment (`API`/`Application`/`Domain`/`Infrastructure` →
  `Service.*`) in `namespace`/`using` declarations across all ~127 `.cs` files in `src/` and
  `tests/` via `sed`.
- Fixed a double-prefix bug (`Service.Service.Domain...`) introduced by a follow-up `sed` pass
  that re-matched already-renamed `Service.Domain.Orders` substrings in 6 files (5
  `Service.Application/Orders/Commands/*.cs` + `MartenEventStore.cs`).
- Updated XML doc `<see cref="Domain.Orders...">` / `<c>Domain.Orders.Events</c>` references to
  `Service.Domain.Orders...` in the same 6 files.
- Updated EF migration snapshot/designer entity-name string literals
  (`"Domain.Orders.*"` → `"Service.Domain.Orders.*"`) in
  `ApplicationDbContextModelSnapshot.cs` and `20260610181722_InitialCreate.Designer.cs`.
- Updated `README.md` (project tree, `dotnet run --project src/Service.API`, `dotnet test
  tests/Service.Domain.Tests`; also added the previously-undocumented `Service.API.Tests` and
  `Service.Infrastructure.Tests` rows), `.github/agent.md` (Repository Structure — added the two
  missing test projects too), and `.github/user_preference.md` (3 path references + 2 section
  headers: "Unit Tests (Service.Domain.Tests)" / "Integration Tests
  (Service.Application.Tests)").
- Added `*.lscache` to `.gitignore` and removed 8 stale tracked OmniSharp `.lscache` files (4
  `src/*`, 4 `tests/*`) that had been incidentally committed under the old project names.
- Also updated, per this session's earlier plan-task convention change, `.claude/commands/plan-task.md`
  and `.github/prompts/plan-task.prompt.md` to always read `.github/user_preference.md` in full
  in Step 2 (not just relevant sections).

## Verification
- `dotnet build` → 0 errors, 0 warnings.
- `dotnet test` → 90/90 passing (Service.Domain.Tests 23, Service.Application.Tests 38,
  Service.Infrastructure.Tests 11, Service.API.Tests 18).
- `dotnet ef migrations has-pending-model-changes --project src/Service.Infrastructure/...
  --startup-project src/Service.API/...` → "No changes have been made to the model since the
  last migration."
- Final repo-wide grep for stray `API.csproj`/`Application.csproj`/`Domain.csproj`/
  `Infrastructure.csproj`/`*.Tests` references (excluding `bin/`, `obj/`, `.git/`,
  `.github/memories/`) → none found.

## Decisions
- Documented as ADR-017 (see `architectural_decisions.md` index).

## Blockers / Issues
- None.

## Next Steps
- See `current_state.md` "Next Up" (unchanged from prior session: docker-compose/EF database
  update manual verification, ARCHITECTURE.md/CONTRIBUTING.md, two open style-diagnostic
  decisions).

## Completed (follow-up — Using-Directive Formatting)
- `.editorconfig`: added a "Using directive preferences" block
  (`dotnet_sort_system_directives_first = true`, `dotnet_separate_import_directive_groups =
  false`) so `using` directives sort alphabetically (non-`System` namespaces grouped together,
  alphabetical), plus `dotnet_diagnostic.IDE0005.severity = warning` to flag unused usings as
  build warnings.
- `Directory.Build.props`: added `<GenerateDocumentationFile>true</GenerateDocumentationFile>` —
  required for IDE0005 to actually surface during `dotnet build` (Roslyn limitation,
  dotnet/roslyn#41640). This also activates `CS1591` (missing XML comment on public members),
  which was pre-emptively suppressed via `.editorconfig`
  (`dotnet_diagnostic.CS1591.severity = none`) per the "XML comments on public contracts only"
  convention in `user_preference.md`.
- Enabling `GenerateDocumentationFile` surfaced 3 new warnings, all fixed:
  - `IDE0005` unused `using Microsoft.AspNetCore.Http;` in
    `src/Service.API/Common/Extensions/ResultExtensions.cs` (redundant — implicitly imported by
    the Web SDK) — removed.
  - `IDE0005` unused `using System;` in
    `src/Service.Infrastructure/Persistence/Migrations/20260610181722_InitialCreate.cs`
    (redundant — covered by `ImplicitUsings`) — removed.
  - `CS1574` unresolved `cref="Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory{TEntryPoint}"`
    in `src/Service.API/Program.cs` (type lives in a test-only package not referenced by the API
    project) — changed the doc comment from `<see cref=...>` to plain `<c>` text.
- Ran `dotnet format DotnetCleanCodeBoilerplate.slnx` to apply alphabetical `using` ordering
  across all existing files (mostly test files: `Service.Application.Tests`,
  `Service.Domain.Tests`, `Service.Infrastructure.Tests`, and `Program.cs`).

## Verification (follow-up)
- `dotnet build` → 0 errors, 0 warnings (down from 3 transient warnings introduced by enabling
  `GenerateDocumentationFile`).
- `dotnet test` → 90/90 passing (unchanged).
