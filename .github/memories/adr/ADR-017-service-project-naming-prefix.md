# ADR-017: "Service." Prefix on All Project Names

**Date**: June 14, 2026
**Status**: Accepted

## Context
All 8 projects (4 in `src/`, 4 in `tests/`) were named after their layer only (`API`,
`Application`, `Domain`, `Infrastructure`, and their `*.Tests` counterparts). The user requested
that every project — directory, `.csproj` file, and C# namespace/`using` declarations — be
renamed with a `Service.` prefix (e.g. `API` → `Service.API`), so that the namespace continues
to mirror the folder/project structure per `user_preference.md`.

## Decision
1. **Directories and `.csproj` files** renamed via `git mv` (history preserved):
   - `src/API` → `src/Service.API` (`API.csproj` → `Service.API.csproj`)
   - `src/Application` → `src/Service.Application` (`Application.csproj` → `Service.Application.csproj`)
   - `src/Domain` → `src/Service.Domain` (`Domain.csproj` → `Service.Domain.csproj`)
   - `src/Infrastructure` → `src/Service.Infrastructure` (`Infrastructure.csproj` → `Service.Infrastructure.csproj`)
   - `tests/API.Tests` → `tests/Service.API.Tests` (`API.Tests.csproj` → `Service.API.Tests.csproj`)
   - `tests/Application.Tests` → `tests/Service.Application.Tests` (`Application.Tests.csproj` → `Service.Application.Tests.csproj`)
   - `tests/Domain.Tests` → `tests/Service.Domain.Tests` (`Domain.Tests.csproj` → `Service.Domain.Tests.csproj`)
   - `tests/Infrastructure.Tests` → `tests/Service.Infrastructure.Tests` (`Infrastructure.Tests.csproj` → `Service.Infrastructure.Tests.csproj`)
2. **`DotnetCleanCodeBoilerplate.slnx`** — all 8 `<Project Path>` entries updated to the new
   paths.
3. **`ProjectReference` paths** updated in all 8 csproj files to reference the new file names
   (relative paths unchanged, only file names).
4. **`InternalsVisibleTo`** in `Service.Infrastructure.csproj` updated from
   `Infrastructure.Tests` to `Service.Infrastructure.Tests`.
5. **C# namespaces and `using` directives** — the leading namespace segment (`API`,
   `Application`, `Domain`, `Infrastructure`) is prefixed with `Service.` across all ~127 `.cs`
   files in `src/` and `tests/` (e.g. `namespace Application.Orders.Commands` →
   `namespace Service.Application.Orders.Commands`; `using Domain.Orders.ValueObjects` → `using
   Service.Domain.Orders.ValueObjects`). Since `*.Tests` namespaces share the same leading
   segment as their prod counterpart, this single substitution correctly produces
   `Service.API.Tests`, `Service.Application.Tests`, etc.
6. **XML doc `<see cref>` / `<c>` references** to `Domain.Orders...` (in
   `Service.Application/Orders/Commands/*.cs` and
   `Service.Infrastructure/EventStore/MartenEventStore.cs`) updated to
   `Service.Domain.Orders...`.
7. **EF Core migration snapshot/designer files**
   (`Service.Infrastructure/Persistence/Migrations/ApplicationDbContextModelSnapshot.cs` and
   `20260610181722_InitialCreate.Designer.cs`) — the CLR full-name string literals
   (`"Domain.Orders.Order"`, `"Domain.Orders.OrderItem"`,
   `"Domain.Orders.ValueObjects.Address"`, `"Domain.Orders.ValueObjects.Money"`) updated to
   `"Service.Domain.Orders..."` to match the renamed entity namespaces, keeping the snapshot
   consistent with the model (verified via `dotnet ef migrations has-pending-model-changes` —
   no pending changes).
8. **Docs** — `README.md` (project structure tree, `dotnet run --project src/Service.API`,
   `dotnet test tests/Service.Domain.Tests`), `.github/agent.md` (Repository Structure section,
   now also listing `Service.API.Tests` and `Service.Infrastructure.Tests`), and
   `.github/user_preference.md` (3 path references + 2 section headers) updated to the new
   names.
9. **`.gitignore`** — added `*.lscache` (OmniSharp/Roslyn language-server cache files were
   incidentally tracked under the old project names; untracked and deleted as part of this
   cleanup).
10. **Class/type names unchanged** — e.g. `ApplicationDbContext` remains `ApplicationDbContext`;
    only the project-root namespace segment changed. Unrelated string literals (e.g. the
    `"Order Management API"` OpenAPI title) were left untouched.

## Rationale
- Keeps the "namespace mirrors folder structure" convention (`user_preference.md`) intact after
  the rename — namespaces and project/folder names stay in lockstep.
- `git mv` preserves file history across the rename.
- Updating the EF migration snapshot's entity-name strings avoids a spurious
  "pending model changes" diff that would otherwise appear the next time
  `dotnet ef migrations add` runs, without requiring a new migration.

## Consequences
- `dotnet build`: 0 errors, 0 warnings. `dotnet test`: 90/90 passing (Service.Domain.Tests 23,
  Service.Application.Tests 38, Service.Infrastructure.Tests 11, Service.API.Tests 18).
  `dotnet ef migrations has-pending-model-changes`: no pending changes.
- Any future ADRs, scripts, or external tooling that reference the old project names
  (`API.csproj`, `Domain.Tests`, etc.) must use the new `Service.*` names.
