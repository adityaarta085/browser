using BrowserApp.Core;

namespace BrowserApp.Services;

public sealed class StoragePathProvider : IStoragePathProvider
{
    public string AppDataDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrowserApp");
}
