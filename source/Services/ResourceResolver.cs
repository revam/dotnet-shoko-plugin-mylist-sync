using System.Collections.Generic;
using Shoko.Abstractions.Metadata;
using Shoko.Abstractions.Metadata.Containers;
using Shoko.Abstractions.Metadata.Enums;
using Shoko.Abstractions.Metadata.Providers;
using Shoko.Abstractions.Metadata.Shoko;

namespace Shoko.Plugin.MylistSync.Services;

/// <summary>
/// Links a Shoko series or episode to the page, scoped to it.
/// </summary>
public class ResourceResolver : IResourceResolver
{
    /// <inheritdoc />
    public string Name { get; private init; } = "MyList Sync";

    /// <inheritdoc />
    public IReadOnlyList<Resource> Resolve(IWithResources entity)
        => entity switch
        {
            IShokoSeries series => [Link("Series", series.LocalID)],
            IShokoEpisode episode => [Link("Episode", episode.LocalID)],
            _ => [],
        };

    private Resource Link(string scope, int id)
        => new()
        {
            Name = Name,
            Type = ResourceType.CrossReference,
            Url = $"{Plugin.PageUrl}?scope={scope}&id={id}",
        };
}
