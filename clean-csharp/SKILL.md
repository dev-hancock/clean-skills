---
name: clean-csharp
description: 'C# and .NET language/platform expertise. Use when implementing, refactoring or reviewing C# source (.cs, C# in .razor), checking type semantics, nullability, idioms, async/cancellation, resource lifetimes, or using the .NET SDK, compiler, analysers and test tooling. Apply only to the relevant language/platform scope.'
---

# C# and .NET

## Operating rules

Apply to C# code and relevant .NET tooling. Inspect only the configuration that affects the decision, such as the target framework, nullable context, analyser settings or test runner. Follow controlling repository conventions and fixed contracts. Preserve the agreed architecture and apply SLAP, DRY, SOLID, KISS and YAGNI.

- Choose established .NET capabilities supported by the installed version. Avoid upgrading packages or introducing a dependency for a style preference. Keep data records simple. Give types behaviour when they own real invariants.
- Validate external input at the trust boundary. Use established Try patterns for ordinary conversion failures. Preserve meaningful error distinctions and required checks at later trust or concurrency boundaries.
- Use contextual names and descriptive collaborators such as `logger`, `timeProvider` and `cancellationToken`. Prefer `_logger` for a retained instance logger. Keep meaningful distinctions. Avoid extra fields solely to satisfy naming.
- Keep short lists on one line where readable. For multiline declarations and calls, put each parameter or argument on its own line. Apply consistent vertical layout to multiline initialisers and fluent chains. Group related statements with semantic whitespace.
- Respect cancellation, asynchronous disposal, resource ownership and the lifetime of scoped services. Follow repository policy for `ConfigureAwait`. Investigate analyser feedback against runtime behaviour and controlling build settings. Avoid mechanical sweeps or suppressions.
- Verify affected code using the repository's existing SDK, build and test conventions. Preserve required checks. Clearly identify any incompatible toolchain or skipped verification.

## Reference material

For naming or formatting work, use coding standards. For structural work, consult the specific topic below when it affects the change. Reuse current evidence and examples. No automatic cascade into other catalogues.

| Concern | Reference |
| --- | --- |
| C# naming, types, nullability, expressions, collections, formatting defaults and public API documentation | [Coding standards](references/coding-standards.md) |
| Async, cancellation, task ownership, disposal and resource lifetime | [Runtime and resource safety](references/dotnet.md) |
| Build, tests, compiler diagnostics, SDK and existing tooling | [.NET verification](references/verification.md) |
| CSHARP-* review identifiers and evidence thresholds | [C# review standards](references/review-standards.md) |
| Concrete language illustrations, only where helpful | [Examples](references/examples.md) |

## Boundaries

Clean Code owns general readability and evidence. Clean Design owns abstraction decisions. Follow the repository's architecture and active delivery workflow. A review alone does not authorise changes. Report material conflicts or missing evidence.
