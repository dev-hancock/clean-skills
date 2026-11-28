---
name: clean-workflow
description: Engineering delivery, specifications, technical planning, work items, independent review and finding resolution. Use with the named SDLC roles; not a competing review agent or a second lifecycle.
argument-hint: 'review | refactor | recover | specification | plan | implement | handoff'
---

# Clean Workflow

The active role and authorised task govern execution. For an ordinary named-role source review, the agent contract is sufficient: do not open this entire workflow, templates or formal gate. Use the smallest relevant reference below. Resolve paths against the actual installed skill root, not the application tree. Read a template only when producing its artifact. No extra approval or artefacts for routine tasks.

| Task | Reference |
| --- | --- |
| Specification | [Specifications](references/specifications.md), [template](templates/specification.md) |
| Technical planning | [Work items](references/work-items.md), [technical design](references/technical-design.md), [template](templates/work-item.md) |
| Initialise missing approved ledger | [Plan](templates/work-items/plan.md), [status](templates/work-items/status.md) |
| Formal implementation | [Implementation](references/implementation.md), [quality checkpoint](references/quality-checkpoint.md) |
| Lead review dispatch | [Reading lists](references/review-perspectives.md) |
| Explicit review command (only if needed) | [Review](commands/review.md) |
| Independent implementation approval | [Quality gate](references/quality-gate.md) |
| Correction/contest/reassessment | [Resolution](references/review-resolution.md) |
| Explicit refactor or recovery | [Refactor](commands/refactor.md), [recover](commands/recover.md) |

Named role ownership, user authority and applicable repository policy control the work. No review authorises edits. No fabricated independent invocation, approval or verification. Preserve current source and frozen completed items. Stop after the actual requested deliverable or blocker. Engineering knowledge stays in clean-code, clean-design, clean-architecture and applicable language skills; load by concrete concern rather than traversing their catalogues.
