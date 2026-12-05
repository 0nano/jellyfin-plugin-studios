using Jellyfin.Plugin.Studios.Studios;

namespace Jellyfin.Plugin.Studios.Configuration;

/// <summary>
/// A single studio entry in the plugin configuration.
/// </summary>
public class StudioDefinition
{
    /// <summary>
    /// Gets or sets the display name of the studio, shown on the card.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the metadata patterns used to link movies and series to
    /// this studio. Several variations of the studio name can be provided,
    /// separated by ';' (e.g. "Disney;Walt Disney Pictures").
    /// </summary>
    public string Patterns { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the background color of the card logo (hex, e.g. "#113CCF").
    /// </summary>
    public string LogoColor { get; set; } = "#3f3f3f";

    /// <summary>
    /// Gets or sets the text displayed on the card logo. When empty, initials
    /// are derived from <see cref="Name"/>.
    /// </summary>
    public string LogoText { get; set; } = string.Empty;

    /// <summary>
    /// Gets the stable identifier of this studio, derived from its name.
    /// </summary>
    /// <returns>The stable GUID of the studio.</returns>
    public Guid GetStableId() => StudioMatcher.StableIdFor(Name);

    /// <summary>
    /// Gets the text displayed on the card logo.
    /// </summary>
    /// <returns>The configured logo text or initials derived from the name.</returns>
    public string GetLogoText() => string.IsNullOrWhiteSpace(LogoText) ? StudioMatcher.InitialsFor(Name) : LogoText;
}
