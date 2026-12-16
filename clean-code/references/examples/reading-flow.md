# Worked Example — Make the Main Path Visible

The examples in this skill use pseudocode. Translate the operations into the project's actual conventions; the notation is not an implementation standard.

## Original

```text
archive(document):
    if not document.locked:
        if document.complete:
            archiveStore.save(document)
            return true
    return false
```

## Candidate

```text
archive(document):
    if document.locked or not document.complete:
        return false

    archiveStore.save(document)

    return true
```

## Decision

Both implementations can satisfy SLAP: the conditions and effect express the archive operation directly. Prefer the guard-clause candidate for its visible main path; this choice is not itself a mandatory extraction rule. Keep short-circuit evaluation: do not inspect completeness when the document is locked. The save, return values and error propagation are unchanged. No helper or additional type is needed.

## Contextual naming and subordinate state

Assume an existing catalog import parses a supported document, records a changed price and updates a search index only if the price changed. The change flag is not consumed by the caller; failures propagate unchanged. The catalog entry is already loaded. This fragment mixes price-change mechanics with orchestration:

```text
importEntry(entry, document):
    priceBeforeImport = entry.price
    importedPrice = parsePrice(document)
    priceUpdated = priceBeforeImport != importedPrice
    if priceUpdated:
        entry.price = importedPrice
        searchIndex.refresh(entry)

    archiveStore.save(document)
```

A cohesive subordinate price-update operation can own the comparison and mutation while the caller retains the meaningful indexing decision:

```text
importEntry(entry, document):
    price = parsePrice(document)

    if updatePrice(entry, price):
        searchIndex.refresh(entry)

    archiveStore.save(document)

updatePrice(entry, price):
    if entry.price == price:
        return false

    entry.price = price

    return true
```

Assume `entry.price` is an ordinary stable value, parsing neither observes nor changes it, and equality and inequality are complementary. Under those assumptions, the change flag need not be stored and the price snapshot need not survive parsing. If parsing can affect the entry, preserve the original snapshot and evaluation order instead. The caller still owns the index and archive effects; the update owns the comparison and mutation. No extra result type is needed. Where both old and new values really are needed, `previousPrice` and `price` can be accurate names within a focused operation. A boolean representing a change must not be named as though it were the object changed.

Within one scope, `with archiveGate.acquire(document.id) as lease` already identifies the lease's purpose. Qualify the name when multiple leases need to be distinguished; never shorten a necessary resource lifetime to remove a name.

Use [readability](../readability.md) to assess the actual caller.
