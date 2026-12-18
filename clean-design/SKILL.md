---
name: clean-design
description: 'Implementation-level software design: responsibility allocation, SOLID, cohesion, coupling, abstraction, composition, object and data modelling, code smell prevention and diagnosis, technical debt and behaviour-preserving refactoring techniques. Use for structural decisions before and during coding or when improving existing design.'
argument-hint: 'design, smell, abstraction or refactoring decision'
---

# Clean Design

Design the smallest complete change that meets the agreed requirements. Use this guidance for responsibility, boundaries between collaborators, shared behaviour and refactoring. Follow the repository's approved architecture.

## Instructions

Apply YAGNI, SOLID, SLAP, DRY and KISS together. These constraints hold during implementation and review. The questions below guide decisions without adding a separate workflow or report.

1. **Scope.** Identify what the caller needs and what must stay true. Distinguish a contract from an incidental implementation choice. For a refactor preserve observable results, errors, ordering and side effects. Resolve conflicts with governing requirements before changing behaviour.
2. **Ownership.** Give each decision, invariant, resource and effect a clear owner. Keep cohesive changes together. Isolate independent reasons to change. Preserve dependency direction, substitution contracts and narrow consumer needs. Support established variations without building hypothetical ones.
3. **Reuse.** Check the closest working example and the capabilities already installed. Before writing custom machinery, identify the unmet guarantee. Verify consequential framework behaviour against the installed version. If a small exception is necessary, keep it local and test the reason it exists.
4. **Abstraction.** A helper with one caller can be valuable when it owns a distinct decision or lower-level operation. A forwarding layer needs a real contract, translation, isolation or execution responsibility. Share knowledge that changes together. Keep independently evolving policies separate even when their code looks alike.
5. **Simplicity.** Trace a normal case and a relevant failure from the consumer. Compare keeping, removing and changing the current mechanism against the same constraints. Prefer fewer moving parts where guarantees are equivalent. Reject simplifications that hide costs, split atomic work or weaken failure handling.

For example, two entry points can share one eligibility decision while retaining different error responses. Extract the decision. Keep each response with its caller. Avoid a common base class just to share the call.

Fix material issues within authorised implementation scope. In a review, report concrete effects and proportionate remedies. Preserve sound code. Method counts, file counts and passing tests alone cannot settle design quality.

## Reference material

Read the matching reference when a decision needs more depth. For a disputed abstraction, compare the two contrasting examples. Reuse material already in context. Avoid automatically loading sibling skills and their references.

| If you need to... | Read |
| --- | --- |
| Decide what belongs together | [Class design](references/design.md) |
| Decide whether to extract a helper, interface or service | [Abstraction decisions](references/abstraction-decisions.md) |
| Design, refactor or review structural responsibilities | [Meaningful abstraction](references/examples/meaningful-abstraction.md) and [unnecessary abstraction](references/examples/unnecessary-abstraction.md); [design decisions](references/examples/design-decisions.md) for additional context |
| Apply a structural change safely | [Refactoring decisions](references/refactoring-decisions.md) and [verification](references/verification.md) |
| Improve a design as you work | [Successive refinement](references/emergent-design.md) |
| Understand a specific design principle | [SOLID](references/solid.md) or [preventative design](references/preventative-design.md) |
| Assess whether a superseded mechanism can be removed | [Dead code](references/smells/dispensables.md#dead-code) |
| Diagnose a specific smell | The matching file under `references/smells/` or [additional diagnostics](references/additional-diagnostics.md) |
| Apply a particular refactoring | The matching file under `references/techniques/` |
