using Jellyfin.Plugin.Studios.Configuration;
using Jellyfin.Plugin.Studios.Studios;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Entities.TV;
using Xunit;

namespace Jellyfin.Plugin.Studios.Tests;

public class StudioServiceTests
{
    private static Movie CreateMovie(string name, params string[] studios)
        => new() { Name = name, SortName = name, Studios = studios };

    private static Series CreateSeries(string name, params string[] studios)
        => new() { Name = name, SortName = name, Studios = studios };

    [Fact]
    public void GetMatchingItems_LinksItemsByStudioMetadata()
    {
        var items = new MediaBrowser.Controller.Entities.BaseItem[]
        {
            CreateMovie("The Lion King", "Walt Disney Pictures"),
            CreateMovie("Inception", "Warner Bros. Pictures"),
            CreateSeries("Stranger Things", "Netflix")
        };
        var disney = new StudioDefinition { Name = "Disney", Patterns = "Disney;Walt Disney Pictures" };

        var matches = StudioService.GetMatchingItems(items, disney);

        Assert.Single(matches);
        Assert.Equal("The Lion King", matches[0].Name);
    }

    [Fact]
    public void GetMatchingItems_SupportsMultiplePatternsSeparatedBySemicolon()
    {
        var items = new MediaBrowser.Controller.Entities.BaseItem[]
        {
            CreateMovie("Movie A", "20th Century Fox"),
            CreateMovie("Movie B", "Searchlight Pictures"),
            CreateMovie("Movie C", "Columbia Pictures")
        };
        var fox = new StudioDefinition { Name = "20th Century Studios", Patterns = "20th Century Studios;20th Century Fox;Searchlight Pictures" };

        var matches = StudioService.GetMatchingItems(items, fox);

        Assert.Equal(2, matches.Count);
        Assert.DoesNotContain(matches, m => m.Name == "Movie C");
    }

    [Fact]
    public void SplitMoviesAndSeries_SeparatesAndSortsBySortName()
    {
        var items = new MediaBrowser.Controller.Entities.BaseItem[]
        {
            CreateSeries("Zeta Show", "Netflix"),
            CreateMovie("Beta Film", "Netflix"),
            CreateSeries("Alpha Show", "Netflix"),
            CreateMovie("Gamma Film", "Netflix")
        };

        var (movies, series) = StudioService.SplitMoviesAndSeries(items);

        Assert.Equal(new[] { "Beta Film", "Gamma Film" }, movies.Select(m => m.Name).ToArray());
        Assert.Equal(new[] { "Alpha Show", "Zeta Show" }, series.Select(s => s.Name).ToArray());
    }

    [Fact]
    public void SplitMoviesAndSeries_EmptyInputReturnsEmptyGroups()
    {
        var (movies, series) = StudioService.SplitMoviesAndSeries([]);
        Assert.Empty(movies);
        Assert.Empty(series);
    }
}
