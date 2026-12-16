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
3. Each method, including extracted helpers, MUST operate at a consistent, appropriate abstraction level. Orchestration MUST make meaningful stages, decisions and effects understandable without unnecessary mechanics; correctness boundaries MUST remain clear. Assess the complete operation and MUST NOT merely relocate complexity. Extraction MAY clarify intent but is not mandatory for each expression; a private helper does not require multiple callers. MUST NOT reject meaningful extraction solely for additional methods, lines or call depth. See [readability](references/readability.md).
4. Shared knowledge and cohesive behaviour MUST have an appropriate authoritative representation and MUST NOT be unnecessarily duplicated. MUST NOT couple coincidentally similar code with different meanings or owners. Assess simplicity across the complete implementation, not by line count.
5. MUST preserve required results, errors, evaluation order, state changes, cancellation, resource lifetime and synchronization. Use established conventions and capabilities; MUST NOT invent a framework or force a pattern merely to satisfy a principle.
6. During implementation and existing review, MUST assess the resulting methods, classes and boundaries and resolve material violations introduced or exposed within authorised scope. An unavoidable departure MUST have a concrete, defensible justification; convenience, effort and passing checks are insufficient. An implementation with an unresolved material violation MUST NOT be considered complete unless a justified exception has been established. Do not expand into an unrelated codebase audit. See [review standards](references/review-standards.md).

# Reference Material

Read only the reference that answers your current question. Open examples when a comparison is useful; do not copy their decomposition mechanically.

| If you need to... | Read |
| --- | --- |
| Make code easier to follow | [Readability](references/readability.md) |
| Handle failure or recovery | [Reliability](references/reliability.md) |
| Reason about shared state or concurrent work | [Concurrency](references/concurrency.md) |
| Design meaningful tests | [Testing](references/testing.md) |
| Judge whether a test actually proves the required behaviour | [Behavioural assessment](references/behavioural-assessment.md) and [test adequacy example](references/examples/test-adequacy.md) |
| Decide whether required behaviour is established | [Evidence and acceptance](references/evidence-and-acceptance.md) and [acceptance evidence example](references/examples/acceptance-evidence.md) |
| Establish evidence before making a claim | [Verification](references/verification.md) |
| Judge the impact of a code finding | [Review standards](references/review-standards.md) |
| Compare complete versions of a difficult operation | [Successive refinement](references/examples/successive-refinement.md) |
| Investigate a specific heuristic or smell | [Principles index](references/principles/index.md) or [diagnostics](references/refactoring-smells.md) |

For responsibility and abstraction decisions, consult Clean Design when relevant. This skill supplies knowledge, not workflow stages, permission or approval. Any additional specialist guidance is selected by the caller or active workflow.
