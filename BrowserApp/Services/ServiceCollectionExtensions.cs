using BrowserApp.Core;
using Microsoft.Extensions.DependencyInjection;

namespace BrowserApp.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBrowserServices(this IServiceCollection services)
    {
        services.AddSingleton<IStoragePathProvider, StoragePathProvider>();
        services.AddSingleton<IUrlParser, UrlParser>();
        services.AddSingleton<IBookmarkService, BookmarkService>();
        services.AddSingleton<IHistoryService, HistoryService>();
        services.AddSingleton<IDownloadService, DownloadService>();
        services.AddSingleton<ISessionService, SessionService>();
        return services;
    }
}
