using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Queries.GetCatalogGameEditions;

/// <summary>An edition (GOTY, Deluxe...) of the catalog game.</summary>
public record GetCatalogGameEditionsQueryReply
{
    public required long Id { get; init; }

    /// <summary>The name of the edition, e.g. "Game of the Year Edition".</summary>
    public required string Edition { get; init; }
    public ReleaseDate? ReleaseDate { get; init; }
    public string? CoverUrl { get; init; }
    public string? ThumbnailUrl { get; init; }
}
