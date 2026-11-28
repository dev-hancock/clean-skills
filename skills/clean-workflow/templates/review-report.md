# Review report template

Use the structure below for general engineering reviews, focused reviews and implementation approval.

Replace placeholders with verified facts; do not copy facts from an earlier review.

Preserve applicable metadata, summary counts, engineering assessment, finding fields and coverage disclosures.

Use "None", "Not assessed" or "Not applicable" where appropriate. Repeat the finding block only where findings exist; IDs remain unique across sections.

Keep focused reviews concise by including only applicable assessment dimensions and finding sections.

Consult relevant entries in the [review principles catalogue](../../clean-code/references/principles/index.md) when a finding or explicitly broad review warrants them. Open the known family directly; use the index only for lookup.

Cite only the identifiers or concepts that actually support a finding. Keep detailed applicability, exclusions and examples in the catalogue rather than repeating them in every report.

Use the [review standards](../../clean-code/references/review-standards.md) for finding classification, severity, confidence and acceptance decisions.

When coverage or complexity evidence is available, or required but missing, use the [hotspot review block](hotspot-review.md) within Coverage and limitations.

Keep inspection coverage distinct from measured test coverage. Do not fabricate metrics, create an unrequested supporting file or count a hotspot and its existing CC finding twice.

For chat output, link locations to workspace files. For a saved report, use paths relative to that report. Saving requires an explicit request.

---

# {Subject}: Engineering review

Last updated: `{date and time, including timezone}`

| Item | Value |
| --- | --- |
| Revision reviewed | {Commit/range/base and relevant local changes, or unavailable} |
| Standards | {Applicable engineering principles, repository standards, architecture and language guidance actually used} |
| Mode | {General engineering review / Focused review / Implementation approval / Reassessment} |
| Permissions | {Read-only by default; exact authorised verification, if any} |
| Document revisions | {Initial review, or actual re-review history} |
| Scope | {Selector, target, included areas and exclusions; use measured counts only} |

## How to read this document

- **Severity:** P1 material correctness/reliability or serious architectural, design or maintainability defect; P2 material readability, design, change-cost, architectural or robustness concern; P3 minor issue or consistency point.
- **Principles:** Applicable Clean Code, design, architectural, repository, language or engineering guidance. Principles are evidence aids, not automatic defects.
- **Confidence:** High for directly verified evidence; Medium for a reasoned conclusion with an unverified assumption; Low where further confirmation is needed.
- **Classification:** Confirmed defect, uncertain risk or optional improvement.
- **Blocking status:** Whether a finding prevents the authorised implementation from being accepted. Applicable only to implementation approval and reassessment.

Severity, confidence, classification and blocking status are separate decisions.

Findings require concrete engineering consequences and must account for deliberate repository choices, accepted trade-offs and documented exceptions.

## Review principles

Assess behavioural correctness and structural quality independently.

A passing build and test suite do not establish that an implementation is readable, cohesive, maintainable or architecturally appropriate.

Findings may concern correctness, reliability, responsibility ownership, architectural boundaries, readability, abstraction levels, cohesion, coupling, unnecessary complexity or change cost.

Structural defects can be established through source inspection without a failing test, runtime incident or measured performance regression.

Report preference-based observations only when a documented project standard is violated or a concrete engineering consequence exists.

Do not promote a personal preference into a universal requirement.

The objective is to identify material engineering defects, technical debt, implementation risks, inconsistency, design drift and unnecessary complexity, not to perform a conformance audit against a fixed set of stylistic rules.

Explain consequences with evidence. Use measurements where available; never invent metrics.

## Summary

{Overall assessment, highest-impact findings, important uncertainty and verification limitations.}

{If no material findings exist, state that none were identified within the inspected scope without implying the absence of all defects.}

| Severity | Count |
| --- | --- |
| P1 | {count} |
| P2 | {count} |
| P3 | {count} |

| Classification | Count |
| --- | --- |
| Confirmed defects | {count} |
| Uncertain risks | {count} |
| Optional improvements | {count} |

Count each finding once in each applicable summary table.

Verify that counts agree with the actual findings before returning the report.

For implementation approval or reassessment, also state:

- **Verdict:** {Pass / Changes required / Blocked}
- **Blocking findings:** {Finding IDs, or None}
- **Unverified required guarantees:** {Specific guarantees, or None}

For standalone reviews, omit the implementation approval verdict.

## Engineering assessment

| Dimension | Assessment and evidence |
| --- | --- |
| Requirements and acceptance criteria | {Applicable requirements, satisfied criteria, omissions or Not applicable} |
| Architectural boundaries and policy ownership | {Relevant boundaries, dependency direction and ownership evidence} |
| Responsibility allocation and cohesion | {Evidence concerning functions, types, modules and independently changing responsibilities} |
| Readability and abstraction levels | {Evidence concerning intent, control flow, orchestration and abstraction consistency} |
| Simplicity and justified complexity | {Evidence concerning abstractions, duplication, indirection and defensive mechanisms} |
| State, dependency and resource ownership | {Evidence concerning mutation, lifecycle, synchronisation and external effects} |
| Behavioural correctness and reliability | {Relevant source evidence, contracts, failure paths and remaining uncertainty} |
| Tests and verification | {Test quality, actual results and verification limitations} |

Use concise, evidence-backed assessments.

For each applicable dimension, distinguish:

- Satisfactory within the inspected scope.
- Material findings identified.
- Unverified.
- Not assessed.
- Not applicable.

Reference finding IDs where appropriate.

Do not claim a dimension is satisfactory merely because no finding was reported.

For an uninspected dimension, state Not assessed. For a dimension outside the requested scope, state Not applicable.

For focused reviews, include only applicable dimensions.

Do not perform additional unrelated investigations solely to populate this table.

## Production code findings

### CC-01 (P2): {Concrete issue}

- **Classification:** {Confirmed defect / Uncertain risk / Optional improvement}
- **Principles:**
  - {Applicable catalogue principle, for example G34 (Functions Should Descend Only One Level of Abstraction)}
  - {Applicable design principle, architectural rule, repository standard or language guidance, if any; identify its origin}
- **Location:** {Linked file and exact line or line range; identify the symbol if exact lines are unavailable and disclose the limitation}
- **Evidence:** {Minimal relevant code excerpt or precise observed structure or behaviour; clearly separate direct observation from inference}
- **Impact:** {Concrete behavioural, architectural, design or maintainability consequence; identify affected consumers and triggering conditions where relevant}
- **Remedy:** {Smallest justified cohesive correction; preserve required contracts and guarantees, and identify any required approval}
- **Confidence:** {High / Medium / Low, including supporting evidence and unverified assumptions}
- **Blocking:** {Yes / No, with reason; include only for implementation approval or reassessment}
- **Re-review note:** {Only when this finding changed; otherwise omit this field}

Structural findings do not require a demonstrated runtime failure.

For a structural finding, explain how the actual organisation, responsibility allocation, abstraction or interaction creates unnecessary comprehension, maintenance, ownership or verification costs.

For a behavioural finding, establish the relevant behaviour, triggering conditions and affected guarantees.

Do not prescribe additional abstractions or decomposition without establishing their value.

## Test code findings

{Repeat the finding block with unique CC IDs, or state None / Not applicable.}

Assess meaningful behavioural coverage, readability, independence, determinism and whether tests establish the claimed guarantees.

Do not assume a test passes merely because its source exists.

## Samples, test host and documentation

{Repeat the finding block with unique CC IDs, or state None / Not applicable. Include equivalent supporting material for the reviewed stack.}

## Design patterns and implementation

{Repeat the finding block for cross-cutting architectural, design and implementation concerns, or state None / Not applicable.}

Assess whether the resulting design is cohesive and appropriate, not merely whether each individual mechanism is defensible.

Consider responsibility allocation, abstraction levels, policy ownership, unnecessary complexity and conceptual integrity.

Do not duplicate findings already counted above.

## Candidate findings checked and rejected

| Claim | Outcome |
| --- | --- |
| {Specific material candidate actually investigated, or None} | {Counter-evidence, accepted trade-off or reason for rejection} |

Include meaningful rejected candidates only.

Do not invent speculative candidates or perform further investigations merely to populate this section.

## Strengths worth keeping

{Brief, evidence-backed architectural, design or implementation choices that should constrain future changes and influence remedies; otherwise None observed within this scope.}

Do not infer overall quality from isolated positive examples or successful test results.

## Coverage and limitations

| Area | Coverage |
| --- | --- |
| {Area in declared scope} | {Full read / Partial read / Search only / Not inspected; describe actual extent} |

- **Verification:** {Exact commands and results, or explicit statement that no build/test/analyser/formatter was run}
- **Unconfirmed concerns:** {Finding IDs needing further source inspection, tests, benchmarks, measurements or runtime verification, or None}
- **Compatibility and approval:** {Remedies needing owner approval, migration strategy, public API review or compatibility assessment, or None}
- **Limits:** {Missing context, unavailable tooling, exclusions, concurrent changes and uninspected areas; never imply complete coverage from a sample}
- **Coverage risk:** {Include the hotspot block when applicable: changed-code metrics, test evidence, gate decisions, untouched debt and exceptions; otherwise Not assessed / Not applicable with reason}

A source-only review may establish structural defects without executing tests.

The absence of runtime verification limits behavioural conclusions but does not block completion of an explicitly requested source-only review.

For implementation approval, missing evidence for a required guarantee prevents unconditional approval.

## Changes from the re-review

{Include only for an actual reassessment. Preserve CC IDs.}

| Finding | Status | Evidence |
| --- | --- | --- |
| {Finding ID} | {Resolved / Remains open / Withdrawn / Changed} | {Actual correction, updated evidence or reason} |

Record newly introduced material defects separately with new unique IDs.

Verify corrections, changed implementation and materially affected guarantees. Reuse previously valid evidence.

Do not repeat the entire review or reopen unaffected scopes without concrete justification.

## Outcome

For standalone reviews:

{Prioritised findings and recommendations for owner consideration, or No material findings. Do not initiate implementation or formal planning.}

For implementation approval or reassessment:

- **Verdict:** {Pass / Changes required / Blocked}
- **Reason:** {Concise evidence-backed explanation}
- **Required corrections:** {Blocking finding IDs, or None}
- **Remaining limitations:** {Unverified guarantees or non-blocking findings}
- **Next action:** {Return to Lead for completion, authorised correction or escalation}

Return the report or verdict and terminate.

Review does not authorise source changes, new requirements, additional work items or independent delivery cycles.