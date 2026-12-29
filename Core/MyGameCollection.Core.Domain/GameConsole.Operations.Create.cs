using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record GameConsole
{
    /// <summary>A console that is new in the collection (or on the wishlist) <paramref name="collectionKey"/>.</summary>
    public static GameConsole Create(
        string collectionKey,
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
        long? catalogId = null,
        DateTime? addedAt = null)
    {
        return ItemValidation.Validated(new GameConsole
        {
            Key = Guid.NewGuid(),
            CollectionKey = collectionKey,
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
            CatalogId = catalogId,
            AddedAt = addedAt
        });
    }
}
