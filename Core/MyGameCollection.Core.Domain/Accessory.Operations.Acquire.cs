using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Accessory
{
    /// <summary>Moves the accessory from the wishlist into the collection.</summary>
    public Accessory Acquire(DateOnly purchaseDate, decimal? purchasePrice, PurchaseOrigin? purchaseOrigin = null)
    {
        if (Status == CollectionStatus.Owned)
            throw new InvalidOperationException($"Accessory '{Name}' is already in the collection.");

        ItemValidation.EnsureValidPrice(purchasePrice, nameof(purchasePrice));

        return ItemValidation.Validated(this with
        {
            Status = CollectionStatus.Owned,
            PurchaseDate = purchaseDate,
            PurchasePrice = purchasePrice,
            PurchaseOrigin = purchaseOrigin
        });
    }
}
