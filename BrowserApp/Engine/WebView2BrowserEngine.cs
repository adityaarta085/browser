using BrowserApp.Core;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace BrowserApp.Engine;

public sealed class WebView2BrowserEngine
{
    private readonly IUrlParser _urlParser;

    public WebView2BrowserEngine(IUrlParser urlParser)
    {
        _urlParser = urlParser;
    }

    public async Task InitializeAsync(WebView2 webView, bool isPrivate, CancellationToken cancellationToken = default)
    {
        var userDataFolder = isPrivate ? null : Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BrowserApp",
            "WebView2");

        var options = new CoreWebView2EnvironmentOptions("--disable-features=msSmartScreenProtection");
        var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder, options);
        await webView.EnsureCoreWebView2Async(env);

        webView.CoreWebView2.NewWindowRequested += (_, args) =>
        {
            args.Handled = true; // basic popup blocking
        };

        webView.CoreWebView2.Settings.AreDevToolsEnabled = true;
        webView.CoreWebView2.Settings.IsGeneralAutofillEnabled = true;
        webView.CoreWebView2.Settings.IsPasswordAutosaveEnabled = false;
        webView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = true;

        webView.CoreWebView2.NavigationStarting += (_, args) =>
        {
            if (!args.Uri.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                && !args.Uri.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
            {
                var secure = _urlParser.Normalize(args.Uri);
                if (secure.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    args.Cancel = true;
                    webView.CoreWebView2.Navigate(secure);
                }
            }
        };
    }

    public void Navigate(WebView2 webView, string raw)
    {
        var target = _urlParser.Normalize(raw);
        webView.CoreWebView2.Navigate(target);
    }

    public Task ClearBrowsingDataAsync(WebView2 webView)
    {
        return webView.CoreWebView2.Profile.ClearBrowsingDataAsync();
    }
}
