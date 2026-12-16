# Responsibility separation and abstraction decisions

## Separate change drivers; justify indirection

First ask: what does this class own? Which rule, state, external effect or lifetime would cause it to change? If unrelated concerns share an owner only because it was convenient, separate them. A concrete class or module can be enough.

Then ask a different question: does that owner need an interface, factory or extra layer? Assess its present engineering purpose using the criteria below, including boundary protection, cohesive responsibility and change isolation. A single implementation or consumer MUST NOT alone disqualify an abstraction; hypothetical future use alone MUST NOT justify one. Preserve genuine existing boundaries. SOLID principles MUST be applied together, not reduced to a target number of types.

## Deterministic transformations

- Keep trivial projections inline when consistent with the caller's abstraction level. Encapsulate a distinct transformation at a lower abstraction level than its caller. A named private function may be sufficient; for nested mapping or several representations, a feature-local mapper may be suitable.
- Name it for its result. Keep it near the feature that owns the destination. Prefer a pure function or stateless module where no state or dependencies are needed.
- A deterministic transformation returns a result from its inputs. Do not add I/O, service lookup, hidden mutation or unrelated business decisions. Keep business rules with their owner; output-specific filtering and formatting may belong to the mapper.
- Do not add dependency registration, interfaces, factories, base classes or mapping packages solely to name a transformation. Preserve null/unknown values, filtering, order, errors, dependency direction and query execution location.

## Existing capabilities and design justification

1. Check the language, framework and codebase for a capability that already meets the requirement. Verify its failure and lifetime semantics rather than assuming it is sufficient.
2. Identify the concrete engineering purpose: for example required behaviour, responsibility ownership, clarity, dependency direction, shared knowledge, safety or a credible failure. Do not build stronger guarantees just because they sound useful.
3. Compare using the existing capability directly, wrapping it in a meaningful boundary and creating a new mechanism. State what each adds and costs. Do not recreate a library or remove a boundary that protects policy merely because the library can perform the underlying call.

## Local operations versus architectural boundaries

A private helper can encapsulate a subordinate responsibility without multiple callers or an independently changing reason. Apply Clean Code's mandatory SLAP rules: keep the primary sequence visible at its owner, encapsulate lower-level responsibilities and reject wrappers that merely relocate it. Distinct nested orchestration and meaningful execution boundaries remain valid. An interface, layer or service must serve a present engineering purpose; one implementation or consumer does not disqualify it. Compare the complete caller and helper, including effect order and failure behaviour. See Clean Code's reading-flow guidance.

## Local state as evidence of responsibility ownership

Qualified families of local variables, mutable outcome flags and intermediate snapshots can reveal several responsibilities interleaved in one operation. Identify which responsibility needs each value and which outcome the caller actually consumes. Where lower-level bookkeeping belongs to a distinct subordinate operation, apply Clean Code's mandatory SLAP, naming and scope requirements: move its implementation state to that owner and expose the necessary outcome. Do not split a cohesive state transition, introduce a result type solely to reduce local count, or discard distinctions needed by the caller. Preserve resource ownership, transaction boundaries and evaluation order. See Clean Code's readability guidance and required reading-flow example.

## Worked examples

The primary skill requires reading both [meaningful abstraction](examples/meaningful-abstraction.md) and [unnecessary abstraction](examples/unnecessary-abstraction.md) before structural implementation, refactoring or review decisions. Apply Clean Code's required calibration as well. Use the examples for judgement, not a prescribed shape.

## Decision procedure

1. Identify the responsibility, rule or failure that needs an owner.
2. Find existing code and framework capabilities. Compare complete alternatives satisfying all mandatory principles within the authorised scope, not the smallest source diff.
3. For an extra boundary, name its actual consumers, dependency or lifetime and the cost of maintaining it. For a local extraction, identify the responsibility and abstraction-level transition; do not require reuse or a separate type.
4. Preserve agreed architecture and contracts. Record consequential choices through the active planning workflow; ordinary private methods need no decision document.

## Evidence supporting separation or abstraction

Assess the actual purpose: establishing a cohesive responsibility; separating abstraction levels or encapsulating subordinate details; preserving an architectural boundary or dependency direction; isolating independently changing responsibilities; consolidating genuinely shared knowledge or behaviour; providing a required behavioural contract; or enabling required verification or substitution not reasonably achieved through existing boundaries. Check the effect on callers, guarantees and dependencies. An abstraction serving only hypothetical future functionality, or a pure forwarder with no distinct responsibility, contract or boundary, is not justified by its name alone.

## Warning signs

- A class combines unrelated scheduling, parsing, persistence and I/O. A forwarding manager owns nothing. A factory just calls one constructor with no meaningful construction policy.
- Interfaces exist for symmetry or mocking alone. A generic framework, reflection layer or hierarchy abstracts one case with no need. A mapper copies identical fields without a real boundary.
- New types create circular ownership, hide dependencies or force consumers through extra files to understand simple behaviour. Arbitrary limits replace reasoning. Defensive machinery promises guarantees no consumer requires.

## Assess the resulting structure

Read the solution from the consumer. Can the owner of each rule be found? Can unnecessary forwarding be removed without merging distinct responsibilities? What additional code and maintenance does the boundary require? Does the design meet the actual requirements, including failure and resource limits?

## Quality check during implementation

Fix material issues within the authorised change before handoff. Stop when the chosen form is clear, correct and proportionate; do not create a ritual refactoring phase.

## Anti-gaming

A pattern name, SOLID acronym, small class or high interface count is not evidence. Cite real code, consumers, requirements and trade-offs. Uncertain evidence is a question, not permission to invent architecture.
