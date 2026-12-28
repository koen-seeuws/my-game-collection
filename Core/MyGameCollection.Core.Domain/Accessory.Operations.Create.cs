using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Accessory
{
    /// <summary>An accessory that is new in the collection (or on the wishlist) <paramref name="collectionKey"/>.</summary>
    public static Accessory Create(
        string collectionKey,
        string name,
        AccessoryType type = AccessoryType.Controller,
        string? platform = null,
        string? manufacturer = null,
        string? model = null,
        string? colour = null,
        int quantity = 1,
        Region region = Region.Pal,
        ItemCondition condition = ItemCondition.Good,
        Completeness completeness = Completeness.Loose,
        CollectionStatus status = CollectionStatus.Owned,
        DateOnly? purchaseDate = null,
        decimal? purchasePrice = null,
        PurchaseOrigin? purchaseOrigin = null,
        string? notes = null,
        string? thumbnailUrl = null,
        DateTime? addedAt = null)
    {
        return ItemValidation.Validated(new Accessory
        {
            Key = Guid.NewGuid(),
            CollectionKey = collectionKey,
            Name = name,
            Type = type,
            Platform = platform,
            Manufacturer = manufacturer,
            Model = model,
            Colour = colour,
            Quantity = quantity,
            Region = region,
            Condition = condition,
            Completeness = completeness,
            Status = status,
            PurchaseDate = purchaseDate,
            PurchasePrice = purchasePrice,
            PurchaseOrigin = purchaseOrigin,
            Notes = notes,
            ThumbnailUrl = thumbnailUrl,
            AddedAt = addedAt
        });
    }
}
