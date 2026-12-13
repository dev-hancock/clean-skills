# Documentation review checklist

## Correct purpose

- [ ] The document has one principal reader need and correct quadrant.
- [ ] Each substantial section serves that need; misplaced material is moved or linked.
- [ ] Title, opening paragraph, and structure match the reader's question.

## Evidence and trust

- [ ] Source code, API signatures, tests, or authoritative decisions support technical claims.
- [ ] Distinctions among implemented, intended, proposed, and unverified are preserved.
- [ ] Contracts, identifiers, message formats, defaults, options, and package names match the repository.
- [ ] Claims about durability, idempotency, ordering, transactions, failure, and retries are precise.
- [ ] No false assurance about executed examples, tests, provider support, or operational safety.

## Usefulness

- [ ] Tutorial: guided, achievable, complete experience with visible checkpoints.
- [ ] How-to: a real task is executable, with task-relevant prerequisites and verification.
- [ ] Reference: facts can be located quickly, with consistent structure and limitations.
- [ ] Explanation: context, causal relationships, and trade-offs deepen understanding.
- [ ] Cross-links point to useful adjacent content and use valid relative paths.
- [ ] No needless duplication or empty placeholder directories.

## Maintenance

- [ ] Document location respects repository ownership and submodule boundaries.
- [ ] Version-sensitive claims can be updated when the implementation changes.
- [ ] Normative governance docs are not confused with descriptive reference material.
- [ ] Changes to contracts also update the authoritative docs for those contracts.

## Reviewer output

When reviewing instead of writing, report: document type and intended reader; highest-impact category leaks; inaccuracies or unverified claims; exact sections to move/rewrite; and a concise prioritised action plan. Do not rewrite all content if a targeted correction is sufficient.
