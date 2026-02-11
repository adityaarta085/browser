using BrowserApp.Core;

namespace BrowserApp.Services;

public sealed class HistoryService(IStoragePathProvider pathProvider) : IHistoryService
{
    private string FilePath => Path.Combine(pathProvider.AppDataDirectory, "history.json");

    public async Task RecordVisitAsync(string title, string url, CancellationToken cancellationToken = default)
    {
        var entries = (await QueryAsync(null, cancellationToken)).ToList();
        entries.Insert(0, new HistoryEntry(Guid.NewGuid(), title, url, DateTimeOffset.UtcNow));
        var limited = entries.Take(3000).ToList();
        await JsonFileStore.WriteAsync(FilePath, limited, cancellationToken);
    }

    public async Task<IReadOnlyCollection<HistoryEntry>> QueryAsync(string? contains = null, CancellationToken cancellationToken = default)
    {
        var entries = await JsonFileStore.ReadAsync(FilePath, Array.Empty<HistoryEntry>(), cancellationToken);
        return string.IsNullOrWhiteSpace(contains)
            ? entries
            : entries.Where(x => x.Url.Contains(contains, StringComparison.OrdinalIgnoreCase)
                              || x.Title.Contains(contains, StringComparison.OrdinalIgnoreCase)).ToArray();
    }
}
