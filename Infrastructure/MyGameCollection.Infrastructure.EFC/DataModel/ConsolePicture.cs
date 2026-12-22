namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>The owner's own picture of a console; it goes when its console goes.</summary>
public class ConsolePicture : PictureRow
{
    public int ConsoleId { get; set; }
    public GameConsole Console { get; set; } = null!;
}
