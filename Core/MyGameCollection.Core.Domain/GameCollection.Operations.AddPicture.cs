using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public static partial class GameCollectionOperations
{
    /// <summary>Adds a picture the owner took of an item and returns the picture's key.</summary>
    public static Guid AddPicture(this GameCollection collection, CollectionItemType itemType, Guid itemKey, string contentType)
    {
        var picture = new ItemPicture { Key = Guid.NewGuid(), ContentType = contentType };

        collection.SetPictures(itemType, itemKey, collection.PicturesOf(itemType, itemKey).Add(picture));

        return picture.Key;
    }
}
