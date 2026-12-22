using System.Collections.Immutable;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

/// <summary>The owner's own pictures of an item, in the order they were added, and which one is its thumbnail.</summary>
public record ItemPictures
{
    public static readonly ItemPictures None = new();

    public ImmutableList<ItemPicture> All { get; init; } = [];

    /// <summary>The picture chosen as the item's thumbnail. Empty when none is: the item's thumbnail URL is used then.</summary>
    public Guid? ThumbnailKey { get; init; }

    internal ItemPictures Add(ItemPicture picture)
    {
        if (All.Count >= CollectionItemLimits.MaxPictures)
            throw new InvalidOperationException($"An item cannot have more than {CollectionItemLimits.MaxPictures} pictures.");

        return this with { All = All.Add(picture) };
    }

    /// <summary>Removes a picture; when it was the thumbnail, the item goes back to its thumbnail URL.</summary>
    internal ItemPictures Remove(Guid key) => this with
    {
        All = All.Remove(Find(key)),
        ThumbnailKey = ThumbnailKey == key ? null : ThumbnailKey
    };

    internal ItemPictures SelectThumbnail(Guid? key) => this with
    {
        ThumbnailKey = key is { } pictureKey ? Find(pictureKey).Key : null
    };

    private ItemPicture Find(Guid key) =>
        All.Find(p => p.Key == key) ?? throw new KeyNotFoundException($"Picture '{key}' not found.");
}
