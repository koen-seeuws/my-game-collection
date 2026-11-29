using MyGameCollection.Application.Abstractions.Queries.GetMyCollectionSummary;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Collection;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns the collection summary into its response.</summary>
internal static class CollectionMappings
{
    public static GetMyCollectionSummaryResponse ToResponse(this GetMyCollectionSummaryQueryReply summary) => new()
    {
        OwnedGames = summary.OwnedGames,
        WishlistGames = summary.WishlistGames,
        OwnedConsoles = summary.OwnedConsoles,
        WishlistConsoles = summary.WishlistConsoles,
        OwnedAddOns = summary.OwnedAddOns,
        WishlistAddOns = summary.WishlistAddOns,
        OwnedAccessories = summary.OwnedAccessories,
        WishlistAccessories = summary.WishlistAccessories,
        TotalSpent = summary.TotalSpent,
        Platforms = summary.Platforms.Select(x => x.ToResponse()).ToList(),
        OwnedGamesByFormat = summary.OwnedGamesByFormat.ToDictionary(x => x.Key.Map<GameFormat>(), x => x.Value).AsReadOnly(),
        OwnedGamesByCompleteness = summary.OwnedGamesByCompleteness.ToDictionary(x => x.Key.Map<Completeness>(), x => x.Value).AsReadOnly(),
        OwnedGamesByPlayStatus = summary.OwnedGamesByPlayStatus.ToDictionary(x => x.Key.Map<PlayStatus>(), x => x.Value).AsReadOnly()
    };

    public static GetMyCollectionSummaryResponse.PlatformResponse ToResponse(this GetMyCollectionSummaryQueryReply.PlatformReply platform) => new()
    {
        Platform = platform.Platform,
        OwnedGames = platform.OwnedGames,
        WishlistGames = platform.WishlistGames,
        HasConsole = platform.HasConsole
    };
}
