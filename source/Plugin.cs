using System.Collections.Generic;
using Shoko.Abstractions.Plugin.Models;

namespace Shoko.Plugin.MylistSync;

/// <summary>
/// Plan an AniDB MyList sync, review every step it would take, and apply only
/// the ones picked. The identity comes from the project file; this half adds
/// the page.
/// </summary>
public partial class Plugin
{
    /// <summary>
    /// The URL the page is served at.
    /// </summary>
    public const string PageUrl = "/api/plugin/MylistSync/Assets/dashboard";

    /// <inheritdoc />
    public IReadOnlyList<PluginPage> GetPages() =>
    [
        new()
        {
            Name = "MyList Sync",
            Url = PageUrl,
        },
    ];
}
