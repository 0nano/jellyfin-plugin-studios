using Jellyfin.Plugin.Studios.Configuration;
using Jellyfin.Plugin.Studios.Studios;
using Xunit;

namespace Jellyfin.Plugin.Studios.Tests;

public class StudioMatcherTests
{
    [Theory]
    [InlineData("Walt Disney Pictures", "waltdisneypictures")]
    [InlineData("Disney+", "disney+")]
    [InlineData("20th Century Fox", "20thcenturyfox")]
    [InlineData("  Marvel   Studios ", "marvelstudios")]
    [InlineData("HBO", "hbo")]
    [InlineData("Metro-Goldwyn-Mayer", "metrogoldwynmayer")]
    public void Normalize_RemovesCaseSpacesAndPunctuation(string input, string expected)
    {
        Assert.Equal(expected, StudioMatcher.Normalize(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalize_HandlesEmptyInput(string? input)
    {
        Assert.Equal(string.Empty, StudioMatcher.Normalize(input));
    }

    [Fact]
    public void ParsePatterns_SplitsOnSemicolonAndTrims()
    {
        var patterns = StudioMatcher.ParsePatterns("Disney; Walt Disney Pictures ;;Walt Disney Television;");
        Assert.Equal(["Disney", "Walt Disney Pictures", "Walt Disney Television"], patterns);
    }

    [Fact]
    public void ParsePatterns_ReturnsEmptyForNullOrEmpty()
    {
        Assert.Empty(StudioMatcher.ParsePatterns(null));
        Assert.Empty(StudioMatcher.ParsePatterns("  ; ; "));
    }

    [Fact]
    public void Matches_ItemStudioEqualsOnePattern()
    {
        var disney = new StudioDefinition { Name = "Disney", Patterns = "Disney;Walt Disney Pictures" };
        Assert.True(StudioMatcher.Matches(disney, new[] { "Walt Disney Pictures" }));
    }

    [Fact]
    public void Matches_IsCaseInsensitive()
    {
        var disney = new StudioDefinition { Name = "Disney", Patterns = "Disney;Walt Disney Pictures" };
        Assert.True(StudioMatcher.Matches(disney, new[] { "WALT DISNEY PICTURES" }));
    }

    [Fact]
    public void Matches_ChecksEveryItemStudio()
    {
        var warner = new StudioDefinition { Name = "Warner Bros", Patterns = "Warner Bros;Warner Bros. Pictures" };
        Assert.True(StudioMatcher.Matches(warner, new[] { "Some Other Studio", "warner bros. pictures" }));
    }

    [Fact]
    public void Matches_DisneyPlusDoesNotMatchDisney()
    {
        var disney = new StudioDefinition { Name = "Disney", Patterns = "Disney;Walt Disney Pictures" };
        Assert.False(StudioMatcher.Matches(disney, new[] { "Disney+" }));
    }

    [Fact]
    public void Matches_DisplayNameIsAnImplicitPattern()
    {
        var studio = new StudioDefinition { Name = "A24", Patterns = "" };
        Assert.True(StudioMatcher.Matches(studio, new[] { "a24" }));
    }

    [Fact]
    public void Matches_ReturnsFalseForNullStudiosOrEmptyPatterns()
    {
        var studio = new StudioDefinition { Name = "", Patterns = " ; " };
        Assert.False(StudioMatcher.Matches(studio, new[] { "anything" }));
        Assert.False(StudioMatcher.Matches(new StudioDefinition { Name = "Disney", Patterns = "Disney" }, null));
    }

    [Fact]
    public void StableIdFor_IsDeterministicAndDistinct()
    {
        var id1 = StudioMatcher.StableIdFor("Disney");
        var id2 = StudioMatcher.StableIdFor(" disney ");
        var id3 = StudioMatcher.StableIdFor("Netflix");
        Assert.Equal(id1, id2);
        Assert.NotEqual(id1, id3);
        Assert.NotEqual(Guid.Empty, id1);
    }

    [Theory]
    [InlineData("Warner Bros", "WB")]
    [InlineData("Disney", "D")]
    [InlineData("20th Century Studios", "2C")]
    public void InitialsFor_TakesFirstLettersOfFirstTwoWords(string name, string expected)
    {
        Assert.Equal(expected, StudioMatcher.InitialsFor(name));
    }
}
