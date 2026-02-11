namespace BrowserApp.Core;

public sealed record BrowserTab(Guid Id, string Title, string Url, bool IsPrivate = false);

public sealed record Bookmark(Guid Id, string Title, string Url, DateTimeOffset CreatedAt);

public sealed record HistoryEntry(Guid Id, string Title, string Url, DateTimeOffset VisitedAt);

public sealed record DownloadItem(Guid Id, string Url, string TargetPath, DateTimeOffset StartedAt, string Status);

public sealed record BrowserSession(IReadOnlyList<BrowserTab> OpenTabs, DateTimeOffset SavedAt);
