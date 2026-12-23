using MyGameCollection.Application.Abstractions.Commands.ChangeMemberRole;
using MyGameCollection.Application.Abstractions.Commands.ShareCollection;
using MyGameCollection.Application.Abstractions.Queries.GetCollectionMembers;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollections;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollectionSummary;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Collection;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns sharing requests into commands, and what is known about collections into responses.</summary>
internal static class CollectionMappings
{
    public static ShareCollectionCommand ToCommand(this ShareCollectionRequest request) => new()
    {
        Email = request.Email,
        Role = request.Role.Map<Domain.CollectionRole>()
    };

    public static ChangeMemberRoleCommand ToCommand(this ChangeMemberRoleRequest request, string userId) => new()
    {
        UserId = userId,
        Role = request.Role.Map<Domain.CollectionRole>()
    };

    public static GetMyCollectionsResponse ToResponse(this GetMyCollectionsQueryReply collection) => new()
    {
        Key = collection.Key,
        OwnerName = collection.OwnerName,
        Role = collection.Role.Map<CollectionRole>()
    };

    public static GetCollectionMembersResponse ToResponse(this GetCollectionMembersQueryReply member) => new()
    {
        UserId = member.UserId,
        Name = member.Name,
        Email = member.Email,
        Role = member.Role.Map<CollectionRole>()
    };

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
