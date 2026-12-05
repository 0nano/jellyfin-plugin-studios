namespace Jellyfin.Plugin.Studios.Injection;

/// <summary>
/// Payload received by the File Transformation plugin callback. The property
/// name matches the lowercase "contents" field of the JSON payload sent by
/// the File Transformation plugin.
/// </summary>
public class IndexHtmlTransformRequest
{
    /// <summary>
    /// Gets or sets the original file contents.
    /// </summary>
    public string contents { get; set; } = string.Empty;
}

/// <summary>
/// Injects the plugin script tag into the web client index.html. Used both as
/// a File Transformation callback and for the direct file fallback.
/// </summary>
public static class IndexHtmlTransformer
{
    /// <summary>
    /// Marker comment making the injection idempotent.
    /// </summary>
    public const string Marker = "jellyfin-plugin-studios";

    /// <summary>
    /// The script tag loading the home page section script.
    /// </summary>
    public const string ScriptTag = "<script src=\"/Studios/web/studios.js\" defer></script>";

    /// <summary>
    /// Callback invoked by the File Transformation plugin when present.
    /// </summary>
    /// <param name="request">The original file contents.</param>
    /// <returns>The transformed HTML.</returns>
    public static string Transform(IndexHtmlTransformRequest request) => Inject(request?.contents ?? string.Empty);

    /// <summary>
    /// Inserts the script tag into the given HTML if not already present.
    /// </summary>
    /// <param name="html">The original index.html contents.</param>
    /// <returns>The HTML with the script tag injected.</returns>
    public static string Inject(string html)
    {
        if (string.IsNullOrEmpty(html) || html.Contains(Marker, StringComparison.Ordinal))
        {
            return html;
        }

        var injection = $"<!-- {Marker} -->\n{ScriptTag}\n";
        var bodyClose = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        return bodyClose >= 0
            ? html.Insert(bodyClose, injection)
            : html + injection;
    }
}
