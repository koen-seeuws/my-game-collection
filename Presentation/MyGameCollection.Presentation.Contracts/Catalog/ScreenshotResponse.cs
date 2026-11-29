namespace MyGameCollection.Presentation.Contracts.Catalog;

/// <summary>A screenshot of a catalog game.</summary>
public record ScreenshotResponse
{
    public required string ThumbnailUrl { get; init; }
    public required string Url { get; init; }
}
