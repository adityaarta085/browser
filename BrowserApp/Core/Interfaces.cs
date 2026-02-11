namespace BrowserApp.Core;

public interface IUrlParser
{
    string Normalize(string rawInput);
}

public interface IBookmarkService
{
    Task<IReadOnlyCollection<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(string title, string url, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface IHistoryService
{
    Task RecordVisitAsync(string title, string url, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HistoryEntry>> QueryAsync(string? contains = null, CancellationToken cancellationToken = default);
}

public interface IDownloadService
{
    Task<DownloadItem> QueueAsync(string url, string targetPath, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DownloadItem>> GetAllAsync(CancellationToken cancellationToken = default);
}

public interface ISessionService
{
    Task SaveAsync(BrowserSession session, CancellationToken cancellationToken = default);
    Task<BrowserSession?> RestoreAsync(CancellationToken cancellationToken = default);
}

public interface IStoragePathProvider
{
    string AppDataDirectory { get; }
}
