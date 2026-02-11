using System.Text.RegularExpressions;

namespace BrowserApp.Core;

public sealed partial class UrlParser : IUrlParser
{
    [GeneratedRegex(@"^https?://", RegexOptions.IgnoreCase)]
    private static partial Regex HttpRegex();

    public string Normalize(string rawInput)
    {
        var value = rawInput.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return "https://www.bing.com";
        }

        if (HttpRegex().IsMatch(value) && Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            return uri.AbsoluteUri;
        }

        if (Uri.TryCreate($"https://{value}", UriKind.Absolute, out var withScheme)
            && withScheme.Host.Contains('.'))
        {
            return withScheme.AbsoluteUri;
        }

        return $"https://www.bing.com/search?q={Uri.EscapeDataString(value)}";
    }
}
