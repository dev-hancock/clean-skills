# Worked Example — Separate Recovery from Error Policy

Assume the existing writer contract requires recovery before error classification, with cleanup exceptions retaining their original precedence. Cleanup and notification can fail. This constraint illustrates a behaviour-preserving refactor, not a recommendation to mask the original error in new code. The arguments are stable local references.

## Non-compliant: embedded recovery mechanics

```text
try:
    await writer.flush(cancellation)
catch error:
    currentWriter = none
    try:
        writer.dispose()
    finally:
        closed.trySignal()

    if error is cancellation and cancellation was requested:
        rethrow original error
    raise WriteFailed(error)
```

## Compliant: recovery is a named subordinate operation

```text
try:
    await writer.flush(cancellation)
catch error:
    invalidateWriter(writer, closed)

    if error is cancellation and cancellation was requested:
        rethrow original error
    raise WriteFailed(error)

invalidateWriter(writer, closed):
    currentWriter = none
    try:
        writer.dispose()
    finally:
        closed.trySignal()
```

The caller owns error classification; the helper owns invalidation, disposal and notification. These are distinct levels, not a preference about method length. Preserve the enclosing synchronisation boundary, notification attempt and disposal-error precedence. Do not move cancellation handling ahead of cleanup.

## Shared subordinate behaviour, independent failure policies

Assume two existing delivery operations use the same transport acknowledgement rule but different failure contracts. The recovery path translates failures; status delivery propagates them directly. Their rejection descriptions differ.

```text
sendWork(connection, message, cancellation):
    try:
        await sendAndValidate(connection, message, "Work", cancellation)
    catch error:
        recoverConnection(connection)
        raise DeliveryFailed(error)

sendStatus(connection, status, cancellation):
    message = createStatusMessage(status)

    await sendAndValidate(connection, message, "Status", cancellation)

sendAndValidate(connection, message, description, cancellation):
    receipt = await connection.send(message, cancellation)
    if not receipt.accepted:
        raise Rejected(description, receipt.reason)
```

Execution and acknowledgement validation share one authoritative implementation. The distinct recovery and propagation policies remain with their callers. Assume the illustrated catch contract covers the same failures, including cancellation, as before; do not adopt it as a general cancellation policy. If acknowledgement meanings differ, do not merge them merely because their syntax matches.

See [reliability](../reliability.md) and [readability](../readability.md).
