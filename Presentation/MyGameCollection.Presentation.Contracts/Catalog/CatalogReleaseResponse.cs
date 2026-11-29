namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>When a game came out on a platform in a region.</summary>
public record CatalogReleaseResponse
{
    /// <summary>Empty for a worldwide release.</summary>
    public Region? Region { get; init; }
    public required ReleaseDateDto ReleaseDate { get; init; }
}
