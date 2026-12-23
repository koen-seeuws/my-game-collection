using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>Removes an item's thumbnail URL, e.g. of a wrong cover. The owner's own pictures stay as they are.</summary>
    public static void ClearThumbnailUrl(this GameCollection collection, CollectionItemType itemType, Guid itemKey)
    {
        switch (itemType)
        {
            case CollectionItemType.Game:
                var game = collection.IndexOfGame(itemKey);
                collection.Games = collection.Games.SetItem(game, collection.Games[game] with { ThumbnailUrl = null });
                break;
            case CollectionItemType.Console:
                var console = collection.IndexOfConsole(itemKey);
                collection.Consoles = collection.Consoles.SetItem(console, collection.Consoles[console] with { ThumbnailUrl = null });
                break;
            case CollectionItemType.Accessory:
                var accessory = collection.IndexOfAccessory(itemKey);
                collection.Accessories = collection.Accessories.SetItem(accessory, collection.Accessories[accessory] with { ThumbnailUrl = null });
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Unknown item type.");
        }
    }
}
