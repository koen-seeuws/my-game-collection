namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>The owner's own picture of an accessory; it goes when its accessory goes.</summary>
public class AccessoryPicture : PictureRow
{
    public int AccessoryId { get; set; }
    public Accessory Accessory { get; set; } = null!;
}
