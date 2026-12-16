# Review standards

## Engineering findings

Behaviour, readability, design and architecture are distinct concerns. Compilation, passing tests and formatter compliance are necessary where required but do not establish implementation quality. For structural review, apply the primary skill's required readability reference and worked-example calibration before deciding compliance, even if the implementation agent has already done so. For Single Level of Abstraction Principle (SLAP) assessment, inspect the actual caller and extracted methods as a complete implementation: identify the primary orchestration owner, check consistent levels within each method, locate inline subordinate responsibilities, check whether wrappers merely relocate the sequence, and identify genuinely shared subordinate behaviour across independent policies. Consider relevant correctness boundaries and failure paths; use [readability](readability.md). Reduced method length, nesting or cyclomatic complexity alone does not establish a successful refactoring. Source can establish a real structural defect without a runtime failure. A preference, pattern name, size limit or unfamiliar technique is not proof of a defect.

## Naming, scope and semantic presentation

Inspect the complete authorised implementation for contextual names, local variable lifetimes, redundant qualifications, subordinate bookkeeping and meaningful whitespace. Trace distinct variable families to their responsibilities; a demonstrated ownership problem is structural, not a naming preference. Apply the mandatory rules in [readability](readability.md) and applicable language conventions. Correct demonstrated violations in implementation; report them in review at their actual impact. Mechanical naming and formatting violations are not automatically correctness defects. Do not require failure evidence for a demonstrated source-level violation, enforce arbitrary name or variable counts, or report a preference between compliant alternatives as a defect.

## Evidence and materiality

For a finding, give the exact source location, concrete evidence, applicable rule or contract, actual consequence, smallest useful remedy, severity and confidence. Explain blocking impact when assessing acceptance. Inspect relevant callers and contracts; consider accepted trade-offs and counter-evidence. For behavioural findings identify the trigger and promised outcome. For structural findings, identify the responsibility, abstraction-level mismatch, concealed sequence or duplicated authoritative behaviour and its concrete consequence. A demonstrated violation of a mandatory rule is a finding without measured maintenance cost or failed tests. Differences between compliant implementations may be optional improvements.

## Finding classification

- **Confirmed defect:** Evidence establishes a real departure from required behaviour, controlling rules or justified structural quality.
- **Uncertain risk:** A plausible concern needs a specific missing fact, test or measurement.
- **Optional improvement:** A useful change that does not correct a material defect.

Do not promote speculation or demote a real structural problem because the code currently works.

## Severity and confidence

- **P1:** Material correctness/reliability problem or serious architecture, design or maintenance problem.
- **P2:** Material readability, design, change-cost, architecture or robustness problem.
- **P3:** Minor issue with a documented violation or concrete consequence; omit preference-only noise.
- **High confidence:** Direct source evidence or reproduced result. **Medium:** Supported reasoning with an important assumption. **Low:** A plausible concern requiring further evidence.

Severity is impact; confidence is strength of evidence. Neither alone decides acceptance. These are engineering report classifications, not book-defined ratings.

## Acceptance and blocking findings

Compare the result to agreed requirements, approved decisions, applicable standards, affected contracts and the stated quality objective. Existing implementation and review MUST assess applicable SLAP, DRY, KISS, YAGNI and SOLID principles; material violations are findings, not stylistic suggestions. An implementation MUST NOT be considered complete with an unresolved material violation introduced or exposed within its authorised scope unless an unavoidable departure has a concrete, defensible justified exception. Convenience, effort and passing checks are insufficient. Compilation, tests, static analysis and formatting supplement judgement; they do not establish principled design. Missing evidence for a required guarantee blocks unconditional approval but is not automatically a proven defect. Do not block on unrelated historical issues, subjective preferences or optional improvements. Do not invent requirements or add review phases.

## Source-only reviews

Source can establish static or structural facts. State checks not performed and runtime guarantees that remain unverified. Runtime execution is not required to complete an expressly source-only review. Never imply executed equivalence. No edits. Use the caller's report format.

## Review guidance

Use [review gates](review-gates.md) and the [principles index](principles/index.md) only for a concrete concern or lookup; do not audit every heuristic. The active workflow owns review order, permissions, correction and approval. Report evidence, not a catalogue of rules.
