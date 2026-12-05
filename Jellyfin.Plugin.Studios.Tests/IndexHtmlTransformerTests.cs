using Jellyfin.Plugin.Studios.Injection;
using Xunit;

namespace Jellyfin.Plugin.Studios.Tests;

public class IndexHtmlTransformerTests
{
    [Fact]
    public void Inject_AddsScriptTagBeforeBodyClose()
    {
        const string html = "<html><head></head><body><div id=\"app\"></div></body></html>";
        var result = IndexHtmlTransformer.Inject(html);

        Assert.Contains(IndexHtmlTransformer.ScriptTag, result);
        Assert.Contains(IndexHtmlTransformer.Marker, result);
        Assert.True(result.IndexOf(IndexHtmlTransformer.ScriptTag, StringComparison.Ordinal)
            < result.IndexOf("</body>", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Inject_IsIdempotent()
    {
        const string html = "<html><body></body></html>";
        var once = IndexHtmlTransformer.Inject(html);
        var twice = IndexHtmlTransformer.Inject(once);
        Assert.Equal(once, twice);
    }

    [Fact]
    public void Inject_AppendsWhenNoBodyTag()
    {
        var result = IndexHtmlTransformer.Inject("<html>");
        Assert.EndsWith(IndexHtmlTransformer.ScriptTag + "\n", result);
    }

    [Fact]
    public void Transform_CallbackMatchesInject()
    {
        const string html = "<html><body></body></html>";
        var viaCallback = IndexHtmlTransformer.Transform(new IndexHtmlTransformRequest { contents = html });
        Assert.Equal(IndexHtmlTransformer.Inject(html), viaCallback);
    }
}
