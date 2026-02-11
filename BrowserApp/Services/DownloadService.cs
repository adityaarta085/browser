using BrowserApp.Core;

namespace BrowserApp.Services;

public sealed class DownloadService(IStoragePathProvider pathProvider) : IDownloadService
{
    private string FilePath => Path.Combine(pathProvider.AppDataDirectory, "downloads.json");

    public async Task<DownloadItem> QueueAsync(string url, string targetPath, CancellationToken cancellationToken = default)
    {
        var downloads = (await GetAllAsync(cancellationToken)).ToList();
        var item = new DownloadItem(Guid.NewGuid(), url, targetPath, DateTimeOffset.UtcNow, "Queued");
        downloads.Insert(0, item);
        await JsonFileStore.WriteAsync(FilePath, downloads, cancellationToken);
        return item;
    }

    public async Task<IReadOnlyCollection<DownloadItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await JsonFileStore.ReadAsync(FilePath, Array.Empty<DownloadItem>(), cancellationToken);
    }
}
