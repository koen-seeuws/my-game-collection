using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Game
{
    public Game UpdateAddOn(
        Guid addOnKey,
        string title,
        AddOnType type = AddOnType.Dlc,
        GameFormat format = GameFormat.Digital,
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
        var index = IndexOfAddOn(addOnKey);
        var updated = ItemValidation.Validated(AddOns[index] with
        {
            Title = title,
            Type = type,
            Format = format,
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

        return this with { AddOns = AddOns.SetItem(index, updated) };
    }
}
