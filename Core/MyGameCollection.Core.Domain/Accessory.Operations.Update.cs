using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Accessory
{
    /// <summary>Replaces what is known about the accessory, except its pictures.</summary>
    public Accessory Update(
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
        string? thumbnailUrl = null)
    {
        return ItemValidation.Validated(this with
        {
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
            ThumbnailUrl = thumbnailUrl
        });
    }
}
