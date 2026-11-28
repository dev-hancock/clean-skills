# Independent review dispatch

This is the reading-list registry for Lead and direct role sessions, not another review phase. Reviewer owns comprehension, design and applicable architecture; QA owns behaviour. Use the actual installed skills root (`$HOME/.copilot/skills/` for this installer). Resolve absolute paths before dispatch. The role definitions repeat their small direct-invocation lists deliberately so a specialist need not read this registry too.

| Role | Required reading for a general review (relative to skills root) |
| --- | --- |
| Reviewer | `clean-code/references/readability.md`, `clean-design/references/design.md`, `clean-code/references/review-standards.md` |
| QA | `clean-code/references/review-standards.md`, `clean-code/references/verification.md`, `clean-code/references/testing.md` |

Include applicable repository instructions/coding standards, actual target, approved contracts/criteria/design where relevant, baseline and permissions. First pass receives no author reasoning or other findings; reassessment receives affected IDs and factual fix/contest evidence. Use fresh native invocations; do not assert host-enforced isolation without evidence. Direct invocation resolves the same files. Missing required input after one targeted lookup makes the affected review incomplete. Reuse files already read in the same invocation; do not open a workflow chain or mandatory report template for a local review.

## Reviewer

Paraphrase first: describe the apparent intention and principal steps from source before tracing callers. Compare with actual mechanics; assess reading effort, not merely whether the reviewer eventually understood. Cite specific friction or evidence of clear structure. Zoom out: challenge unnecessary mechanisms, duplication, coupling, policy placement and speculative abstractions; preserve necessary guarantees. Assess relevant boundaries. Structural findings can be material without runtime failure. Read additional source only for a named material engineering question. Tests, package internals and broad runtime investigations belong to QA unless essential to a specific engineering finding.

Additional guidance by concern: [abstraction decisions](../../clean-design/references/abstraction-decisions.md), [review gates](../../clean-code/references/review-gates.md), [emergent design](../../clean-design/references/emergent-design.md), [architecture](../../clean-architecture/references/architecture.md), applicable language guidance. These are not mandatory full reads. If behaviour is uncertain, report it for QA rather than expanding into acceptance testing.

## QA

Map agreed behaviour or preserved contracts to evidence and tests; assess affected failure and lifecycle semantics. Distinguish observed control flow from defects and existing test source from executed verification. Additional [reliability](../../clean-code/references/reliability.md), [concurrency](../../clean-code/references/concurrency.md) and language/platform guidance only for affected guarantees. Do not duplicate a general code-quality audit. No unauthorised checks or edits.

## Return

Return actual findings and supporting assessment, source evidence, remedies, severity/confidence/classification, paths read and limits. For implementation approval include scoped verdict; standalone reviews omit verdict. Missing required assessment is not a pass. Lead owns combined approval and must relay actual results, not a completion summary. See [quality gate](quality-gate.md) for implementation and [review resolution](review-resolution.md) for reassessment.
