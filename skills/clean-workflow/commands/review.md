# `/clean-workflow review` — inspect and report, never modify

Use `/clean-workflow review [changeset | solution | repo | class | method] [target]`, or provide a named file/symbol in natural language. Slash syntax depends on the host UI.

## Scope selectors

| Selector | Target and coverage |
| --- | --- |
| `changeset [range]` | Review the specified commit range, PR diff or supplied patch. Without a range, inspect staged and unstaged working-tree changes and relevant untracked source, recording the baseline. Ask if the intended range/base is ambiguous; do not assume a branch comparison. |
| `solution [path]` | Enumerate projects in the named solution/workspace and review their relevant source, tests and composition. Use the sole identifiable solution if no path is supplied; ask when several are plausible. |
| `repo [path]` | Enumerate the requested repository's source, tests, configuration and supporting material. Exclude generated, vendored and build output unless requested or necessary; disclose exclusions. |
| `class <symbol>` | Review the class and necessary callers, dependencies, contracts and tests. Disambiguate duplicate names. |
| `method <symbol>` | Review the method and necessary caller/contract/test context. Identify its containing type/module and disambiguate overloads where needed. |
| Named file, directory, project, layer or symbol | Review the explicitly requested scope and its materially relevant dependencies, consumers and contracts. |
| No selector | Resolve attached/editor context or clearly implied current changes. Ask if no target can be identified. |

An explicit broad review authorises assessment of the declared scope. Do not substitute a changeset or sample without saying so.

Maintain an inventory of inspected, partially inspected and uninspected areas. A search hit or directory listing is not a full read. Clearly label incomplete coverage.

Whole-scope review does not authorise whole-scope edits.

## Review mode

Distinguish the requested purpose:

- General engineering review: assess implementation quality, design, architecture, behavioural correctness and verification across the requested scope.
- Focused review: assess the explicitly requested engineering concern and its materially affected guarantees.
- Implementation approval: independently assess the delivered changeset against approved requirements, acceptance criteria, design, applicable engineering standards and verification evidence.
- Reassessment: verify corrections, changed code and materially affected guarantees without repeating previously valid checks.

Implementation approval is an independent engineering quality gate, equivalent to pull request approval.

Formal delivery follows the active agent's approved lifecycle. Do not introduce a second review, approval or work-item procedure.

## Permission boundary

- **Read-only by contract.** Inspect files, code navigation, diffs, metadata and existing test results. Do not edit source, tests or configuration, run automatic fixes/formatters, stage/commit changes or install packages.
- Return the report in chat by default. Write a report file only when explicitly requested; that permission covers the report, not reviewed code. Do not overwrite an existing report without permission.
- If a command could write files/caches, change dependencies, run migrations or mutate external state, do not run it unless the user explicitly authorises verification and accepts those effects.
- Use applicable language guidance to identify suitable verification. Report checks that were not run.
- Existing uncommitted changes are user-owned; never reset or rewrite them.

## Engineering foundation

Behavioural correctness, implementation quality, design quality and architectural compliance are independent review responsibilities.

A passing build and test suite do not establish that an implementation is well designed or maintainable.

For a general engineering review or implementation approval, use the following foundation:

- [Clean Code review gates](../../clean-code/references/review-gates.md)
- [Review standards](../../clean-code/references/review-standards.md)
- [Readability](../../clean-code/references/readability.md)
- [Design principles](../../clean-design/references/design.md)
- [Abstraction decisions](../../clean-design/references/abstraction-decisions.md)

Load these references unless their relevant content is already available in the active context.

Select applicable [architectural guidance](../../clean-architecture/SKILL.md) and installed language skills according to the reviewed source and its boundaries.

For a focused review, select the relevant subset instead of loading the entire foundation.

Consult additional principle, smell, reliability, concurrency and testing references when needed. Do not load every catalogue or perform an exhaustive heuristic audit by default.

Do not require a suspected defect before applying foundational engineering guidance. The guidance is used to discover defects as well as evaluate them.

## Procedure

### 1. Resolve and inventory scope

Apply the requested selector and review mode.

Record revision/base and local changes where available. For broad scope, enumerate relevant areas and track actual inspection coverage.

For implementation approval, establish the authorised outcome, applicable acceptance criteria, approved design and materially affected contracts.

For standalone reviews, do not require a formal specification, work item or acceptance criteria.

### 2. Discover relevant context

Follow applicable repository instructions and engineering standards.

Use [source inspection](../../clean-code/references/verification.md#source-inspection) to investigate actual implementation, consumers, dependencies, contracts and tests.

Reuse reliable findings without reducing declared coverage.

For changesets, focus on introduced or regressed issues and materially affected existing behaviour. Label unrelated pre-existing issues separately.

Consult delivery history only when necessary to understand an authoritative requirement, accepted decision or implementation constraint. Do not investigate work-item history merely because it exists.

### 3. Assess engineering quality

Apply the [engineering review gates](../../clean-code/references/review-gates.md) actively to the requested scope.

Assess applicable:

- Requirements and acceptance criteria.
- Responsibility allocation and cohesion.
- Readability and single level of abstraction.
- Intention-revealing orchestration and control flow.
- Architectural boundaries and policy ownership.
- Justification of abstractions, dependencies and defensive mechanisms.
- Duplication of knowledge and existing capabilities.
- State, dependency and resource ownership.
- Behavioural correctness, failure handling and recovery.
- Concurrency, cancellation and lifecycle guarantees.
- Test quality and verification evidence.

Inspect the structure of the implementation, not merely whether its individual operations are correct.

For substantial orchestration functions, examine whether the main execution path communicates meaningful operations or exposes excessive implementation detail.

For types with multiple responsibilities, investigate their independent reasons to change and the ownership of their policies, state and effects.

Determine whether complexity is justified by actual requirements and guarantees.

Identify technical debt, inconsistency, design drift, hidden complexity and probable defects. This is not stylistic rule policing.

Prioritise findings by material engineering impact, not by whether they are behavioural or structural.

### 4. Validate candidate findings

Check applicability, exclusions, actual consumers, documented semantics, accepted trade-offs and counter-evidence.

Principles are evidence aids, not automatic defects.

A structural defect can be established through source inspection. It does not require a failing test, runtime incident or measured performance regression.

Establish materiality through concrete consequences such as obscured intent, duplicated policy, unclear ownership, excessive coupling, difficult modification or unnecessary verification complexity.

Report preference-based observations only for a documented project-standard violation or concrete engineering impact.

Do not turn a type count, method length, heuristic identifier or suspected performance issue into a verified defect.

Consult specific entries in the [review principles catalogue](../../clean-code/references/principles/index.md) when they support a candidate finding. Open the known family directly; use the index only for lookup.

Reject unsupported claims and record meaningful rejected candidates where they clarify the review.

### 5. Classify and recommend

Use the authoritative [review standards](../../clean-code/references/review-standards.md).

Distinguish:

- Confirmed engineering defects.
- Uncertain risks requiring further evidence.
- Optional improvements.

Assign severity and confidence separately.

For implementation approval, determine whether each finding blocks the authorised outcome. Material design or maintainability defects may block approval even when observable behaviour is correct.

Recommend the smallest cohesive correction that addresses the underlying problem.

Identify approval needed for material product, architectural, public API or schema changes.

Do not introduce new requirements to eliminate speculative risks.

Never apply a remedy in review mode.

### 6. Render the report

Use the [review report template](../templates/review-report.md) for general and structured reviews.

Preserve accurate metadata, finding counts, evidence, applicable assessment dimensions and coverage disclosures.

Keep focused reviews concise. Do not perform additional investigations solely to populate an inapplicable report section.

For implementation approval, include the independent verdict required by the active delivery process.

Do not reuse example facts or claim broader inspection than performed.

## Severity and confidence

Apply the authoritative [review classifications](../../clean-code/references/review-standards.md#severity-and-confidence).

Severity describes engineering impact. Confidence describes the strength of evidence. Blocking status describes whether a finding prevents the authorised outcome from being accepted.

These are separate decisions.

## Implementation verdict

For implementation approval, return:

- `Pass`: approved requirements, applicable acceptance criteria, engineering standards and required verification are satisfied.
- `Changes required`: confirmed material defects prevent acceptance.
- `Blocked`: missing required evidence, unresolved authority or another material impediment prevents a reliable verdict.

Passing tests do not compensate for material implementation, design or architectural defects.

Do not withhold approval solely for unrelated defects, subjective preferences, speculative risks or optional improvements.

When corrections are returned for reassessment, verify the original findings, changed implementation and materially affected guarantees. Reuse valid evidence and previously passed checks.

Return `Changes required` again if material blocking defects remain.

Do not introduce new requirements or reopen unaffected scopes without concrete justification.

For standalone reviews, report prioritised findings or `No material findings`, with actual coverage and verification limitations.

The absence of runtime verification does not block completion of an explicitly requested source-only review.

## Response contract

Group findings into production, test, supporting-material and cross-cutting design sections as applicable. Sort highest severity first within each section.

Assign stable `CC-01` IDs in report order and preserve existing IDs on re-review. Count each finding once even if it spans areas.

Retain every finding's:

- Applicable principle or repository rule.
- File and line evidence.
- Concrete engineering consequence.
- Proportionate remedy.
- Severity and confidence.
- Classification as confirmed defect, uncertain risk or optional improvement.
- Blocking status, where implementation approval applies.

Provide precise source locations where available. If exact line evidence cannot be established, identify the symbol and disclose the limitation.

Cite only applicable principle codes/concepts with a short topic, or exact repository rules with their source. Leave full definitions in the catalogue.

Do not infer severity from a rule ID or count.

Include re-review notes only when relevant. State "None", "Not assessed" or "Not applicable" rather than inventing content.

Return illustrative snippets only where needed; never apply them.

Standalone reviews provide recommendations for owner consideration. Do not automatically start planning or implementation.

For implementation approval, return the verdict to the coordinating agent. Material corrections within the existing authorised scope do not require a new approval or planning lifecycle.

Return the requested report or verdict and terminate.

## References

- [Review gates](../../clean-code/references/review-gates.md)
- [Review standards](../../clean-code/references/review-standards.md)
- [Readability](../../clean-code/references/readability.md)
- [Design](../../clean-design/references/design.md)
- [Abstraction decisions](../../clean-design/references/abstraction-decisions.md)
- [Architecture](../../clean-architecture/references/architecture.md)
- [Implementation diagnostics](../../clean-code/references/refactoring-smells.md)
- [Design smell guidance](../../clean-design/SKILL.md)
- [Reliability](../../clean-code/references/reliability.md)
- [Testing](../../clean-code/references/testing.md)