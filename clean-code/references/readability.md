# Readability: naming, functions, comments, formatting

## Names that communicate rather than decorate

- Name the actual thing or action, using terms the project already uses. Distinguish `messageId`, `claimId` and `correlationId` when `id` would be unclear.
- Name what the caller can observe: `Get` should not save or publish data; `Calculate` should not perform I/O. Name a failure-returning operation so the caller understands what failure means.
- Avoid vague names (`data`, `thing`, `manager`, `utils`), misleading synonyms and unexplained numbers. Avoid names that unnecessarily repeat their surrounding context or encode a collection's current type.
- Prefer positive, accurate conditions such as `CanRetry`. Do not hide a costly query behind a cheap-looking property. Follow the project's language conventions.
- Names MUST NOT unnecessarily repeat context established by their cohesive method, class or assignment. Prefer the shortest intention-revealing name that is unambiguous at its uses. Keep necessary distinctions (`sourceId` and `targetId`), and never name a change flag as though it were the changed object. Simplify the scope before lengthening the name.

## Local scope and implementation state

- Local variables MUST have the narrowest meaningful scope and lifetime consistent with their owner, evaluation order, correctness and resource lifetime. Declare values close to their first meaningful use; do not move evaluations or shorten disposal scopes merely for appearance.
- Multiple families of qualified locals, mutable flags, intermediate snapshots and temporary calculations are signals to investigate mixed responsibilities or inconsistent abstraction levels, not defects by count or name alone. Correct demonstrated responsibility problems before renaming their variables.
- Subordinate operations MUST own their internal bookkeeping. Expose only outcomes the caller needs to make its decisions, using existing types, direct values or cohesive results as appropriate. Do not add a type, tuple, parameter object or helper solely to reduce variable counts. Retain needed flags and snapshots within their owning operation, or where they genuinely span the caller's responsibilities. Preserve effects, error precedence, cancellation, transaction and synchronisation boundaries.
- See the [scope and naming example](examples/reading-flow.md#contextual-naming-and-subordinate-state) for the difference between correcting ownership and mechanically shortening names.

## Functions: Single Level of Abstraction Principle (SLAP)

A method's responsibility determines its abstraction level, not its length or accessibility. Orchestration expresses the meaningful stages, decisions, effects and outcome of an operation. A cohesive subordinate operation implements one such stage; its mechanics are the details needed to fulfil that responsibility. A subordinate operation can itself coordinate distinct smaller operations.

- Identify the method that owns the primary sequence. It MUST make that sequence understandable directly, including relevant prerequisites, decisions, preparation, effects and outcomes. It need not be public.
- A distinct subordinate responsibility implemented at a lower level MUST be expressed as a named operation at its owning boundary. Examples include resolving a usable resource, interpreting a representation, constructing a nontrivial result, evaluating an eligibility rule or applying recovery. These are responsibility examples, not unconditional extraction rules. A short implementation or single caller is not a reason to reject a necessary abstraction.
- Keep straightforward expressions, direct decisions and assignments inline when they express the caller's responsibility. Do not extract every guard, invocation, return or property access. Keep significant mutations and I/O visible; do not conceal effects behind predicate names.
- MUST NOT move the primary sequence into a helper merely to leave a shorter wrapper. A separate orchestration layer needs a distinct responsibility, contract or execution boundary (for example batch coordination, a reusable transaction executor or a framework entry point). Do not flatten legitimate nested operations.
- Use clear return values, cohesive parameters and meaningful names. A parameter object must represent a real concept. Keep the outcome with its owner; do not return a boolean from a helper whose only successful result is unconditional true.

## Expression complexity and abstraction levels

A simple property projection belongs inline. A nested projection that filters, branches, builds objects and converts representations is a distinct transformation when embedded in higher-level query orchestration; encapsulate it at the appropriate boundary. A private function is enough unless the transformation has a larger, separate responsibility. See Clean Design's abstraction decisions.

## Abstraction and reading flow

1. Read the complete operation, including failure paths. Identify meaningful stages and their owners. Distinguish what the operation does from how an individual stage works.
2. Examine each stage for embedded subordinate mechanics. Encapsulate inconsistent levels, even if the block is small. After extraction, reassess the caller and every helper; do not stop after the first improvement.
3. Follow the resulting call hierarchy. Opening a helper to understand HOW a stage works is different from opening it merely to discover WHAT the primary operation does. Consolidate wrappers that only relocate the sequence; retain independently meaningful nested operations.
4. Preserve evaluation order, short-circuiting, effects, error precedence, cancellation, synchronisation, atomicity and resource lifetimes. Make correctness boundaries visible at their owner. Do not extract a boundary merely to shorten a method.
5. Compare the complete implementation and shared behaviour. Separate shared subordinate operations from independently owned policies. Select the simplest solution satisfying all principles and guarantees; do not use method, line, type or call-depth counts as proxies for simplicity.

A demonstrated responsibility or abstraction-level violation is source evidence of a structural defect. Identify the conflicting responsibilities and their effect on comprehension or ownership. No runtime failure, reuse count or measured maintenance cost is required. Differences between compliant structures remain discretionary.

## Worked examples

For structural implementation, refactoring and review, the primary skill requires this reference, [successive refinement](examples/successive-refinement.md), [reading flow](examples/reading-flow.md) and [error handling](examples/error-handling.md), together with Clean Design's meaningful-abstraction and unnecessary-abstraction examples. Load these before making or accepting structural decisions; perceived simplicity is not an exemption. For additional expression-specific guidance see [intention-revealing expressions](examples/intention-revealing-expressions.md). Examples calibrate judgement; do not copy their decomposition mechanically.

## Duplication

Shared knowledge and cohesive behaviour MUST have an appropriate authoritative representation and MUST NOT be unnecessarily duplicated. When distinct policies share the same cohesive subordinate behaviour, consolidate that behaviour at its appropriate owner while keeping the policies independent. Similar text may implement different policies or responsibilities; MUST NOT couple them merely to remove lines. Look for conflicting defaults, repeated decisions and parallel data that must stay in sync.

## Comments

Explain the reason, constraint, protocol, unit or surprising behaviour the code cannot communicate by itself. Improve unclear code rather than describing it in a comment. Remove stale and commented-out code. Document public guarantees, ordering and intentional optional values where needed. Give important TODOs context and ownership; do not call unfinished behaviour complete.

## Formatting and source organization

Follow repository formatting conventions and established file structure. Semantic whitespace MUST reveal meaningful stages: group statements forming one cohesive step, and separate distinct preparation, validation, decisions, construction, invocation, state changes, transformation and result production. Separate guard clauses from subsequent processing and significant effects from outcome production where they are distinct stages. Do not insert blank lines mechanically or compress independent stages to reduce line count. Apply language-specific multiline formatting rules (for C#, see Clean Csharp coding standards). Keep genuinely simple expressions compact. Automated formatting alone does not establish semantic readability.

Keep related code near its use when practical. Do not split a class to meet a line count or reformat unrelated code in a focused change.

## Review prompts

Inspect actual source during implementation and review. Can the caller's purpose and meaningful stages be understood without decoding subordinate details? Do the caller and each extracted method have appropriate, consistent levels of abstraction? Has a helper concealed independent stages or merely moved complexity? Is cohesive shared behaviour unnecessarily duplicated? Would extraction improve the complete implementation or add needless navigation? Inspect qualified variable families, unnecessary subordinate bookkeeping, local lifetimes, accurate names and semantic grouping. Consider effects, failures and guarantees as well as whitespace. Correct demonstrated naming, scope and formatting violations within the authorised implementation scope; do not start an unrelated refactoring or repeated review cycle for minor preferences.
