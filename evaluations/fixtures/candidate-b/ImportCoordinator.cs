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
        RequireAvailableDestination();

        if (!CanImport(batch))
        {
            return false;
        }

        var values = SelectEnabledValues(batch.Rows);
        if (values.Count == 0)
        {
            return false;
        }

        WriteCompleteImport(values);
        return true;
    }

    private void RequireAvailableDestination()
    {
        if (!destination.IsAvailable)
        {
            throw new InvalidOperationException("Destination unavailable.");
        }
    }

    private bool CanImport(ImportBatch batch) =>
        batch.ExpiresAt > time.GetUtcNow() && batch.Rows.Count != 0 &&
        batch.Rows.All(row => !row.Enabled || !string.IsNullOrWhiteSpace(row.Key));

    private static Dictionary<string, string> SelectEnabledValues(IReadOnlyList<ImportRow> rows) =>
        rows.Where(row => row.Enabled)
            .GroupBy(row => row.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Last().Value, StringComparer.Ordinal);

    private void WriteCompleteImport(IReadOnlyDictionary<string, string> values)
    {
        try
        {
            var result = destination.Write(values);
            if (!result.Succeeded || result.Accepted != values.Count)
            {
                throw new InvalidOperationException("Import was incomplete.");
            }
        }
        catch
        {
            destination.Invalidate();
            throw;
        }
    }
}
