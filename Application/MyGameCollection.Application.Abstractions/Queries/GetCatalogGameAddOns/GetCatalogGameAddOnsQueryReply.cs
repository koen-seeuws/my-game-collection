using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.GetCatalogGameAddOns;

/// <summary>An add-on (DLC, expansion, pack) of the catalog game.</summary>
public record GetCatalogGameAddOnsQueryReply
{
    public required long Id { get; init; }
    public required string Name { get; init; }
    public required AddOnType Type { get; init; }

    /// <summary>The game the add-on is for.</summary>
    public string? GameName { get; init; }
    public ReleaseDate? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
