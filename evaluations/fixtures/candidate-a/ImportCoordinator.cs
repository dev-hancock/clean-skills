using System;
using System.Collections.Generic;
using System.Linq;

namespace ReviewFixture;

public sealed record ImportRow(string Key, string Value, bool Enabled);
public sealed record ImportBatch(DateTimeOffset ExpiresAt, IReadOnlyList<ImportRow> Rows);
public sealed record ImportResult(int Accepted, bool Succeeded);

public interface IImportDestination
{
    bool IsAvailable { get; }
    ImportResult Write(IReadOnlyDictionary<string, string> values);
    void Invalidate();
}

public sealed class ImportCoordinator(IImportDestination destination, TimeProvider time)
{
    public bool Import(ImportBatch batch)
    {
        if (!destination.IsAvailable)
        {
            throw new InvalidOperationException("Destination unavailable.");
        }

        if (batch.ExpiresAt <= time.GetUtcNow() || batch.Rows.Count == 0 ||
            batch.Rows.Any(row => row.Enabled && string.IsNullOrWhiteSpace(row.Key)))
        {
            return false;
        }

        var values = batch.Rows.Where(row => row.Enabled)
            .GroupBy(row => row.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Last().Value, StringComparer.Ordinal);

        if (values.Count == 0)
        {
            return false;
        }

        try
        {
            var result = destination.Write(values);
            if (!result.Succeeded || result.Accepted != values.Count)
            {
                throw new InvalidOperationException("Import was incomplete.");
            }

            return true;
        }
        catch
        {
            destination.Invalidate();
            throw;
        }
    }
}
