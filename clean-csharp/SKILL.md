---
name: clean-csharp
description: 'C# and .NET language/platform expertise. Use when implementing, refactoring or reviewing C# source (.cs, C# in .razor), checking type semantics, nullability, idioms, async/cancellation, resource lifetimes, or using the .NET SDK, compiler, analysers and test tooling. Apply only to the relevant language/platform scope.'
---

# C# and .NET

Use idiomatic, readable C# and correct .NET runtime semantics. This skill provides language and platform expertise, not a project architecture, stack selection, delivery process or second Clean Code standard.

## Operating rules

Inspect scoped source and relevant project configuration (target framework, language version, nullable settings, `.editorconfig`, analysers, SDK/test runner). Reuse known evidence; do not inspect every manifest by default. C# and .NET implementation MUST apply the mandatory SLAP and DRY rules in Clean Code, KISS, YAGNI and SOLID in Clean Design, and established architectural boundaries; use language and runtime semantics to preserve their guarantees. Preserve authorised behaviour and public contracts. Follow controlling repository conventions, including formatting and tooling; disclose material conflicts. Do not upgrade versions, install packages or introduce a framework to satisfy this guide. A review does not authorise edits or commands with write effects.

**Required naming and formatting guidance:** For C# structural implementation, refactoring or review (including a complete-class or method assessment), MUST read [coding standards](references/coding-standards.md) before deciding or assessing the structure. Apply Clean Code's required readability and example calibration. Reuse current content already loaded in this agent's context; perceived simplicity and small diffs do not exempt structural work. For a task specifically concerning C# naming or formatting, MUST also load coding standards. If unavailable, disclose the limitation.

Within authorised scope, use accurate contextual names, descriptive collaborators (`logger`, `timeProvider`) and `cancellationToken` where contracts permit; use `_logger` for a retained private instance logger unless a meaningful distinction or controlling convention requires otherwise. Do not create redundant fields merely for naming. When an argument or parameter list is multiline, MUST place each argument or parameter on its own line. Preserve fixed signatures and controlling repository configuration; apply semantic whitespace as defined by Clean Code.

Use the smallest additional applicable reference:

| Concern | Reference |
| --- | --- |
| C# naming, types, nullability, expressions, collections, formatting defaults and public API documentation | [Coding standards](references/coding-standards.md) |
| Async, cancellation, task ownership, disposal and resource lifetime | [Runtime and resource safety](references/dotnet.md) |
| Build, tests, compiler diagnostics, SDK and existing tooling | [.NET verification](references/verification.md) |
| CSHARP-* review identifiers and evidence thresholds | [C# review standards](references/review-standards.md) |
| Concrete language illustrations, only where helpful | [Examples](references/examples.md) |

Do not open all references merely because the project contains C#. In mixed-language repositories, apply C# language rules only to the C# portion; use .NET tooling guidance only where the actual build/test runtime applies. Unsupported API or language features require evidence of compatibility, not guesses.

## Boundaries

- clean-code owns universal readability, reliability, concurrency, tests and evidence-based verification. Load its required readability and calibration references when applicable; consult other relevant references as needed.
- clean-design owns responsibility, abstraction and structural design. C# features do not justify creating new abstractions on their own.
- Repository architecture and applicable separately installed architecture guidance own architectural boundaries and cross-component guarantees.
- EGM owns implementation and independent review workflows. Follow the active EGM skill, not a second delivery procedure.

These are complementary skills, not mandatory dependencies for every C# question. If one is unavailable, use repository policy and report material limitations. Do not introduce a second workflow or review severity model. Do not select a test library, outcome type, ORM, DI container or messaging framework on behalf of a repository.
