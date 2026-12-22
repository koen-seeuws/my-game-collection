using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>The owner's own pictures of an item.</summary>
    public static ItemPictures PicturesOf(this GameCollection collection, CollectionItemType itemType, Guid itemKey) => itemType switch
    {
        CollectionItemType.Game => collection.Games[collection.IndexOfGame(itemKey)].Pictures,
        CollectionItemType.Console => collection.Consoles[collection.IndexOfConsole(itemKey)].Pictures,
        CollectionItemType.Accessory => collection.Accessories[collection.IndexOfAccessory(itemKey)].Pictures,
        _ => throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Unknown item type.")
    };

    private static void SetPictures(this GameCollection collection, CollectionItemType itemType, Guid itemKey, ItemPictures pictures)
    {
        switch (itemType)
        {
            case CollectionItemType.Game:
                var game = collection.IndexOfGame(itemKey);
                collection.Games = collection.Games.SetItem(game, collection.Games[game] with { Pictures = pictures });
                break;
            case CollectionItemType.Console:
                var console = collection.IndexOfConsole(itemKey);
                collection.Consoles = collection.Consoles.SetItem(console, collection.Consoles[console] with { Pictures = pictures });
                break;
            case CollectionItemType.Accessory:
                var accessory = collection.IndexOfAccessory(itemKey);
                collection.Accessories = collection.Accessories.SetItem(accessory,
                    collection.Accessories[accessory] with { Pictures = pictures });
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Unknown item type.");
        }
    }
}
