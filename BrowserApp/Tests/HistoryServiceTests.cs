using BrowserApp.Core;
using BrowserApp.Services;

namespace BrowserApp.Tests;

public class HistoryServiceTests
{
    [Fact]
    public async Task RecordVisitAndQuery_ReturnsSavedEntry()
    {
        var root = Path.Combine(Path.GetTempPath(), "browser-app-tests", Guid.NewGuid().ToString("N"));
        var provider = new FakeStoragePathProvider(root);
        var history = new HistoryService(provider);

        await history.RecordVisitAsync("OpenAI", "https://openai.com");

        var entries = await history.QueryAsync("openai");
        Assert.Single(entries);
    }

    private sealed class FakeStoragePathProvider(string root) : IStoragePathProvider
    {
        public string AppDataDirectory { get; } = root;
    }
}
