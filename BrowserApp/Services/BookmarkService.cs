using BrowserApp.Core;

namespace BrowserApp.Services;

public sealed class BookmarkService(IStoragePathProvider pathProvider) : IBookmarkService
{
    private string FilePath => Path.Combine(pathProvider.AppDataDirectory, "bookmarks.json");

    public async Task<IReadOnlyCollection<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await JsonFileStore.ReadAsync(FilePath, Array.Empty<Bookmark>(), cancellationToken);
    }

    public async Task AddAsync(string title, string url, CancellationToken cancellationToken = default)
    {
        var bookmarks = (await GetAllAsync(cancellationToken)).ToList();
        bookmarks.Add(new Bookmark(Guid.NewGuid(), title, url, DateTimeOffset.UtcNow));
        await JsonFileStore.WriteAsync(FilePath, bookmarks, cancellationToken);
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bookmarks = (await GetAllAsync(cancellationToken)).Where(x => x.Id != id).ToList();
        await JsonFileStore.WriteAsync(FilePath, bookmarks, cancellationToken);
    }
}
