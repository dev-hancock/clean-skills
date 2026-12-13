---
name: diataxis
description: Create, review, classify, split, and maintain technical documentation using the Diátaxis framework. Use when composing tutorials, how-to guides, reference documentation, explanations, architecture docs, API docs, or reorganising mixed documentation. Suitable for reusable .NET libraries and applications.
---

# Diátaxis documentation authoring

Use Diátaxis to decide **what the reader needs** before deciding a document's format or location. Follow the four distinct purposes, not a generic documentation template. Read [framework.md](references/framework.md) for the map and compass. Then read **only** the relevant type guide from `references/` before drafting or reviewing content.

## Workflow

1. **Establish reader and purpose.** Identify the reader's situation, assumed experience, and the question the page must answer. Do not assume every document is for beginners or external users. Internal engineers and AI coding agents are legitimate readers.
2. **Classify using the compass.** Decide whether the content primarily supports *action* or *cognition*, and *learning/acquisition* or *work/application*. The resulting quadrant selects tutorial, how-to, reference, or explanation. If the user specifies a type, honour it and point out only substantive mismatches.
3. **Inspect the source of truth.** Read relevant repository code, contracts, registrations, tests, existing docs, and instructions before making claims. Trace messaging/persistence behaviour across boundaries when needed. Do not infer behaviour from a filename or design aspiration. Mark unknown or unverified details clearly; never manufacture APIs or guarantees.
4. **Choose scope.** Set one reader need and one coherent subject per document. Split genuinely different reader needs into linked pages rather than mixing them. Do not split into tiny pages solely to enforce purity.
5. **Draft according to the type.** Read the matching guide: [tutorials.md](references/tutorials.md), [how-to-guides.md](references/how-to-guides.md), [reference.md](references/reference.md), or [explanation.md](references/explanation.md). Follow its structure and avoid its failure modes.
6. **Add purposeful links.** Link to other types for material useful to the reader but not suited to the current page. Links are supplements, not substitutes for the page's core job.
7. **Review.** Apply [review-checklist.md](references/review-checklist.md); check links, code snippets, accuracy, prerequisites, contract identity, version sensitivity, and whether a reader can actually use the result.
8. **Report accurately.** State what files were created/changed, why each belongs to its type, which facts were verified, and which were not. Do not claim tests, execution, or compatibility checks that were not performed.

## Quick compass

| Content | Reader need | Document |
| --- | --- | --- |
| Practical action | Acquire skill through guided experience | Tutorial |
| Practical action | Accomplish a real task | How-to guide |
| Factual knowledge | Look up accurate information while working | Reference |
| Conceptual knowledge | Deepen understanding | Explanation |

A page titled “How X works” may be **reference** if it precisely describes execution, or **explanation** if it discusses reasons and relationships. Classify by reader purpose, not title alone.

## Repository guidance

- Place project documentation in the repository that owns the implementation. A consuming repository should link to a submodule's authoritative library documentation instead of copying it.
- For a modular library, describe API contracts and observable/current behaviour in reference; explain reasons for design decisions in explanation. Examples: `inbox-admission.md` (reference) versus `why-admission-is-independent.md` (explanation).
- Coding standards, repository rules, ADR records, and Copilot instructions are **governance** documents. Do not force them into a Diátaxis quadrant. They may link to reference/explanation pages.
- Don't assume all four types need to exist from day one; do not create empty directories or placeholder documents just for symmetry.
- Distinguish **implemented**, **intended**, **proposed**, and **unverified** behaviour. Never promote an implementation limitation into a permanent coding rule without an explicit decision.
- Preserve the user's preferred terminology, style, and document paths unless changes are justified.

## When reorganising an existing document

Identify passages serving different reader needs. Recommend or perform targeted moves, preserving facts and references. A mixed page isn't automatically wrong: short context and links can support its primary purpose. Avoid duplicating authoritative facts across pages; link instead.

## Further reading

- Official framework: https://diataxis.fr/
- Overview: https://diataxis.fr/start-here/
- Compass: https://diataxis.fr/compass/
- Map: https://diataxis.fr/map/

This skill is a practical adaptation of Diátaxis, not a reproduction of its original text.
