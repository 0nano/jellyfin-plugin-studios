using MediaBrowser.Model.Dto;

namespace Jellyfin.Plugin.Studios.Models;

/// <summary>
/// A studio card as displayed on the home page.
/// </summary>
public class StudioDto
{
    /// <summary>
    /// Gets or sets the stable identifier of the studio.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the studio.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the background color of the card logo.
    /// </summary>
    public string LogoColor { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text displayed on the card logo.
    /// </summary>
    public string LogoText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of matching movies in the library.
    /// </summary>
    public int MovieCount { get; set; }

    /// <summary>
    /// Gets or sets the number of matching series in the library.
    /// </summary>
    public int SeriesCount { get; set; }
}

/// <summary>
/// The list of studio cards returned to the home page.
/// </summary>
public class StudiosOverviewDto
{
    /// <summary>
    /// Gets or sets a value indicating whether the section is enabled.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the studio cards.
    /// </summary>
    public List<StudioDto> Studios { get; set; } = [];
}

/// <summary>
/// The detail of one studio: its matching movies and series, separated.
/// </summary>
public class StudioDetailsDto
{
    /// <summary>
    /// Gets or sets the stable identifier of the studio.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the studio.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the background color of the logo.
    /// </summary>
    public string LogoColor { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text displayed on the logo.
    /// </summary>
    public string LogoText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the matching movies.
    /// </summary>
    public List<BaseItemDto> Movies { get; set; } = [];

    /// <summary>
    /// Gets or sets the matching series.
    /// </summary>
    public List<BaseItemDto> Series { get; set; } = [];
}
