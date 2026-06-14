# Pending Decisions

_Hot tier — open items only. Resolved decisions are archived in `pending_decisions_archive.md`
(cold tier, not read by default)._

## Summary
2 open items below; otherwise all major architectural decisions have been confirmed.

---

## Open: IDE0290 "Use primary constructor" suggestion across behavior/service classes

**Raised**: June 10, 2026 (IDE diagnostics on `UnitOfWorkBehavior.cs`, suggestion severity)

The IDE suggests IDE0290 "Use primary constructor" for most behavior/service classes that
have a single-purpose constructor (e.g. `UnitOfWorkBehavior`, `ValidationBehavior`,
`LoggingBehavior`, `MartenEventStore`, `ApplicationDbContext`, `OrderRepository`). This is a
suggestion-severity, non-blocking diagnostic. Whether to adopt primary constructors
repo-wide (and how that interacts with XML doc comments on constructor parameters) is a
separate, unresolved style decision — not addressed in this session.

---

## Open: CA1062 "Validate parameter is non-null" on pipeline behavior `next` delegate

**Raised**: June 10, 2026 (IDE diagnostics on `UnitOfWorkBehavior.cs`, suggestion severity)

CA1062 suggests validating that `next` (the `RequestHandlerDelegate<TResponse>` parameter of
`Handle(..., RequestHandlerDelegate<TResponse> next, ...)`) is non-null before use, in
`UnitOfWorkBehavior`, `ValidationBehavior`, and `LoggingBehavior`. MediatR guarantees `next`
is non-null, so adding a defensive null-check would contradict the "don't validate what can't
happen" principle. This is a separate, unresolved decision on whether/how to suppress this
diagnostic for these pipeline behaviors — not addressed in this session.
