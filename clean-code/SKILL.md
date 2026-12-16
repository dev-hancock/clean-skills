---
name: clean-code
description: 'Implementation quality and correctness guidance for readable, expressive, dependable code. Use for naming, functions, comments, errors, concurrency, reliability, tests, verification and evidence-based code review standards.'
argument-hint: 'implementation quality, testing or verification'
---

# Clean Code

Write code that another developer can understand, change and verify without guessing what it does.

# Core Mandates

1. **Correctness First:** Follow the agreed behaviour and repository rules. Do not change a contract to make the code easier to write.
2. **Make Intent Obvious:** Give names to meaningful decisions and operations. Make important effects and failures visible.
3. **Keep It Simple:** Keep straightforward code inline when consistent with its method's abstraction level and other mandatory principles. Do not add a layer, interface or service merely to make code shorter.
4. **Prove the Behaviour:** Check the promised outcomes, including failure. Never claim that an unperformed check passed.

# Instructions

1. Read the affected code and the contracts it must satisfy. Identify what must change and what must stay the same.
2. SLAP and DRY are mandatory from analysis through implementation and review, alongside Clean Design's KISS, YAGNI and SOLID. MUST denotes a requirement; MUST NOT a prohibition; SHOULD a default with justified exceptions; MAY an optional technique. Choice of technique does not make a principle optional.
3. **SLAP:** Each method MUST operate at a consistent abstraction level appropriate to its responsibility. The method owning an operation's orchestration MUST expose its meaningful sequence, decisions, effects and outcome. A distinct subordinate responsibility implemented at a lower level MUST be encapsulated as a meaningful operation, even with one caller. MUST NOT merely relocate primary orchestration into another method without a distinct responsibility, contract or execution boundary. Keep simple expressions and correctness boundaries visible at their appropriate ownership level. Reassess the entire operation, including helpers; neither method size nor call depth establishes compliance. See [readability](references/readability.md) and [successive refinement](references/examples/successive-refinement.md).
4. Shared knowledge and cohesive behaviour MUST have an appropriate authoritative representation and MUST NOT be unnecessarily duplicated. Separate genuinely shared subordinate behaviour from independently owned surrounding policies. MUST NOT couple coincidentally similar code with different meanings or owners. Assess simplicity across the complete implementation, not by line count.
5. MUST preserve required results, errors, evaluation order, state changes, cancellation, resource lifetime and synchronization. Use established conventions and capabilities; MUST NOT invent a framework or force a pattern merely to satisfy a principle.
6. **Naming, scope and semantic readability:** Names MUST express their meaning without redundant contextual qualifiers. Simplify the scope before lengthening the name; investigate families of qualified locals, mutable flags and snapshots as evidence of mixed responsibilities. Local variables MUST have the narrowest meaningful scope and lifetime; subordinate operations MUST own their internal bookkeeping and expose appropriate outcomes. Retain necessary distinctions, snapshots and resource lifetimes. Whitespace MUST group cohesive steps and separate meaningful stages, guards, effects and outcomes without mechanically separating every statement. Apply these requirements throughout authorised scope, not just changed lines. See [readability](references/readability.md).
7. During implementation and existing review, MUST assess the resulting methods, classes and boundaries and resolve material violations introduced or exposed within authorised scope. An unavoidable departure MUST have a concrete, defensible justification; convenience, effort and passing checks are insufficient. An implementation with an unresolved material violation MUST NOT be considered complete unless a justified exception has been established. Do not expand into an unrelated codebase audit. See [review standards](references/review-standards.md).

# Reference Material

## Required abstraction calibration

For any task that designs, implements, refactors or reviews method structure, orchestration, responsibility allocation or shared behaviour, MUST read the following worked examples before deciding on the structure or its compliance. A request to refactor or assess a complete class, method or operation against engineering principles always triggers this requirement, regardless of its size or apparent simplicity.

- [Successive refinement](references/examples/successive-refinement.md)
- [Reading flow](references/examples/reading-flow.md)
- [Error handling](references/examples/error-handling.md)

MUST also read [readability](references/readability.md), apply Clean Design and read its mandatory meaningful-abstraction and unnecessary-abstraction examples. For C# structural tasks, apply Clean C# and its required coding-standards reference. Use the actual current example contents, not just their titles, summaries or remembered guidance. This applies to each implementing or reviewing agent; reuse the current example contents already loaded in that agent's context. Do not skip calibration because the responsibility boundary seems obvious, a change is small, or tests pass. If a required example is unavailable, disclose the limitation and apply the primary rules; do not claim that it was read.

Use the examples to calibrate judgement, not as implementation templates. Before implementation and when assessing the result, identify the primary orchestration owner, any lower-level responsibilities embedded in it, cohesive shared behaviour, and any forwarding layers without independent purpose. Assess local naming, variable scope, subordinate bookkeeping and semantic grouping across the complete result. Apply the same assessment to subordinate methods. Correct demonstrated violations within authorised scope; preserve already compliant code and established contracts. This is part of normal engineering work, not a new workflow stage, approval gate or required report.

For tasks that do not concern structural design (such as an isolated typo or literal correction), the calibration set is not required. Select additional references by relevance rather than loading the whole catalogue.

| If you need to... | Read |
| --- | --- |
| Make code easier to follow (required for structural work) | [Readability](references/readability.md) |
| Handle failure or recovery | [Reliability](references/reliability.md) |
| Reason about shared state or concurrent work | [Concurrency](references/concurrency.md) |
| Design meaningful tests | [Testing](references/testing.md) |
| Judge whether a test actually proves the required behaviour | [Behavioural assessment](references/behavioural-assessment.md) and [test adequacy example](references/examples/test-adequacy.md) |
| Decide whether required behaviour is established | [Evidence and acceptance](references/evidence-and-acceptance.md) and [acceptance evidence example](references/examples/acceptance-evidence.md) |
| Establish evidence before making a claim | [Verification](references/verification.md) |
| Judge the impact of a code finding | [Review standards](references/review-standards.md) |
| Design, refactor or review method structure (required calibration) | [Successive refinement](references/examples/successive-refinement.md), [reading flow](references/examples/reading-flow.md), [error handling](references/examples/error-handling.md) |
| Investigate a specific heuristic or smell | [Principles index](references/principles/index.md) or [diagnostics](references/refactoring-smells.md) |

For structural design and abstraction decisions, apply Clean Design, including its required calibration above. For other tasks, consult it when relevant. This skill supplies knowledge, not workflow stages, permission or approval. Any additional specialist guidance is selected by the caller or active workflow.
