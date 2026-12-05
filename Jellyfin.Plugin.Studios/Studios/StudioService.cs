using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities;
using Jellyfin.Plugin.Studios.Configuration;

namespace Jellyfin.Plugin.Studios.Studios;

/// <summary>
/// Helpers to scan library items and group them per studio.
/// </summary>
public static class StudioService
{
    /// <summary>
    /// The item kinds considered when linking media to studios.
    /// </summary>
    public static readonly BaseItemKind[] StudioItemTypes = [BaseItemKind.Movie, BaseItemKind.Series];

    /// <summary>
    /// Filters the given items down to the ones whose studio metadata matches
    /// the configured studio.
    /// </summary>
    /// <param name="items">All candidate library items.</param>
    /// <param name="definition">The configured studio.</param>
    /// <returns>The items belonging to the studio.</returns>
    public static IReadOnlyList<BaseItem> GetMatchingItems(IEnumerable<BaseItem> items, StudioDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(definition);

        return items.Where(item => StudioMatcher.Matches(definition, item.Studios)).ToList();
    }

    /// <summary>
    /// Splits items into movies and series, each group sorted by sort name so
    /// the detail page can tell them apart easily.
    /// </summary>
    /// <param name="items">The items to split.</param>
    /// <returns>The movies and the series.</returns>
    public static (IReadOnlyList<BaseItem> Movies, IReadOnlyList<BaseItem> Series) SplitMoviesAndSeries(IEnumerable<BaseItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var movies = items.OfType<MediaBrowser.Controller.Entities.Movies.Movie>()
            .OrderBy(i => i.SortName ?? i.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var series = items.OfType<MediaBrowser.Controller.Entities.TV.Series>()
            .OrderBy(i => i.SortName ?? i.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return (movies, series);
    }
}
