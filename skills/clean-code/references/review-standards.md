# Review standards

## Engineering findings

Behavioural correctness, implementation quality, design quality and architectural compliance are independent engineering concerns.

A passing build and test suite provide verification evidence. They do not establish that an implementation is readable, cohesive, maintainable or appropriately designed.

A structural defect can be confirmed through source inspection without a failing test, runtime incident or measured performance regression.

Concrete engineering consequences include:

- Obscured intent and mixed abstraction levels.
- Excessive nesting and unnecessarily difficult control flow.
- Fragmented or misplaced responsibilities.
- Duplicated knowledge and business policy.
- Unclear state, dependency or resource ownership.
- Excessive coupling and unnecessary indirection.
- Unjustified implementation or operational complexity.
- Difficult modification, reasoning or verification.
- Incorrect architectural boundaries.

Establish materiality through the actual implementation, responsibilities, consumers, requirements and maintenance burden.

Do not require a hypothetical future failure to have already occurred.

Do not classify material structural defects as optional improvements merely because observable behaviour is currently correct.

Equally, do not treat subjective preferences, arbitrary size thresholds or the presence of a particular implementation technique as evidence of a defect.

## Evidence and materiality

A finding requires:

- Precise source location.
- Concrete evidence.
- Applicable engineering principle or repository rule.
- Material engineering consequence.
- Proportionate remedy.
- Severity and confidence.
- Blocking status when assessing implementation approval.

For behavioural findings, establish the affected behaviour, triggering conditions and relevant guarantees.

For structural findings, establish the problematic organisation, responsibility, abstraction or interaction and explain its actual comprehension, ownership or maintenance consequence.

Inspect relevant consumers, contracts and surrounding implementation where necessary.

Account for accepted trade-offs, documented exceptions and counter-evidence.

A principle or smell identifies something to investigate; it does not independently prove a defect.

Recommend the smallest cohesive correction that addresses the underlying problem. Do not prescribe arbitrary decomposition, additional abstractions or unrelated refactoring.

## Finding classification

- **Confirmed defect:** Source inspection or executed verification establishes a concrete departure from required behaviour, applicable engineering standards or justified structural quality.
- **Uncertain risk:** Available evidence identifies a plausible concern, but material assumptions or consequences require further validation.
- **Optional improvement:** A justified improvement opportunity that does not constitute a material defect.

Do not promote a speculative concern into a confirmed defect.

Do not demote a confirmed structural defect into an optional improvement solely because the implementation currently behaves correctly.

## Severity and confidence

- **P1:** Material correctness or reliability defect, or serious architectural, design or maintainability defect. State release-blocking impact explicitly when applicable.
- **P2:** Material readability, design, change-cost, architectural or robustness concern.
- **P3:** Minor issue or consistency point supported by a documented standard violation or concrete consequence; omit unsupported preference-only noise.

- **High confidence:** Directly verified in the code or reproduced, with the evidence stated.
- **Medium confidence:** Reasoned from inspected code but an important assumption remains unverified.
- **Low confidence:** Plausible concern needing further source inspection, a test, benchmark, measurement or runtime confirmation; make that condition explicit.

These are report classifications, not a severity system attributed to the book.

Severity describes the engineering impact of a finding. Confidence describes the strength of supporting evidence.

Neither automatically determines whether the finding blocks acceptance.

## Acceptance and blocking findings

When reviewing an implementation for acceptance, assess findings against:

- Authorised requirements and acceptance criteria.
- Approved architectural and technical decisions.
- Applicable engineering standards.
- Materially affected contracts and guarantees.
- The explicitly requested quality objective.

A finding blocks acceptance when it establishes that the implementation does not sufficiently satisfy these conditions.

Material structural defects can block acceptance independently of runtime correctness.

For example, an implementation that preserves behaviour but fails to resolve material responsibility or readability problems does not satisfy an explicitly authorised structural refactoring objective.

Applicable engineering standards remain part of implementation quality even when individual standards are not repeated in every acceptance criterion.

Do not withhold approval for unrelated historical defects, speculative risks, subjective preferences or optional improvements.

Do not invent new product requirements to eliminate an inferred risk.

Missing evidence for a required guarantee prevents unconditional approval. Distinguish missing verification from a confirmed implementation defect.

## Source-only reviews

A source-only review can establish implementation, design and architectural defects without running builds or tests.

Disclose checks not performed and guarantees that remain unverified.

The absence of runtime verification is not itself a blocker to completing an explicitly requested source-only review.

Do not claim that source inspection establishes runtime guarantees requiring executable evidence.

For a focused review without formal workflow, report relevant findings concisely in chat and disclose scope and checks not run.

Review is read-only. Do not require a report file.

## Review guidance

For independent review, use the active role’s explicit reading list. The [review gates](review-gates.md) provide additional diagnostic detail when a concrete concern warrants it; they are not an extra mandatory pass.

Use the [principles catalogue](principles/index.md) for applicable heuristic meanings, exclusions and evidence requirements. Open the known family directly; use the index only for lookup.

The active role’s contract owns scope, permissions and assessment order. The [review playbook](../../clean-workflow/commands/review.md) is available for explicit workflow requests; no additional procedure or report template is required for an ordinary local review.

The active delivery process owns approval, correction and reassessment coordination.