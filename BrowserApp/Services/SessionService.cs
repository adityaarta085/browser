using BrowserApp.Core;

namespace BrowserApp.Services;

public sealed class SessionService(IStoragePathProvider pathProvider) : ISessionService
{
    private string FilePath => Path.Combine(pathProvider.AppDataDirectory, "session.json");

    public Task SaveAsync(BrowserSession session, CancellationToken cancellationToken = default)
    {
        return JsonFileStore.WriteAsync(FilePath, session, cancellationToken);
    }

    public async Task<BrowserSession?> RestoreAsync(CancellationToken cancellationToken = default)
    {
        return await JsonFileStore.ReadAsync<BrowserSession?>(FilePath, null, cancellationToken);
    }
}
