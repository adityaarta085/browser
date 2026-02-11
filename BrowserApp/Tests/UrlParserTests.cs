using BrowserApp.Core;

namespace BrowserApp.Tests;

public class UrlParserTests
{
    private readonly UrlParser _parser = new();

    [Theory]
    [InlineData("example.com", "https://example.com/")]
    [InlineData("https://openai.com", "https://openai.com/")]
    public void Normalize_ParsesUrls(string input, string expected)
    {
        var result = _parser.Normalize(input);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Normalize_ConvertsSearchTerms()
    {
        var result = _parser.Normalize("best chromium browser");
        Assert.StartsWith("https://www.bing.com/search?q=", result);
    }
}
