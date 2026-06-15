# Work Log — 2026-06-15 — `docs/readme-coherence`

## Goal
Check whether `README.md` is coherent with the actual project state (`agent.md`,
`user_preference.md`, build config, runtime config) and fix any inaccuracies found.

## Findings & Actions

1. **Broken file path casing** — README's Project Structure tree referenced
   `.github/AGENT.md`; the actual file is `.github/agent.md`. **Fixed** (casing corrected).

2. **Inaccurate analyzer claims** — README claimed "StyleCop and FxCop analysis" in three
   places (intro bullets, Technology Stack table, Development Standards list). The actual
   `Directory.Build.props` configures `Microsoft.CodeAnalysis.NetAnalyzers` v10.0.300 (Roslyn)
   and AsyncFixer v1.6.0 (non-test projects) — StyleCop/FxCop are not used anywhere. **Fixed**
   all three occurrences to describe the real analyzers.

3. **Incorrect application URLs** — README said the app runs at `https://localhost:5001` /
   `http://localhost:5000`. `src/Service.API/Properties/launchSettings.json` actually configures
   `https://localhost:7279` / `http://localhost:5238`, with `launchUrl: "swagger"`. **Fixed**
   the URLs and added a note that Development opens Swagger UI (`/swagger`) and the OpenAPI doc
   (`/openapi/v1.json`), per ADR-016.

4. **Missing OpenAPI/Swagger mention** — folded into the fix for item 3 above (added as part of
   the "Running the Application" note rather than a separate section, to keep the change
   minimal).

5. **Dangling links to non-existent docs** (`CONTRIBUTING.md`, `ARCHITECTURE.md`, `LICENSE`) —
   these files don't exist yet (tracked in `current_state.md` "Next Up"). **Fixed** by softening
   the wording in the Contributing, Support & Help, License, and Maintainers sections to note
   these are planned, instead of linking to/describing files that don't exist. Did **not**
   create the files themselves — that remains a separate "Next Up" item.

6. **Project structure tree / architecture overview** — reviewed against
   `current_state.md`'s detailed structure. The README tree is intentionally high-level
   (top-level dirs only, all of which exist) and not misleading. **No change** made.

## Decisions Made
- None requiring a new ADR — this was a documentation-accuracy fix, not an architectural change.
- No new `pending_decisions.md` entries; the two existing open items (IDE0290, CA1062) are
  unaffected.

## Validation
- Docs-only change; no `dotnet build`/`dotnet test` required or run.

## Next Steps
- See `current_state.md` "Next Up": real Postgres smoke test, and creating
  `ARCHITECTURE.md`/`CONTRIBUTING.md`/`LICENSE` (now explicitly flagged as "planned" in
  README).
