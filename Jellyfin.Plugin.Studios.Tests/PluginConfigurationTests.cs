using Jellyfin.Plugin.Studios.Configuration;
using Jellyfin.Plugin.Studios.Studios;
using Xunit;

namespace Jellyfin.Plugin.Studios.Tests;

public class PluginConfigurationTests
{
    [Fact]
    public void Defaults_ContainMajorStudios()
    {
        var config = new PluginConfiguration();
        var names = config.Studios.Select(s => s.Name).ToList();

        Assert.Contains("Disney", names);
        Assert.Contains("Netflix", names);
        Assert.Contains("Universal", names);
        Assert.Contains("Warner Bros", names);
        Assert.Contains("Paramount", names);
        Assert.Contains("Sony Pictures", names);
    }

    [Fact]
    public void Defaults_AreEnabled()
    {
        Assert.True(new PluginConfiguration().Enabled);
    }

    [Fact]
    public void Defaults_EveryStudioHasPatternsAndStableId()
    {
        var config = new PluginConfiguration();
        Assert.True(config.Studios.Count >= 10);

        foreach (var studio in config.Studios)
        {
            Assert.False(string.IsNullOrWhiteSpace(studio.Name));
            Assert.False(string.IsNullOrWhiteSpace(studio.Patterns), $"Studio '{studio.Name}' has no patterns.");
            Assert.NotEqual(Guid.Empty, studio.GetStableId());
            Assert.False(string.IsNullOrWhiteSpace(studio.GetLogoText()));
        }
    }

    [Fact]
    public void Defaults_AtLeastOneStudioHasMultipleSemicolonSeparatedPatterns()
    {
        var config = new PluginConfiguration();
        Assert.Contains(config.Studios, s => StudioMatcher.ParsePatterns(s.Patterns).Count > 1);
    }

    [Fact]
    public void Defaults_StableIdsAreUnique()
    {
        var config = new PluginConfiguration();
        var ids = config.Studios.Select(s => s.GetStableId()).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }
}
