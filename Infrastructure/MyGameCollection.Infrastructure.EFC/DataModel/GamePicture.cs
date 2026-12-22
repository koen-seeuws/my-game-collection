namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>The owner's own picture of a game; it goes when its game goes.</summary>
public class GamePicture : PictureRow
{
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
}
