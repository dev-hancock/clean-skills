# Engineering review report

Optional structured format. For ordinary local reviews the role’s concise native report is sufficient; do not read this template merely to produce that report. Include only applicable sections. Save only with explicit authority. Use verified facts, not previous report examples. See [perspectives](../references/review-perspectives.md), [review standards](../../clean-code/references/review-standards.md) and [resolution](../references/review-resolution.md).

## Scope and baseline

- **Mode:** General / Focused / Implementation approval / Reassessment
- **Target and baseline:** {Actual files/diff/revision, relevant working-tree changes, exclusions}
- **Role:** {Reviewer / QA / Lead consolidated report}
- **Assigned perspectives:** {Names}
- **Independence:** {Actual invocation/context status when known; limitations}
- **Permissions and verification:** {Read-only or exact authorised checks; commands and actual results, unrun checks}
- **Guidance used:** {Actual references and repository policy inspected}

## Summary

{Highest-impact findings, overall assessment and limitations. Use actual counts by severity and classification if useful; ensure counts match.}

For implementation approval/reassessment: **Verdict** {Pass / Changes required / Blocked, qualified to assigned scope}; **Blocking findings** {IDs or None}; **Unverified required guarantees** {Specific gaps or None}. Standalone reviews omit the approval verdict.

## Perspective assessment

| Perspective | Status | Source evidence and judgement |
| --- | --- | --- |
| Comprehension | {Status} | {Observed principal flow; assess names, predicates, scan-readability, abstraction and supporting details; cite inspected locations} |
| Design | {Status} | {Responsibility ownership, necessary versus avoidable complexity, cohesion and alternatives; cite source} |
| Architecture | {Status} | {Actual boundary, policy and contract ownership evidence} |
| Correctness | {Status} | {Requirements/ACs, behaviour, affected guarantees and verification evidence} |

Statuses: satisfactory within inspected scope / findings / unverified / not assessed / not applicable. State why an assigned perspective was unassessed or inapplicable. Do not assert satisfaction from a lack of findings. Include only the role’s assigned perspectives; Lead includes both roles for a combined report. A role must not claim satisfaction for another role. For focused review use only assigned perspectives and identify scope. For broad reviews disclose partial inspection. No extra investigations just to fill an inapplicable cell.

## Findings

Sort by impact; group by production code, tests, supporting material or cross-cutting concerns only when useful. Repeat the block for each unique finding. Use `CC-01` IDs and preserve IDs on reassessment; for separate invocations Lead reconciles IDs during consolidation. Do not duplicate the same underlying issue across perspectives.

### CC-01 (P2): {Concrete issue}

- **Perspective(s):** {Applicable names}
- **Classification:** {Confirmed defect / Uncertain risk / Optional improvement}
- **Principles:** {Applicable engineering principle or exact repository rule}
- **Location:** {File and line/range, or symbol and limitation}
- **Evidence:** {Observed implementation/behaviour, distinguishing inference}
- **Impact:** {Concrete comprehension, change-cost, design, architectural or behavioural consequence}
- **Remedy:** {Smallest justified correction; preserve guarantees and identify any required approval}
- **Confidence:** {High / Medium / Low with rationale}
- **Blocking:** {Yes/No and reason; approval/reassessment only}

Structural findings do not require a demonstrated runtime incident. A principle ID or technique alone does not establish a defect. Avoid arbitrary decomposition and subjective style issues.

## Coverage and limitations

Describe inspected and uninspected areas (full/partial/search-only), checks actually run, unverified assumptions, accepted trade-offs and any material rejected candidates. Existing tests are not proof of a passing run. Use the [hotspot block](hotspot-review.md) only when relevant; no invented metrics. For approval, map applicable criteria to evidence and unresolved gaps, using a compact table where helpful. A source-only review can establish structural defects without tests.

## Reassessment (only when applicable)

| ID | Disposition | Evidence |
| --- | --- | --- |
| {Stable ID} | {Resolved / Withdrawn / Open / Accepted non-blocking} | {Actual fix or contest evidence} |

Record new material defects with new IDs; do not reopen unaffected decisions. Return the scoped verdict and any blocker. Lead owns combined approval, corrections and closure. Standalone reviews end with prioritised recommendations or no material findings within inspected scope; no implementation is initiated.
