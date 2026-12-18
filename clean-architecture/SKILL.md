---
name: clean-architecture
description: 'Selective, language-agnostic architectural reasoning for substantive responsibility boundaries, dependency direction, use-case ownership, cross-component guarantees and change isolation. Not for routine coding or an extra delivery workflow.'
argument-hint: 'boundary, policy, dependency, system design or architecture review'
---

# Clean Architecture

Use for consequential decisions about dependency direction, use cases, integration contracts and guarantees spanning multiple components. For local method structure use the relevant design guidance. Preserve the repository's agreed boundaries.

## A focused architectural question

Trace the affected path from entry point to authoritative state and external effect. Identify who decides, who executes, what the caller can observe and which failures matter. Test the proposed boundary against one realistic counterexample. Keep the simplest design that preserves the required guarantees. Apply SOLID, KISS, YAGNI, SLAP and DRY without imposing extra projects or a specific architecture.

## Boundaries and handoff

- Presentation owns caller interaction, transport, mapping and presentation state. Startup may wire concrete dependencies. Keep that privilege local to composition.
- Application owns use-case decisions and coordination. Domain owns business meaning and invariants. Infrastructure implements persistence, external communication and technical recovery. Map these responsibilities onto existing project boundaries.
- Keep policy independent of delivery mechanisms. A store can invoke a pure application decision against current facts inside its transaction. Recheck state-dependent authority at the point of change. A preflight check alone can race another writer.
- Prefer existing framework capabilities when they satisfy the contract. Introduce an adapter or interface for a real boundary. Avoid a pass-through layer for every framework call.
- Identify the authoritative owner of each lifecycle. Before adding a coordinator or second persistent representation, establish what independent state or work the existing mechanism cannot safely represent.
- For durable work, ask what survives interruption before and after an external effect. Check stale work, duplicate delivery, ordering, safe replay, cancellation and recovery when relevant. A successful send establishes only the guarantee of that boundary. Test recovery at the actual boundary being claimed.

## Load only the matching reference

| Concern | Reference |
| --- | --- |
| Book principles, component cohesion/coupling (REP/CCP/CRP, ADP/SDP/SAP) | [Book principles](references/book-principles.md) |
| Boundary contracts, external dependency isolation and construction | [Boundaries and systems](references/architecture.md) |
| Boundaries, use cases, dependencies, composition and change drivers | [Boundaries and use cases](references/boundaries-and-use-cases.md) |
| Domain policies, state, identity and events | [Domain and events](references/domain-and-events.md) |
| Storage, transactions, concurrency, consistency | [Persistence and consistency](references/persistence-and-consistency.md) |
| External services, configuration, hosted work | [Infrastructure and workers](references/infrastructure-and-workers.md) |
| Asynchronous delivery, durable messaging, workflows | [Messaging and workflows](references/messaging-and-workflows.md) |
| Error semantics, failure handling and observation | [Errors and observability](references/errors-and-observability.md) |

## Context loading

Reuse current evidence. Expand only when dependencies, risks or conflicting observations require it. Respect the active workflow for planning and review. This guidance grants no permission to refactor unrelated code, migrate data or add approval steps.
