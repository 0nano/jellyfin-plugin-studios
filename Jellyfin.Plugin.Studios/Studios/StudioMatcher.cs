using System.Security.Cryptography;
using System.Text;
using Jellyfin.Plugin.Studios.Configuration;

namespace Jellyfin.Plugin.Studios.Studios;

/// <summary>
/// Pure matching logic between a configured studio and the studio names
/// stored in the metadata of library items.
/// </summary>
public static class StudioMatcher
{
    /// <summary>
    /// Normalizes a studio name so that cosmetic differences (case, spaces,
    /// punctuation) do not prevent a match. Letters, digits and '+' are kept,
    /// everything else is dropped. Keeping '+' ensures "Disney+" does not
    /// collide with "Disney".
    /// </summary>
    /// <param name="value">The raw studio name.</param>
    /// <returns>The normalized name.</returns>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);
        foreach (var ch in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(ch) || ch == '+')
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Splits a raw pattern list on the ';' separator.
    /// </summary>
    /// <param name="patterns">Raw patterns, e.g. "Disney;Walt Disney Pictures".</param>
    /// <returns>The distinct, trimmed, non-empty patterns.</returns>
    public static IReadOnlyList<string> ParsePatterns(string? patterns)
    {
        if (string.IsNullOrWhiteSpace(patterns))
        {
            return [];
        }

        return patterns
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// Gets the normalized patterns used to recognize a studio. The display
    /// name of the studio is always accepted as an implicit pattern.
    /// </summary>
    /// <param name="definition">The configured studio.</param>
    /// <returns>The set of normalized patterns.</returns>
    public static IReadOnlySet<string> GetNormalizedPatterns(StudioDefinition definition)
    {
        var patterns = ParsePatterns(definition.Patterns).Select(Normalize).ToList();
        var name = Normalize(definition.Name);
        if (name.Length > 0)
        {
            patterns.Add(name);
        }

        return patterns.Where(p => p.Length > 0).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Checks whether any of the studio names found in an item's metadata
    /// matches one of the configured patterns of the given studio.
    /// </summary>
    /// <param name="definition">The configured studio.</param>
    /// <param name="itemStudios">The studio names stored on the media item.</param>
    /// <returns>True when the item belongs to the studio.</returns>
    public static bool Matches(StudioDefinition definition, IEnumerable<string>? itemStudios)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (itemStudios is null)
        {
            return false;
        }

        var patterns = GetNormalizedPatterns(definition);
        if (patterns.Count == 0)
        {
            return false;
        }

        foreach (var studio in itemStudios)
        {
            if (patterns.Contains(Normalize(studio)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Computes a stable identifier for a studio name so that URLs and API
    /// responses remain consistent across restarts.
    /// </summary>
    /// <param name="name">The studio display name.</param>
    /// <returns>A deterministic GUID derived from the normalized name.</returns>
    public static Guid StableIdFor(string? name)
    {
        var hash = MD5.HashData(Encoding.UTF8.GetBytes(Normalize(name)));
        return new Guid(hash);
    }

    /// <summary>
    /// Derives short initials (up to two characters) from a studio name,
    /// used as the logo text on the cards.
    /// </summary>
    /// <param name="name">The studio display name.</param>
    /// <returns>The initials, e.g. "WB" for "Warner Bros".</returns>
    public static string InitialsFor(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var builder = new StringBuilder(2);
        foreach (var word in words)
        {
            if (builder.Length >= 2)
            {
                break;
            }

            builder.Append(char.ToUpperInvariant(word[0]));
        }

        return builder.ToString();
    }
}
