namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>What the catalog knows of a game right now: summary, rating, time to beat and screenshots.</summary>
public record GetGameCatalogDetailsResponse
{
    public string? Summary { get; init; }

    /// <summary>Out of 100.</summary>
    public double? Rating { get; init; }
    public int RatingCount { get; init; }
    public TimeToBeatResponse? TimeToBeat { get; init; }
    public IReadOnlyList<ScreenshotResponse> Screenshots { get; init; } = [];
    public string? CatalogUrl { get; init; }

    /// <summary>How long players took to finish the game.</summary>
    public record TimeToBeatResponse
    {
        public TimeSpan? Rushed { get; init; }
        public TimeSpan? Normal { get; init; }
        public TimeSpan? Completionist { get; init; }

        /// <summary>How many players reported their time.</summary>
        public int Count { get; init; }
    }

    /// <summary>A screenshot of the game.</summary>
    public record ScreenshotResponse
    {
        public required string ThumbnailUrl { get; init; }
        public required string Url { get; init; }
    }
}
