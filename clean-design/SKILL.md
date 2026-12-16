---
name: clean-design
description: 'Implementation-level software design: responsibility allocation, SOLID, cohesion, coupling, abstraction, composition, object and data modelling, code smell prevention and diagnosis, technical debt and behaviour-preserving refactoring techniques. Use for structural decisions before and during coding or when improving existing design.'
argument-hint: 'design, smell, abstraction or refactoring decision'
---

# Clean Design

Choose the simplest complete design that makes the required behaviour easy to understand and change.

# Core Mandates

1. **Give Every Rule an Owner:** Find where each rule, piece of state and external effect belongs. Keep related responsibilities together.
2. **Reuse Before Inventing:** Check existing code and capabilities before adding another mechanism.
3. **Make Complexity Earn Its Place:** Add an interface, type or layer only if it solves a real problem. Do not create one simply because another type exists.
4. **Preserve the Contract:** A structural change must not silently change results, errors, ordering, state or external effects. Follow the approved architecture.

# Instructions

1. From analysis through implementation and review, designs MUST apply KISS, YAGNI and SOLID together, alongside Clean Code's SLAP and DRY. MUST denotes a requirement; MUST NOT a prohibition; SHOULD a default with justified exceptions; MAY an optional technique. Choosing how to comply does not make a principle optional.
2. KISS: the complete implementation MUST be the simplest solution satisfying established requirements and correctness guarantees. MUST NOT add unnecessary indirection, configuration, layers, dependencies or complexity, or trade correctness or maintainability for fewer lines.
3. YAGNI: every capability, abstraction and mechanism MUST address an established requirement or engineering necessity, including safety, security and reliability. MUST NOT add functionality, extension points, configuration or infrastructure for hypothetical needs alone.
4. SOLID: methods, classes and modules MUST have cohesive responsibilities, separating materially different change drivers at an appropriate boundary. Designs MUST support established variation without unnecessary changes to unrelated responsibilities; substitutes MUST preserve behavioural contracts and invariants; consumers MUST NOT depend on unneeded capabilities; and dependencies MUST preserve established boundaries without coupling high-level policy to inappropriate low-level details. See [SOLID](references/solid.md).
5. Resolve tensions using the simplest cohesive solution that preserves requirements and guarantees: MUST NOT use SLAP to justify fragmentation, OCP speculative extensibility, DRY unrelated coupling, or DIP an interface for every class. A private helper MAY clarify one caller; a new service or interface needs a real responsibility, dependency or supported variation.
6. During implementation and existing review, MUST assess the complete result and resolve material violations introduced or exposed within authorised scope. An unavoidable departure MUST have a concrete, defensible justification; convenience, effort and passing checks are insufficient. MUST NOT consider an implementation complete with an unresolved material violation unless a justified exception has been established. Do not rewrite unrelated code or add a review phase.

# Reference Material

Read the reference that helps settle the current design decision. Do not load the entire catalogue.

| If you need to... | Read |
| --- | --- |
| Decide what belongs together | [Class design](references/design.md) |
| Decide whether to extract a helper, interface or service | [Abstraction decisions](references/abstraction-decisions.md) |
| Compare concrete alternatives | [Meaningful abstraction](examples/meaningful-abstraction.md), [unnecessary abstraction](examples/unnecessary-abstraction.md), or [design decisions](examples/design-decisions.md) |
| Apply a structural change safely | [Refactoring decisions](references/refactoring-decisions.md) and [verification](references/verification.md) |
| Improve a design as you work | [Successive refinement](references/emergent-design.md) |
| Understand a specific design principle | [SOLID](references/solid.md) or [preventative design](references/preventative-design.md) |
| Assess whether a superseded mechanism can be removed | [Dead code](references/smells/dispensables.md#dead-code) |
| Diagnose a specific smell | The matching file under `references/smells/` or [additional diagnostics](references/additional-diagnostics.md) |
| Apply a particular refactoring | The matching file under `references/techniques/` |

Follow the repository's approved architecture. This skill supplies design knowledge, not a separate planning process, permission to change architecture or a required review stage.
