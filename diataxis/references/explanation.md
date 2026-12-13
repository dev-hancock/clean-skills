# Explanation — understanding-oriented

**Reader:** Someone seeking conceptual understanding, context, and rationale.
**Purpose:** Explain why something is structured or behaves as it does, including trade-offs, historical context, alternatives, and connections.
**Typical title:** “Why inbox admission uses an independent transaction”.

## Authoring rules

1. Define one bounded topic and the key “why” or “how should we understand this?” question.
2. Provide enough context to make the problem and constraints understandable.
3. Explain mechanisms at a conceptual level, making relationships and consequences clear.
4. Discuss rationale, relevant alternatives, and trade-offs when supported by evidence.
5. Separate documented decisions from inferred motivations; do not invent historical intent.
6. Use illustrative examples, diagrams, or comparisons where they deepen understanding.
7. Link to factual reference for exact signatures/defaults and how-to for operational steps.
8. Draw out implications and important limitations without disguising opinions as facts.

## Suggested structure

- Question / concept
- Background and constraints
- Central explanation
- Relationships and trade-offs
- Consequences, limitations, and alternative approaches
- Links to reference / how-to

## Avoid

- Lists of APIs and config values masquerading as explanation.
- Step-by-step task instructions.
- Claims that a decision was deliberate unless evidence supports it.
- Unbounded essays covering several unrelated design questions.
- Treating a reference's current implementation facts as sufficient proof of *why* it was chosen.

## Self-check

Does this help readers understand the reasoning and relationships better, without requiring them to follow a procedure?

Source: https://diataxis.fr/explanation/
