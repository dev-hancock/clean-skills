# Reference — information-oriented

**Reader:** A practitioner consulting exact information while working.
**Purpose:** Describe what the system is and what it does: APIs, parameters, behaviour, guarantees, limits, schemas, registrations, and integration contracts.
**Typical title:** “Inbox admission contract” or “Messaging package map”.

## Authoring rules

1. Derive claims from inspected implementation or other authoritative evidence; identify the version or checkout if relevant.
2. Reflect the organisation of the thing described: packages, modules, types, operations, or capabilities.
3. Use consistent headings and compact tables for signatures, fields, defaults, constraints, errors, and behaviour.
4. Distinguish mandatory guarantees, conditional guarantees, non-guarantees, and untested capabilities.
5. State relevant execution ordering, ownership, transaction boundaries, retries, and failure semantics precisely.
6. Include minimal usage examples only when they clarify a contract; don't convert the reference into a walkthrough.
7. Separate current limitations from speculative designs; link to explanatory decisions and task guides.
8. Never assert “exactly once”, atomicity, ordering, compatibility, or platform support without corresponding evidence.

## Suggested structure

- Scope and version
- Relevant contracts or component map
- Behaviour and lifecycle
- Inputs / outputs / defaults / constraints
- Failure, concurrency, and transaction semantics
- Guarantees and limitations
- Related references / explanations

## Avoid

- Unfounded claims inferred from naming or architecture diagrams.
- Motivational explanations or arguments for a design.
- Long sequences of instructions intended to accomplish a task.
- Future intentions presented as current features.
- Generic filler and repeated information.

## Self-check

Can a reader look up a specific fact quickly, and can every critical claim be traced to reliable evidence?

Source: https://diataxis.fr/reference/
