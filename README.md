# Clean Skills

Six GitHub Copilot agents and five engineering skills optimised for Standard reasoning for proportionate, specification-driven delivery and independent PR approval. Agents coordinate work; skills provide reusable engineering guidance; repository policy defines local conventions. This workflow is inspired by the context-isolated review, specialised critique and convergence concepts of the [Elephant Goldfish Model](https://github.com/google/elephant-goldfish-model), adapted for source-code engineering. It is not Google's implementation or an official integration.

## Install

From the repository root in PowerShell:

```powershell
.\Install-Copilot.ps1
```

The script copies `agents/` and `skills/` to `$HOME/.copilot/`, overwriting matching files. It does not delete obsolete files, rewrite paths, back up or manage other personal customisations. Commit or back up your source repository before replacing files. Keep only one active version of each managed agent/skill; inspect other discovery roots and repository-local duplicates, and remove obsolete managed copies only after verifying them. Reload the client and start a fresh chat after installation. Follow your organisation's execution policy.

```text
agents/
  analyst.agent.md
  architect.agent.md
  engineer.agent.md
  lead.agent.md
  reviewer.agent.md
  qa.agent.md
skills/
  clean-architecture/
  clean-code/
  clean-csharp/
  clean-design/
  clean-workflow/
evaluations/
Install-Copilot.ps1
```

The installer deliberately does not install evaluations. Skill references resolve relative to the installed skill roots. For repository-local use copy complete managed directories into a location supported by your client, avoiding duplicate active definitions. The active host must discover the files and expose the declared tools. A visible agent in the picker does not prove delegation or context isolation. In VS Code use the actual Copilot harness and inspect named subagent invocations. Where automatic independent delegation is unavailable, use separate fresh specialist sessions with the same authoritative artefacts; do not simulate a passed gate. Client support varies; verify locally. The definitions preload role-specific skills through `skills` frontmatter. Reviewer and QA request `include-custom-instructions: false` to reduce inherited context, but explicitly read applicable repository policy. This flag may not be honoured by every host; do not depend on it for isolation. Reviewer has read/search only; QA adds execute for authorised verification. Fresh native invocation and restricted prompts are safeguards, not proof of host-enforced context isolation.

## Quick start

Select Reviewer directly in a fresh chat:

> Review the infrastructure layer read-only. Identify material departures from applicable engineering guidance, with file and line evidence, consequences, and a proportionate recommendation. Distinguish confirmed issues from uncertain risks and optional improvements. Do not modify files.

Reviewer assesses comprehension, design and applicable architecture. It does not run tests or supply behavioural acceptance. A focused concern selects a subset; a class or layer name alone does not narrow the engineering concern.

Select QA directly for behavioural assurance:

> Review GatewaySession.cs and its directly affected contracts and tests for behavioural correctness, cancellation, ordering and failure recovery. Identify confirmed defects and evidence gaps. Do not modify files or run tests.

QA examines the behaviour and evidence, not another general maintainability audit. For an independent combined assessment, select Lead and request both roles. Standalone read-only reviews do not authorise implementation or require a combined approval verdict.

Select Lead for delivery:

> Fix the selected defect within existing contracts, with focused local tests and independent PR review. Do not create a work item or modify unrelated files.

Lead delegates implementation to Engineer, then invokes Reviewer and QA independently where required. Formal work, features, bug fixes and refactors with material behaviour-preservation risk require both. Trivial non-behavioural changes can omit separate QA with a recorded reason and valid Engineer verification. Both roles receive authoritative artefacts and applicable policy, not the author's reasoning. Lead supplies absolute paths for required references and consolidates actual results. A partial pass is not combined approval. Disclose host isolation limitations; do not run overlapping writers during review.

## Delivery lifecycle

| Role | Responsibility |
| --- | --- |
| Analyst | Observable requirements and acceptance criteria |
| Architect | Independent requirements challenge and technical planning |
| Engineer | Design challenge, implementation, tests and corrections |
| Reviewer | Engineering peer review: readability, design and architectural compliance |
| QA | Independent behavioural acceptance: requirements, ACs, regression and verification |
| Lead | Delegation, owner approvals, finding resolution and completion |

For formal delivery, owner agreement on the living specification precedes technical planning; authorisation to implement is separate. Lead maintains the existing work-item ledger. Engineer records evidence in the open item. Both Reviewer and QA must pass the gate before Lead archives it. Frozen completion records are never edited. Routine work needs no formal ledger.

### Independent review and resolution

Read [quality gate](skills/clean-workflow/references/quality-gate.md) for role selection and combined approval; [review perspectives](skills/clean-workflow/references/review-perspectives.md) for the role-owned assessments and required reading lists; [review resolution](skills/clean-workflow/references/review-resolution.md) for FIX, CONTEST, ESCALATE and DECLINE, stable finding IDs, and convergence. Correctness and structural quality are independent. A meaningful named private method or predicate may improve comprehension without introducing architectural indirection.

A single complete passing gate is sufficient. Blocking findings return to the author for correction or evidence-based contest, then targeted independent reassessment. Three correction rounds is the default autonomous cap, not a pass condition. Stop earlier for churn, conflicting edits or unresolved decisions. Further rounds require owner authorisation. Do not reopen accepted findings without relevant changes or new evidence. Non-blocking suggestions do not delay approval. Standalone reviews report and terminate without correction.

## Repository policy

Retain your repository's actual instructions, coding standards, architecture, specifications and existing work items. For example:

```text
.github/copilot-instructions.md
CODING_STANDARDS.md
docs/ARCHITECTURE.md
docs/specifications/
docs/work-items/
```

Tell agents where the authoritative policy lives. Avoid conflicting guidance (especially instructions that treat structural quality as optional or forbid inexpensive named functions). Do not create delivery artefacts for routine changes.

## Engineering skills

| Skill | Owns |
| --- | --- |
| clean-workflow | Scope, permissions, delivery, independent review, finding resolution |
| clean-code | Naming, readable functions, correctness, verification and review standards |
| clean-design | Responsibility, abstraction, cohesion, simplicity, refactoring |
| clean-architecture | Boundaries, contracts, policy ownership and cross-component guarantees |
| clean-csharp | C#/.NET semantics, idioms and tooling |

For ordinary work load relevant references. Reviewer and QA each have three required engineering references and a compact role procedure. Lead supplies resolved absolute paths; direct sessions use the same lists in the role definitions. Additional references and callers require a concrete material question. No workflow/template chain for local peer review. Preloading is not an exclusive allowlist; Lead explicitly forbids substituting plugin review workflows. Additional language skills can be installed independently without changing universal skills.

## Evaluate

See [evaluations/README.md](evaluations/README.md) for reproducible, source-grounded checks of skill activation, comprehension, design, review approval, correction and context isolation. Standard is the required baseline; High/Max are diagnostic comparisons only. Record actual model, cost, latency and tool counts on identical fixtures in separate fresh chats. Evaluate the quality of actual findings and corrections, not simply whether a model reports success. This repository provides test fixtures and manual evaluation scenarios; it does not assert a Copilot runtime test has passed.

## Troubleshooting

If Reviewer assesses only reliability, check the trace for the required comprehension/design references and perspective evidence. If an independent invocation is unavailable, stop the gate or arrange a separate fresh session. If the installer leaves duplicate or old files, compare the actual installed contents with this source and remove only stale managed definitions. If a test cannot establish the required guarantee, report the blocker rather than approving. No repeated review of unchanged scope is necessary.

## Acknowledgement

Workflow concepts adapted from the public Elephant Goldfish Model design (independent fresh-context critique, specialised review perspectives, evidence-based resolution and churn detection). The prompts here are written for Clean Skills rather than copied persona implementations. See the upstream repository for its licence and original methodology.
