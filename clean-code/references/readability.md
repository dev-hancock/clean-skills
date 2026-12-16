# Readability: naming, functions, comments, formatting

## Names that communicate rather than decorate

- Name the actual thing or action, using terms the project already uses. Distinguish `messageId`, `claimId` and `correlationId` when `id` would be unclear.
- Name what the caller can observe: `Get` should not save or publish data; `Calculate` should not perform I/O. Name a failure-returning operation so the caller understands what failure means.
- Avoid vague names (`data`, `thing`, `manager`, `utils`), misleading synonyms and unexplained numbers. Avoid names that unnecessarily repeat their surrounding context or encode a collection's current type.
- Prefer positive, accurate conditions such as `CanRetry`. Do not hide a costly query behind a cheap-looking property. Follow the project's language conventions.

## Functions: Single Level of Abstraction Principle (SLAP)

- Every method, including an extracted helper, MUST have a consistent, appropriate level of abstraction. High-level methods MUST communicate meaningful stages, decisions and effects without unnecessary subordinate mechanics; guarantees MUST remain understandable where they matter. Extraction is a technique, not a mandate for every expression or a substitute for assessing the complete result.
- Consider extracting a cohesive, independently understandable operation when it clarifies the caller: a meaningful compound predicate, parsing or validation, object construction, transformation, repeated collection processing, filtering or selection, a callback with multiple responsibilities, or a distinct configuration stage. Keep important decisions and effects visible; do not hide unexpected side effects behind predicate names.
- Prefer clear return values, cohesive parameters and early exits where they simplify the logic. A parameter object must represent a real concept, not hide an awkward signature.
- Make significant mutations and I/O explicit. Use named choices for distinct operations; do not ban an obvious flag such as `includeArchived`. Handle all required cases and give meaningful units and limits names when confusion could cause a bug.

## Expression complexity and abstraction levels

A simple property projection belongs inline. A nested projection that filters, branches, builds objects and converts representations may deserve a named function. A query handler should make retrieval and transformation visible. A private function is enough unless the transformation has a larger, separate responsibility. See Clean Design's abstraction decisions for that case.

## Abstraction and reading flow

1. Read the complete operation, including failure paths. Keep relevant prerequisites, decisions, preparation, effects and outcomes visible as meaningful stages; subordinate mechanics should not obscure them. Simple, meaningful conditions can remain inline.
2. After an extraction, reassess the caller and each extracted method for an appropriate, consistent level of abstraction. Examine helpers for mixed levels, concealed independent stages and clearer ways to express their internal operations. Different methods may operate at different levels; transitions should be meaningful. Resolve material deficiencies within the authorised scope rather than merely relocating complexity or stopping at the first improvement.
3. A private helper with one caller can be valuable. Opening a helper to see HOW something works is different from having to open it to understand WHAT happens. Do not hide several independently meaningful stages in a broad helper merely to shorten its caller.
4. Keep important policy, evaluation order, short-circuiting, side effects, locks, exceptions, cancellation, atomicity and resource ownership/lifetimes visible where the caller needs them. Preserve behaviour and these guarantees unless a change is authorised.
5. Compare the complete result, including helpers and shared behaviour: identify visible stages, responsibility ownership, encapsulation, dependency boundaries, independent change, duplication and understandable failures. Meaningful extraction MUST NOT be rejected solely for extra methods, lines or call depth; avoid trivial forwarding and mechanical extraction. Among solutions satisfying all principles and guarantees, select fewer mechanisms, dependencies and responsibilities.

A structural defect can be real without a failed runtime test. Establish its actual maintenance or comprehension cost; do not invent defects from style preferences.

## Worked examples

Use [successive refinement](../examples/successive-refinement.md) for non-trivial comparisons. For specific questions see [reading flow](../examples/reading-flow.md), [intention-revealing expressions](../examples/intention-revealing-expressions.md) and [error handling](../examples/error-handling.md). Clean Design's meaningful-abstraction example compares extraction and retention. Examples calibrate judgement; do not copy their decomposition mechanically.

## Duplication

Shared knowledge and cohesive behaviour MUST have an appropriate authoritative representation and MUST NOT be unnecessarily duplicated. A shared local implementation MAY express a common subordinate responsibility when it preserves semantics and clarifies callers. Similar text may implement different policies or responsibilities; MUST NOT couple them merely to remove lines. Look for conflicting defaults, repeated decisions and parallel data that must stay in sync.

## Comments

Explain the reason, constraint, protocol, unit or surprising behaviour the code cannot communicate by itself. Improve unclear code rather than describing it in a comment. Remove stale and commented-out code. Document public guarantees, ordering and intentional optional values where needed. Give important TODOs context and ownership; do not call unfinished behaviour complete.

## Formatting and source organization

Follow repository formatting conventions and established file structure. Use whitespace to reveal meaningful stages, such as preparation, validation, construction, invocation, state changes, transformation and result production; do not insert blank lines mechanically. For multiline declarations, invocations and construction, prefer one parameter, argument or property per line where the language and repository conventions permit. Keep genuinely simple expressions compact. Automated formatting alone does not establish semantic readability.

Keep related code near its use when practical. Do not split a class to meet a line count or reformat unrelated code in a focused change.

## Review prompts

Inspect actual source during implementation and review. Can the caller's purpose and meaningful stages be understood without decoding subordinate details? Do the caller and each extracted method have appropriate, consistent levels of abstraction? Has a helper concealed independent stages or merely moved complexity? Is cohesive shared behaviour unnecessarily duplicated? Would extraction improve the complete implementation or add needless navigation? Consider effects, failures and guarantees as well as whitespace. Correct material readability problems within the authorised implementation scope; do not start an unrelated refactoring or repeated review cycle for minor preferences.
