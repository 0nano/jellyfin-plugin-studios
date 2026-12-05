using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.Studios.Configuration;

/// <summary>
/// Plugin configuration. The studio list is pre-filled with a default
/// selection of major studios and can be edited from the dashboard.
/// </summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PluginConfiguration"/> class.
    /// </summary>
    public PluginConfiguration()
    {
        Enabled = true;
        Studios =
        [
            new StudioDefinition { Name = "Disney", Patterns = "Disney;Walt Disney Pictures;Walt Disney Animation Studios;Walt Disney Television;Disney Television Studios;Disney+", LogoColor = "#113ccf", LogoText = "D" },
            new StudioDefinition { Name = "Pixar", Patterns = "Pixar;Pixar Animation Studios", LogoColor = "#1a6fd4", LogoText = "P" },
            new StudioDefinition { Name = "Marvel Studios", Patterns = "Marvel Studios;Marvel Entertainment;Marvel Television", LogoColor = "#ec1d24", LogoText = "M" },
            new StudioDefinition { Name = "Lucasfilm", Patterns = "Lucasfilm;Lucasfilm Ltd.", LogoColor = "#000000", LogoText = "L" },
            new StudioDefinition { Name = "Netflix", Patterns = "Netflix;Netflix Studios;Netflix Animation", LogoColor = "#e50914", LogoText = "N" },
            new StudioDefinition { Name = "Universal", Patterns = "Universal Pictures;Universal Studios;Universal International;Focus Features", LogoColor = "#0057b8", LogoText = "U" },
            new StudioDefinition { Name = "Warner Bros", Patterns = "Warner Bros;Warner Bros. Pictures;Warner Bros. Television;Warner Bros. Animation;DC Films;New Line Cinema", LogoColor = "#0057b8", LogoText = "WB" },
            new StudioDefinition { Name = "Paramount", Patterns = "Paramount Pictures;Paramount;Paramount Animation;MTV Entertainment Studios", LogoColor = "#0064ff", LogoText = "P" },
            new StudioDefinition { Name = "Sony Pictures", Patterns = "Sony Pictures;Sony Pictures Entertainment;Columbia Pictures;TriStar Pictures;Screen Gems", LogoColor = "#00439c", LogoText = "SP" },
            new StudioDefinition { Name = "20th Century Studios", Patterns = "20th Century Studios;20th Century Fox;20th Century Fox Television;Fox Searchlight Pictures;Searchlight Pictures", LogoColor = "#c8a24b", LogoText = "20" },
            new StudioDefinition { Name = "MGM", Patterns = "MGM;Metro-Goldwyn-Mayer;United Artists", LogoColor = "#8a6d3b", LogoText = "MGM" },
            new StudioDefinition { Name = "Lionsgate", Patterns = "Lionsgate;Lionsgate Films;Lionsgate Television;Summit Entertainment", LogoColor = "#c8102e", LogoText = "LG" },
            new StudioDefinition { Name = "DreamWorks", Patterns = "DreamWorks;DreamWorks Pictures;DreamWorks Animation", LogoColor = "#1b9ad6", LogoText = "DW" },
            new StudioDefinition { Name = "HBO", Patterns = "HBO;Home Box Office", LogoColor = "#5b2d8e", LogoText = "HBO" },
            new StudioDefinition { Name = "Amazon Studios", Patterns = "Amazon Studios;Amazon MGM Studios;Amazon Prime Video", LogoColor = "#00a8e1", LogoText = "A" },
            new StudioDefinition { Name = "Apple TV+", Patterns = "Apple TV+;Apple Studios;Apple Original Films", LogoColor = "#111111", LogoText = "" },
            new StudioDefinition { Name = "A24", Patterns = "A24", LogoColor = "#000000", LogoText = "A24" }
        ];
    }

    /// <summary>
    /// Gets or sets a value indicating whether the Studios section is shown
    /// on the home page.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the list of studios displayed as cards. Each entry holds a
    /// display name and the metadata patterns (separated by ';') used to link
    /// movies and series to the studio.
    /// </summary>
    public List<StudioDefinition> Studios { get; set; }
}
