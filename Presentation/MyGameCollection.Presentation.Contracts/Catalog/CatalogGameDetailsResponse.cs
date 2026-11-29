namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>What the catalog knows of a game right now: summary, rating, time to beat and screenshots.</summary>
public record CatalogGameDetailsResponse
{
    public string? Summary { get; init; }
    /// <summary>Out of 100.</summary>
    public double? Rating { get; init; }
    public int RatingCount { get; init; }
    public TimeToBeatResponse? TimeToBeat { get; init; }
    public IReadOnlyList<ScreenshotResponse> Screenshots { get; init; } = [];
    public string? CatalogUrl { get; init; }
}
