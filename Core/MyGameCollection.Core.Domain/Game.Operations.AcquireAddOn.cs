using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Game
{
    /// <summary>Moves one of the game's add-ons from the wishlist into the collection.</summary>
    public Game AcquireAddOn(Guid addOnKey, DateOnly purchaseDate, decimal? purchasePrice, PurchaseOrigin? purchaseOrigin = null)
    {
        var index = IndexOfAddOn(addOnKey);
        var addOn = AddOns[index];

        if (addOn.Status == CollectionStatus.Owned)
            throw new InvalidOperationException($"Add-on '{addOn.Title}' is already in the collection.");

        ItemValidation.EnsureValidPrice(purchasePrice, nameof(purchasePrice));

        var acquired = ItemValidation.Validated(addOn with
        {
            Status = CollectionStatus.Owned,
            PurchaseDate = purchaseDate,
            PurchasePrice = purchasePrice,
            PurchaseOrigin = purchaseOrigin
        });

        return this with { AddOns = AddOns.SetItem(index, acquired) };
    }
}
