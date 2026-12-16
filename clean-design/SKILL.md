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

1. From analysis through implementation and review, designs MUST apply all five principles together: YAGNI governs feature and solution scope; SOLID governs responsibilities and dependencies; SLAP governs method abstraction levels; DRY governs shared knowledge and cohesive behaviour; KISS selects simplicity within those constraints. MUST denotes a requirement; MUST NOT a prohibition; SHOULD a default with justified exceptions; MAY an optional technique. Choosing how to comply does not make a principle optional. Use this conceptual decision order, not a workflow or approval gate: determine established requirements and authorised scope using YAGNI; preserve correctness, safety, security and architectural guarantees; establish responsibilities and dependencies using SOLID; structure methods and shared knowledge using SLAP and DRY; then use KISS to select the simplest compliant implementation. All principles remain applicable throughout.
2. KISS MUST NOT override the other principles or guarantees. Assess the complete implementation by responsibility ownership, visible stages and decisions, encapsulation, dependency direction, independent change, duplication, purpose of mechanisms, and understandable correctness and failures. Method, class, file, interface, line or call-depth counts alone are not evidence of simplicity. Among compliant solutions, select fewer mechanisms, dependencies and responsibilities.
3. YAGNI MUST NOT permit speculative features, business rules, configuration, operational mechanisms, alternatives or infrastructure. It MUST NOT reject an abstraction serving a present engineering purpose: designing for change is distinct from implementing hypothetical functionality. A single caller, consumer or implementation MUST NOT alone disqualify an abstraction.
4. SOLID: methods, classes and modules MUST have cohesive responsibilities, separating materially different change drivers at an appropriate boundary. Designs MUST isolate changes from unrelated responsibilities and support established variation without unnecessary modifications; substitutes MUST preserve behavioural contracts and invariants; consumers MUST NOT depend on unneeded capabilities; and dependencies MUST preserve established boundaries without coupling high-level policy to inappropriate low-level details. Project size, fewer files or lines, one implementation or passing tests MUST NOT excuse a violation. See [SOLID](references/solid.md).
5. An abstraction MUST have an identifiable engineering purpose, such as a cohesive responsibility, separation of abstraction levels, encapsulation, boundary protection, dependency direction, change isolation, shared knowledge, behavioural contract, or required verification or substitution not reasonably achieved through existing boundaries. A name on a pure forwarder or hypothetical future use alone MUST NOT justify one. See [abstraction decisions](references/abstraction-decisions.md). Resolve tensions using the simplest compliant solution: MUST NOT use SLAP to justify fragmentation, OCP speculative extensibility, DRY unrelated coupling, or DIP an interface for every class.
6. During implementation and existing review, MUST assess the complete result and resolve material violations introduced or exposed within authorised scope. An unavoidable departure MUST have a concrete, defensible justification; convenience, effort and passing checks are insufficient. MUST NOT consider an implementation complete with an unresolved material violation unless a justified exception has been established. Do not rewrite unrelated code or add a review phase.

# Reference Material

## Required abstraction calibration

For any task that designs, implements, refactors or reviews method structure, orchestration, responsibility allocation or shared behaviour, MUST read both [meaningful abstraction](references/examples/meaningful-abstraction.md) and [unnecessary abstraction](references/examples/unnecessary-abstraction.md) before deciding on the structure or its compliance. A complete-class, method or operation refactoring or engineering-principle assessment always triggers this requirement. MUST also apply Clean Code and its required worked-example calibration for these tasks.

Use the current example contents; reuse them when already loaded in the implementing or reviewing agent's current context. Do not make loading conditional on perceived difficulty, uncertainty or the expected size of a change. If a required example is unavailable, disclose the limitation and apply the primary rules. The examples calibrate responsibility and abstraction decisions; they do not prescribe a call graph, extraction count or implementation pattern.

For tasks unrelated to structural design, select relevant references only. Do not load the entire catalogue or introduce a separate workflow stage.

| If you need to... | Read |
| --- | --- |
| Decide what belongs together | [Class design](references/design.md) |
| Decide whether to extract a helper, interface or service | [Abstraction decisions](references/abstraction-decisions.md) |
| Design, refactor or review structural responsibilities (required calibration) | [Meaningful abstraction](references/examples/meaningful-abstraction.md) and [unnecessary abstraction](references/examples/unnecessary-abstraction.md); [design decisions](references/examples/design-decisions.md) for additional context |
| Apply a structural change safely | [Refactoring decisions](references/refactoring-decisions.md) and [verification](references/verification.md) |
| Improve a design as you work | [Successive refinement](references/emergent-design.md) |
| Understand a specific design principle | [SOLID](references/solid.md) or [preventative design](references/preventative-design.md) |
| Assess whether a superseded mechanism can be removed | [Dead code](references/smells/dispensables.md#dead-code) |
| Diagnose a specific smell | The matching file under `references/smells/` or [additional diagnostics](references/additional-diagnostics.md) |
| Apply a particular refactoring | The matching file under `references/techniques/` |

Follow the repository's approved architecture. This skill supplies design knowledge, not a separate planning process, permission to change architecture or a required review stage.
