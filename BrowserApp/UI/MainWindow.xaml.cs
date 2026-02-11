using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BrowserApp.Core;
using BrowserApp.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Web.WebView2.Wpf;

namespace BrowserApp.UI;

public partial class MainWindow : Window
{
    private readonly IHistoryService _history;
    private readonly IBookmarkService _bookmarks;
    private readonly ISessionService _session;
    private readonly IUrlParser _urlParser;
    private readonly ObservableCollection<BrowserTab> _openTabs = [];

    public MainWindow(IHistoryService history, IBookmarkService bookmarks, ISessionService session, IUrlParser urlParser)
    {
        InitializeComponent();
        _history = history;
        _bookmarks = bookmarks;
        _session = session;
        _urlParser = urlParser;
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var restored = await _session.RestoreAsync();
        if (restored is { OpenTabs.Count: > 0 })
        {
            foreach (var tab in restored.OpenTabs)
            {
                await AddTabAsync(tab.Url, tab.IsPrivate);
            }
        }
        else
        {
            await AddTabAsync("https://www.bing.com", false);
        }
    }

    private async void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        await _session.SaveAsync(new BrowserSession(_openTabs.ToArray(), DateTimeOffset.UtcNow));
    }

    private async Task AddTabAsync(string initialUrl, bool isPrivate)
    {
        var webView = new WebView2();
        var engine = new WebView2BrowserEngine(_urlParser);
        await engine.InitializeAsync(webView, isPrivate);

        var tabModel = new BrowserTab(Guid.NewGuid(), "New Tab", initialUrl, isPrivate);
        _openTabs.Add(tabModel);

        var tab = new TabItem
        {
            Header = isPrivate ? "Private" : "New Tab",
            Content = webView,
            Tag = tabModel.Id
        };

        webView.NavigationCompleted += async (_, args) =>
        {
            if (args.IsSuccess)
            {
                var title = webView.CoreWebView2.DocumentTitle;
                tab.Header = string.IsNullOrWhiteSpace(title) ? "Tab" : title[..Math.Min(24, title.Length)];
                StatusText.Text = webView.Source?.ToString() ?? "";
                AddressBar.Text = webView.Source?.ToString() ?? "";
                await _history.RecordVisitAsync(title, AddressBar.Text);
            }
        };

        Tabs.Items.Add(tab);
        Tabs.SelectedItem = tab;
        engine.Navigate(webView, initialUrl);
    }

    private WebView2? CurrentWebView() => (Tabs.SelectedItem as TabItem)?.Content as WebView2;

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        var webView = CurrentWebView();
        if (webView?.CoreWebView2.CanGoBack == true) webView.CoreWebView2.GoBack();
    }

    private void ForwardButton_Click(object sender, RoutedEventArgs e)
    {
        var webView = CurrentWebView();
        if (webView?.CoreWebView2.CanGoForward == true) webView.CoreWebView2.GoForward();
    }

    private void ReloadButton_Click(object sender, RoutedEventArgs e)
    {
        CurrentWebView()?.CoreWebView2.Reload();
    }

    private async void NewTabButton_Click(object sender, RoutedEventArgs e)
    {
        await AddTabAsync("https://www.bing.com", false);
    }

    private async void IncognitoButton_Click(object sender, RoutedEventArgs e)
    {
        await AddTabAsync("https://www.bing.com", true);
    }

    private async void BookmarkButton_Click(object sender, RoutedEventArgs e)
    {
        var currentUrl = CurrentWebView()?.Source?.ToString();
        if (!string.IsNullOrWhiteSpace(currentUrl))
        {
            await _bookmarks.AddAsync(CurrentWebView()?.CoreWebView2.DocumentTitle ?? currentUrl, currentUrl);
            StatusText.Text = "Bookmarked";
        }
    }

    private void AddressBar_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            var webView = CurrentWebView();
            if (webView?.CoreWebView2 != null)
            {
                webView.CoreWebView2.Navigate(_urlParser.Normalize(AddressBar.Text));
            }
        }
    }
}
