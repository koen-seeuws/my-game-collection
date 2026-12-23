using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record GameConsole
{
    /// <summary>Replaces what is known about the console, except its pictures.</summary>
    public GameConsole Update(
        string name,
        string manufacturer,
        string? model = null,
        string? colour = null,
        Region region = Region.Pal,
        ItemCondition condition = ItemCondition.Good,
        Completeness completeness = Completeness.Loose,
        CollectionStatus status = CollectionStatus.Owned,
        ReleaseDate? releaseDate = null,
        DateOnly? purchaseDate = null,
        decimal? purchasePrice = null,
        PurchaseOrigin? purchaseOrigin = null,
        string? notes = null,
        string? thumbnailUrl = null,
        long? catalogId = null)
    {
        return ItemValidation.Validated(this with
        {
            Name = name,
            Manufacturer = manufacturer,
            Model = model,
            Colour = colour,
            Region = region,
            Condition = condition,
            Completeness = completeness,
            Status = status,
            ReleaseDate = releaseDate,
            PurchaseDate = purchaseDate,
            PurchasePrice = purchasePrice,
            PurchaseOrigin = purchaseOrigin,
            Notes = notes,
            ThumbnailUrl = thumbnailUrl,
            CatalogId = catalogId
        });
    }
}
