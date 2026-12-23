namespace MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;

/// <summary>The accessories in the signed-in user's collection and wishlist, or in one that is shared with them.</summary>
public record GetMyAccessoriesQuery : IQuery<IReadOnlyList<GetMyAccessoriesQueryReply>>
{
    /// <summary>The collection to read: one that is shared with the user. Empty for their own.</summary>
    public string? CollectionKey { get; init; }
}
