# Review resolution and convergence

Use for independent challenges and implementation approval. Lead coordinates; the author (Analyst, Architect or Engineer) owns corrections; the independent challenger owns finding reassessment. Standalone read-only reviews terminate with findings and do not enter resolution unless the owner later authorises changes.

## Review baseline and findings

Record the exact scope, source baseline (including staged, unstaged and relevant untracked changes), applicable perspectives, actual invocations, verification evidence and verdict. Freeze overlapping writes during review. Preserve stable finding IDs across rounds; identify a finding by affected scope and underlying problem, not wording. Keep a compact record in the existing open work item or current handoff for ordinary tasks; no new report file or ledger is required. Each finding records severity, confidence, classification, blocking status, evidence, consequence, proposed correction and current disposition.

A failed, timed-out or missing required Reviewer or QA invocation is not a clean review. Retry once using a fresh context if feasible; otherwise record the missing assessment and block approval if required. A named invocation alone does not establish context isolation; disclose host limitations. Never simulate independent approval.

## Author response

For each blocking finding (and any non-blocking finding the owner explicitly selects), respond with one disposition:

- `FIX`: accept the underlying defect and make a cohesive correction within existing authority. Supply changed locations and affected verification; the recommendation is not a mandatory implementation blueprint.
- `CONTEST`: cite checkable source, requirements, standards or verification evidence showing that the finding is wrong, the consequence is immaterial or the proposed remedy violates a required guarantee. Explain a better correction if the defect itself remains. Intent or previous approval alone is not evidence. A comprehension gap must be addressed on the merits of reading flow; an explanation of why the mechanism exists is not a rebuttal by itself.
- `ESCALATE`: identify an unresolved requirement, consequential architectural decision, unavailable evidence or conflicting constraints that require a decision outside current authority.
- `DECLINE`: decline a non-blocking suggestion, with a short reason. Never decline a blocking finding by relabelling it or quietly ignoring it.

Lead returns unresolved contests to the independent challenger with checkable evidence, not the author's reasoning transcript. The challenger verifies the evidence, then withdraws, revises or retains the finding with justification. Lead cannot silently override a blocking finding. Explicit owner decisions may change requirements or accept a documented trade-off; reassess the affected gate against that decision. Do not claim an independent pass while a required guarantee remains unverified or an unresolved blocker remains.

## Targeted reassessment

For an implementation correction, Engineer verifies changed behaviour and relevant regression risks before handoff. The originating role (Reviewer or QA) inspects the actual correction and updated evidence; involve the other role only if its assessed guarantees are materially affected. Do not rerun unaffected passes. Retain IDs and mark resolved, withdrawn, accepted non-blocking, or open. Reopen a resolved finding only with relevant changed source or evidence that the correction failed. Do not re-raise an explicitly settled decision without changed assumptions or evidence. A new material defect introduced by a correction receives a new ID. Independent review of a correction does not authorise additional product requirements.

## Convergence and stopping

- A single complete, valid passing gate is sufficient. No second clean round is required. All required role verdicts and perspectives under [quality gate](quality-gate.md) must be accounted for; no unresolved blocking finding or required verification gap may remain.
- Default autonomous budget: at most three correction/reassessment rounds after the initial review of a cohesive increment. A round means one author response batch followed by targeted independent reassessment, including contest-only batches. Apply the same bound to each formal specification/design challenge loop; do not reset it by renaming a finding or creating another work item. One failed-invocation retry is separate from correction rounds.
- Continue only when corrections or evidence demonstrate progress. Stop earlier for churn (a proposed fix reverses a previous fix without new evidence, competing reviewers repeatedly require incompatible corrections, or the same unresolved issue cycles), conflicting writers, stalled progress or an unresolved authority decision. Preserve the current work and evidence; report the open findings, competing constraints and decision needed.
- At the cap, stop and ask the owner to authorise another bounded round or decide the unresolved trade-off. A cap is never a pass. Lead records `Blocked` for formal work when delivery cannot proceed, and does not archive it. Report `Changes required` when confirmed blockers remain, or `Blocked` when missing evidence prevents a verdict.
- Non-blocking suggestions, speculative risks and unrelated debt do not extend the loop. No new work item, architecture approval or user confirmation is required for ordinary corrections already authorised. Stop after the agreed outcome is accepted or the remaining blocker is reported.
