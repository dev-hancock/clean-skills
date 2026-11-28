# Independent quality gate

Lead coordinates the gate. Reviewer is the engineering peer reviewer; QA is the independent behavioural acceptance role. Neither role approves on behalf of the other. The owner retains product authority; Architect owns consequential architecture decisions. Engineer owns implementation and first-pass verification. This procedure is shared by the agents; it does not create additional roles, stages or artefacts.

## Select the required roles

| Task | Reviewer | QA |
| --- | --- | --- |
| Standalone engineering review | Requested engineering perspectives | Only if behavioural assurance is requested; no implementation verdict |
| Standalone acceptance/regression investigation | Only if engineering review is requested | Requested behaviour and evidence; no implementation verdict |
| Trivial non-behavioural source change | Required for Lead-coordinated source implementation | May be omitted with a concrete reason and sufficient Engineer verification |
| Feature, behavioural change or bug fix | Required | Required |
| Meaningful refactor | Required | Required for material behaviour-preservation risk; otherwise justify omission |
| Formal work item | Required | Required |

A refactor affecting concurrency, persistence, messaging, cancellation, recovery, resource lifetime, security, public contracts or complex transformations requires QA, even if behaviour is intended to stay unchanged. Do not waive QA because the Engineer reports passing tests or because the task is small. Where omission is genuinely justified, record the reason and verification relied upon; do not call it a QA pass. Direct specialist work outside Lead is not independently approved merely because an agent completed it. Owner-authorised standalone read-only review never initiates implementation or a delivery ledger.

## Handoff and independent input

1. Engineer completes a cohesive increment, applies the first-pass quality checkpoint and records changed files, approved criteria, baseline, actual verification and limitations. Lead freezes overlapping writers before review.
2. Lead selects required roles, resolves target and required reference paths from the actual installed skill root, passes them with repository policy and scope, and invokes the named agents independently. Use [review perspectives](review-perspectives.md) for their reading foundations. Pass factual test evidence to QA; do not give Reviewer author explanations or use test success to establish readability. Supply no author transcript or previous review conclusions on the first pass. For direct sessions the agent resolves paths using its installed skills. Missing required paths or native invocation are disclosed; retry a failed invocation at most once where feasible. Do not simulate independent review.
3. Reviewer returns its engineering assessment and scoped verdict. QA returns criteria/contract coverage, verification and its scoped verdict. They may run in parallel if source and required verification resources are stable and isolated; otherwise run sequentially. Reviewer only reads; QA may execute authorised checks without editing reviewed artefacts. Avoid concurrent verification against shared mutable databases, broker instances or build outputs.
4. Lead consolidates actual reports by underlying issue, preserving role, source evidence, stable finding IDs, scope, baseline and verification gaps. Do not duplicate a shared finding or adjudicate technical disputes yourself. Return the actual consolidated findings and role assessments in the final response; a native completion summary without the report is incomplete. Request the existing report once without repeating the review, then disclose failure if unavailable. If evidence is missing or context isolation cannot be established for required independent approval, report the limitation and arrange a genuinely fresh role session rather than claiming a pass.

## Gate decision

- `Pass`: all required role verdicts pass, applicable criteria and engineering standards are satisfied, and required verification is established on the current baseline. No unresolved blocker. One complete pass is sufficient.
- `Changes required`: a confirmed material defect prevents acceptance. Return supported findings to Engineer for correction or contest.
- `Blocked`: missing required assessment/evidence, unresolved authority or other impediment prevents acceptance. Preserve current work and report next decision.

Neither passing tests nor QA approval compensates for a failed engineering review; engineering approval cannot compensate for unmet behaviour or missing required verification. Non-blocking suggestions and unrelated debt do not prevent acceptance. A standalone source-only report is not a combined gate verdict.

## Corrections and completion

Use [review resolution](review-resolution.md) as the single authority for finding dispositions, targeted reassessment, three-round autonomous budget and churn detection. Return corrections or contests to the originating role and any other role whose assessed guarantees are materially affected; do not repeat unaffected approvals. If both roles dispute a finding, resolve with evidence or escalate consequential decisions to Architect/owner. Lead cannot silently dismiss blockers. Do not archive until all required gates have passed and delivery evidence is recorded. Report actual independent invocations, role verdicts, verification and limitations, then terminate.
