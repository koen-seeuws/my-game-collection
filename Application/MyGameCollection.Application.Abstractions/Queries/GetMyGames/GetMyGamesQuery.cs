namespace MyGameCollection.Application.Abstractions.Queries.GetMyGames;

/// <summary>The games in the signed-in user's collection and wishlist, or in one that is shared with them.</summary>
public record GetMyGamesQuery : IQuery<IReadOnlyList<GetMyGamesQueryReply>>
{
    /// <summary>The collection to read: one that is shared with the user. Empty for their own.</summary>
    public string? CollectionKey { get; init; }
}
