namespace MyGameCollection.Presentation.Contracts.Collection;

/// <summary>Figures about the whole collection, for the dashboard.</summary>
public record GetMyCollectionSummaryResponse
{
    public required int OwnedGames { get; init; }
    public required int WishlistGames { get; init; }
    public required int OwnedConsoles { get; init; }
    public required int WishlistConsoles { get; init; }
    public required int OwnedAddOns { get; init; }
    public required int WishlistAddOns { get; init; }
    public required int OwnedAccessories { get; init; }
    public required int WishlistAccessories { get; init; }

    /// <summary>The sum of the purchase prices of everything owned. Empty when the user may not see prices.</summary>
    public required decimal? TotalSpent { get; init; }
    public required IReadOnlyList<PlatformResponse> Platforms { get; init; }
    public required IReadOnlyDictionary<GameFormat, int> OwnedGamesByFormat { get; init; }
    public required IReadOnlyDictionary<Completeness, int> OwnedGamesByCompleteness { get; init; }
    public required IReadOnlyDictionary<PlayStatus, int> OwnedGamesByPlayStatus { get; init; }

    /// <summary>The games of one platform, and whether its console is in the collection.</summary>
    public record PlatformResponse
    {
        public required string Platform { get; init; }
        public required int OwnedGames { get; init; }
        public required int WishlistGames { get; init; }
        public required bool HasConsole { get; init; }
    }
}
