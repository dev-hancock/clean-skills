# Worked Example — Successive Refinement of a Complete Operation

Language-neutral calibration, not a template. Assume an existing import operation, exclusive gate, store and cleanup collaborators. The job ID is stable and effect-free. Rows are materialised eagerly. The clock is read only if the cancellation flag is false. The existing contract requires cleanup errors to propagate before wrapping the insert error; this is a behaviour-preservation constraint, not a general recommendation to mask failures.

## Non-compliant: mixed abstraction levels

```text
import(job, cancellation):
    await gate.acquire(cancellation)
    try:
        if job.cancelled or job.deadline <= clock.now():
            return false

        rows = materialize:
            for each line in job.lines:
                if line is not blank:
                    yield ImportRow(job.id, trim(line))

        try:
            await store.insert(rows, cancellation)
            return true
        catch error:
            pending.remove(job.id)
            try:
                reservations.release(job.id)
            finally:
                completion.notifyFailure(job.id)
            raise ImportFailed(job.id, error)
    finally:
        gate.release()
```

The orchestration embeds eligibility calculation, row construction and failed-import cleanup mechanics. These distinct subordinate responsibilities are not at the same level as inserting and returning an outcome.

## Partial refinement — still non-compliant

```text
import(job, cancellation):
    await gate.acquire(cancellation)
    try:
        if job.cancelled or job.deadline <= clock.now():
            return false

        rows = materialize:
            for each line in job.lines:
                if line is not blank:
                    yield ImportRow(job.id, trim(line))

        try:
            await store.insert(rows, cancellation)
            return true
        catch error:
            releaseFailedImport(job.id)
            raise ImportFailed(job.id, error)
    finally:
        gate.release()
```

The cleanup helper (defined below) is meaningful, but eligibility calculation and row construction remain inline. One correct extraction does not establish SLAP compliance.

## Compliant refinement

```text
import(job, cancellation):
    await gate.acquire(cancellation)
    try:
        if shouldSkip(job):
            return false

        rows = createImportRows(job)

        try:
            await store.insert(rows, cancellation)

            return true
        catch error:
            releaseFailedImport(job.id)

            raise ImportFailed(job.id, error)
    finally:
        gate.release()

shouldSkip(job):
    return job.cancelled or job.deadline <= clock.now()

createImportRows(job):
    return materialize:
        for each line in job.lines:
            if line is not blank:
                yield ImportRow(job.id, trim(line))

releaseFailedImport(jobId):
    pending.remove(jobId)
    try:
        reservations.release(jobId)
    finally:
        completion.notifyFailure(jobId)
```

The owner directly exposes eligibility, preparation, persistence, recovery and outcome. Each helper implements a distinct subordinate responsibility. The eligibility decision itself, gate lifetime and failure policy remain visible. Single-caller helpers are sufficient; no new type is needed. The exact decomposition is not mandatory when another structure meets the same rules. Local names (`rows`, `error`) derive meaning from their owning scope; qualifiers are needed only when they convey a distinction. Whitespace separates eligibility, construction, execution and outcome without fragmenting cohesive cleanup.

## Non-compliant alternative — relocated orchestration

```text
import(job, cancellation):
    await gate.acquire(cancellation)
    try:
        return await importWithinGate(job, cancellation)
    finally:
        gate.release()

importWithinGate(job, cancellation):
    if shouldSkip(job):
        return false

    rows = createImportRows(job)

    try:
        await store.insert(rows, cancellation)
        return true
    catch error:
        releaseFailedImport(job.id)
        raise ImportFailed(job.id, error)
```

Assume the helpers are unchanged from the compliant example and `importWithinGate` has no independent contract, callers or execution policy. The additional layer hides the primary sequence without adding a distinct responsibility. Retain the sequence in its owner. Do not wrap the insert or return values simply to add names.

## Legitimate nested orchestration

```text
importBatch(jobs, cancellation):
    outcomes = []
    for each job in jobs:
        outcomes.add(await import(job, cancellation))
    return outcomes
```

Assuming the established batch contract processes sequentially and stops on error, batch coordination and individual import are different operations. Neither merely relocates the other's responsibility. Each job retains its own gate lifetime. This is not a proposed feature for the single-import operation.

## Behavioural checks

- The clock is read only when needed. Rows are fully constructed before the inner try; no lazy evaluation is introduced.
- Cancellation reaches the same operations; the gate encloses the same work and is released only after acquisition.
- Removal precedes reservation release; notification is attempted even if release fails. Cleanup failure retains its established precedence; wrapping occurs only after successful cleanup.
- No new error or cancellation policy is introduced.

The mixed levels and relocated sequence are structural violations under the stated assumptions. Tests establish behavioural evidence, not the structural classification. The examples are illustrative and unexecuted.

See [readability](../readability.md).
