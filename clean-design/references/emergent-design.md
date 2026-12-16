# Emergent design, successive refinement and iterative refactoring

## Make the design earn its complexity

A usable order of work is: **make behaviour visible → satisfy it → remove duplicated knowledge → clarify intent → minimize unnecessary structure**. These are reinforcing concerns, not an excuse to defer correctness or remove a useful architectural boundary.

- Start with representative use cases and tests; a design that passes contrived tests may still violate real contracts.
- Identify distinct responsibilities **before first implementation**, not only during later refactoring. Separate independent change drivers early; use a direct concrete implementation where that preserves the boundary. Design meaningful extension seams for approved upcoming variations, not speculative future providers.
- Keep the solution expressive: clear names, locally understandable control flow, explicit state ownership and failure semantics.
- Remove unnecessary concepts and files after evaluating their purpose and boundaries. Fewest classes is not the goal; fewest *unnecessary* concepts is.

The linked refinement loop applies to behaviour-preserving changes to existing code and small improvements made **during initial coding**. It is not a prescribed follow-up refactor phase for newly completed work. First-pass implementation quality is established by relevant design decisions and actual implementation evidence.

## Successive refinement

[Refactoring decisions and safety](refactoring-decisions.md) is the single authority for the controlled transformation loop; use [structural verification](verification.md) for risk-specific evidence. Read the result from the caller: fewer cognitive hops, options, special cases and hidden state matter more than fewer lines or types. If an abstraction makes this worse, reconsider it.

## Example: removing ceremonial dispatch machinery

Before: `Caller -> Wrapper -> Coordinator -> Operation`. Inspect each transition. Collapse a forwarding-only step when it owns no meaningful contract or independently changing responsibility. Retain a seam that protects a real policy or compatibility boundary. Validate construction and all call sites after removing it. The same reasoning applies to UI actions, library functions and backend operations.

## Refactoring in distributed/legacy systems

Refactoring is only behaviour-preserving within an agreed observable scope. Public event names, message contracts, database schema, exception semantics, timing, transactions, diagnostics relied on operationally, and cancellation can be behaviour. Treat a change to any as an explicit migration.

## Stop criteria

All applicable mandatory principles satisfied or justified exceptions established within scope, no unexplained new abstraction, credible required checks, visible primary flow, contracts accounted for, and no unrelated code churn. Do not over-refine a completed small task merely because a theoretical design could be prettier.
