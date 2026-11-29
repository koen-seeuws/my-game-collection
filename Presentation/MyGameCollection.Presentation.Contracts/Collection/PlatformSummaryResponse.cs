namespace MyGameCollection.Presentation.Contracts.Collection;

/// <summary>The games of one platform, and whether its console is in the collection.</summary>
public record PlatformSummaryResponse
{
    public required string Platform { get; init; }
    public required int OwnedGames { get; init; }
    public required int WishlistGames { get; init; }
    public required bool HasConsole { get; init; }
}
