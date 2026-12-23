using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Game
{
    /// <summary>Adds an add-on (DLC, expansion...) to the game, with a new key, as the last one of its add-ons.</summary>
    public Game AddAddOn(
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
        var addOn = ItemValidation.Validated(new AddOn
        {
            Key = Guid.NewGuid(),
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

        return this with { AddOns = AddOns.Add(addOn) };
    }
}
