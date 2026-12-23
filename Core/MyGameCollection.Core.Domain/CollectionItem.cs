using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

/// <summary>
/// Something in a collection (or on its wishlist): a game, console or accessory. Each one is an aggregate of its own, as
/// no rule needs to know about more than one of them. They only refer to their collection by its key.
/// </summary>
public abstract record CollectionItem : IAggregate<Guid>
{
    public required Guid Key { get; init; }

    /// <summary>The key of the collection it belongs to: the account id of the collection's owner.</summary>
    public required string CollectionKey { get; init; }

    /// <summary>The owner's own pictures, one of which can be the thumbnail instead of the item's thumbnail URL.</summary>
    public ItemPictures Pictures { get; init; } = ItemPictures.None;

    /// <summary>Whether it belongs to the collection with this key. Account ids are the same in upper and lower case.</summary>
    public bool IsIn(string collectionKey) => string.Equals(CollectionKey, collectionKey, StringComparison.OrdinalIgnoreCase);

    Guid IAggregate<Guid>.AggregateKey
    {
        get => Key;
        init => Key = value;
    }
}
