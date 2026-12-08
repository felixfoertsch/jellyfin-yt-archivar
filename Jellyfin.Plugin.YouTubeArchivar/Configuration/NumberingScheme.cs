namespace Jellyfin.Plugin.YouTubeArchivar.Configuration;

/// <summary>
/// The NumberingScheme.
/// </summary>
public enum NumberingScheme
{
    /// <summary>
    /// Saved by earlier releases, where it meant no numbering. Now numbered by publication date like
    /// <see cref="YYYYMMDD"/>, so an installation that never chose a scheme keeps its seasons in order.
    /// </summary>
    Default,

    /// <summary>
    /// YYYYMMDD (e.g. 20250804 for August 4th, 2025).
    /// </summary>
    YYYYMMDD,

    /// <summary>
    /// No numbering; Jellyfin orders the episodes itself.
    /// </summary>
    None,
}
