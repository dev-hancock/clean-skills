# SOLID — mandatory design principles

Original guidance based on Robert C. Martin, *Clean Architecture* (2017), Chapters 7–11. SOLID MUST govern analysis, implementation and review; it does not prescribe a number of types or interfaces.

1. **Single Responsibility (SRP):** Methods, classes and modules MUST have cohesive responsibilities. Responsibilities with materially different change drivers MUST be separated at an appropriate boundary; related state and behaviour belong together.
2. **Open–Closed (OCP):** Designs MUST isolate changes from unrelated responsibilities and support established variation without unnecessary modification to them. A focused extension point MAY help when justified; MUST NOT invent one for hypothetical cases.
3. **Liskov Substitution (LSP):** Substitutes MUST preserve the abstraction's behavioural contract, including established results, failures, effects and invariants. Matching method names alone is insufficient.
4. **Interface Segregation (ISP):** Interfaces MUST be cohesive and consumers MUST NOT depend on capabilities they do not require. MUST NOT fragment a cohesive contract solely to increase interface count.
5. **Dependency Inversion (DIP):** Dependencies MUST respect established architectural boundaries; high-level policy MUST NOT depend on inappropriate low-level details. Policy-owned contracts MAY protect a meaningful boundary; an interface for every class is not required.

Apply the principles together with KISS, YAGNI, SLAP and DRY. Identify the actual change, consumer or risk each extra boundary addresses. Compare complete alternatives and their costs. Use [class design](design.md) and [abstraction decisions](abstraction-decisions.md) for local decisions; respect approved architectural boundaries.
