# Worked Example — Responsibility Determines Abstraction

Method-level separation does not require another type, interface or dependency. A distinct subordinate responsibility at a lower abstraction level must be encapsulated; a simple operation already at the owner's level does not need another name.

## Non-compliant: completion mixed with cleanup mechanics

```text
complete(order):
    receipt = Receipt(order.id, order.total)
    activeOrders.remove(order.id)
    try:
        allocations.release(order.id)
    finally:
        completion.notify(order.id)
    return receipt
```

## Compliant: completion owns the result, cleanup owns its mechanics

```text
complete(order):
    receipt = Receipt(order.id, order.total)

    releaseCompletedOrder(order)

    return receipt

releaseCompletedOrder(order):
    activeOrders.remove(order.id)
    try:
        allocations.release(order.id)
    finally:
        completion.notify(order.id)
```

Receipt construction is a direct, meaningful operation. Cleanup has a distinct responsibility at a lower level. This is mandatory SLAP separation under the stated context, not a requirement for more methods everywhere. Receipt construction occurs first; removal stays outside the inner try; notification is attempted even if release fails. Preserve error propagation and synchronisation. No additional type is needed, even with one caller.

## Small subordinate responsibility: resolve a supported reader

Assume document conversion already requires resolving a supported reader before checking the empty-document outcome. The format lookup is pure; absence and disabled readers produce the same established failure. No new provider or configuration is needed.

Non-compliant:

```text
convert(document):
    reader = readers.find(document.format)
    if reader is absent or not reader.enabled:
        raise UnsupportedFormat(document.format)

    if document.isEmpty:
        return skipped

    records = reader.parse(document)
    return createResult(records)
```

Compliant:

```text
convert(document):
    reader = getSupportedReader(document.format)

    if document.isEmpty:
        return skipped

    records = reader.parse(document)
    return createResult(records)

getSupportedReader(format):
    reader = readers.find(format)
    if reader is absent or not reader.enabled:
        raise UnsupportedFormat(format)
    return reader
```

The helper's contract is to obtain a usable reader or report the established error; the caller should not implement its resolution mechanics. Its few statements and single caller do not exempt it from SLAP. The simple empty-document decision stays visible, and lookup still precedes it. The existing parse and result-construction operations need no forwarding wrappers. If lookup were already an intention-revealing operation with the same contract, use it directly.

## Already compliant: direct state transition

```text
activate(lease):
    with exclusive gate:
        activeLease = lease
        activeVersion = lease.version
```

Rejected alternative:

```text
activate(lease):
    with exclusive gate:
        setActiveLease(lease)

setActiveLease(lease):
    activeLease = lease
    activeVersion = lease.version
```

Assume activation has no other stages, and the helper has no distinct invariant, consumers or contract. The two assignments are the whole state transition. Moving them hides the effects without adding a responsibility. Retain the direct implementation. If several operations genuinely share an invariant for updating the pair, a named authoritative transition could be warranted instead.

## Preserve resource ownership

Do not move an acquire-and-release scope into a helper that returns an already released resource. A helper returning a live resource must make its owner and failure cleanup clear. Leave lifetime management visible at the owner.

See [abstraction decisions](../abstraction-decisions.md) and [reading flow](../../../clean-code/references/readability.md).
