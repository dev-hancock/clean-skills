---
name: clean-code
description: 'Implementation quality and correctness guidance for readable, expressive, dependable code. Use for naming, functions, comments, errors, concurrency, reliability, tests, verification and evidence-based code review standards.'
argument-hint: 'implementation quality, testing or verification'
---

# Clean Code

Write behaviour a maintainer can trace from request to outcome. Apply these rules throughout the authorised change. Preserve contracts, repository standards and the design principles of YAGNI, SOLID and KISS.

## Instructions

- **SLAP.** Keep each method at one meaningful level of abstraction. The owner of a workflow shows its stages, decisions, important effects and outcome. Encapsulate distinct lower-level work even with one caller. Keep simple guards and expressions inline. Check extracted helpers too. Moving the entire body behind a new name rarely improves the caller.
- **DRY.** Give shared rules one authoritative home. Separate shared behaviour from the surrounding policies. Similar syntax alone does not justify coupling callers.
- **Names and scope.** Use the language of the caller. Remove repeated context where scope already supplies it. Retain distinctions such as requested versus observed and attempted versus completed. Keep locals close to use. Move subordinate bookkeeping to its owner. Group related lines and separate meaningful phases with whitespace.
- **Correctness.** Preserve evaluation order, failure semantics, cancellation, ownership, disposal and synchronisation. Keep transaction and resource boundaries visible. Preserve snapshots and distinctions required for correctness.
- **Evidence.** Verify claims at the boundary that establishes them. Distinguish acceptance, delivery, execution and completion when they differ. A timeout can leave the outcome unknown. For negative assertions, establish that the observation mechanism actually saw the relevant activity. A silent capture alone proves little.

Example of a readable orchestration is validate input, calculate the change, then commit it. Put detailed parsing in the validation step. Keep the commit and any decision to skip it visible. Avoid extracting a second method that simply repeats the same sequence.

## Verification and review

When historical feedback is relevant, distinguish explicit corrections from tentative suggestions and infer no rule from silence. See [review standards](references/review-standards.md).

Start with a focused check for the changed behaviour and its most consequential failure. Expand with dependency impact or new evidence. Reuse valid results. Re-run affected checks after fixes. Distinguish executed, inferred, failed and unverified outcomes. State what remains uncertain.

For review, trace the affected caller and helpers together. Report demonstrated defects with location, impact and evidence. Distinguish mandatory structural violations from personal preferences. During implementation, resolve material in-scope issues or explain the specific constraint preventing resolution. Passing tests alone cannot justify an unresolved violation. Do not turn a review into unrelated edits or an additional approval cycle.

## Reference material

Choose the reference that answers the live question. For substantial orchestration changes use readability and the closest worked example. For a mechanical change apply the rules above directly. Reuse current guidance already loaded. Examples illustrate decisions and never dictate an extraction count.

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
| Design, refactor or review method structure | [Successive refinement](references/examples/successive-refinement.md), [reading flow](references/examples/reading-flow.md), [error handling](references/examples/error-handling.md) |
| Investigate a specific heuristic or smell | [Principles index](references/principles/index.md) or [diagnostics](references/refactoring-smells.md) |
