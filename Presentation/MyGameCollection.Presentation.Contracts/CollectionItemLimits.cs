namespace MyGameCollection.Presentation.Contracts;

/// <summary>
/// The bounds of a game's, console's or accessory's details, for the forms of the browser app. A copy of the domain's
/// limits, which the server enforces; a unit test keeps both the same.
/// </summary>
public static class CollectionItemLimits
{
    public const int MaxNameLength = 200;
    public const int MaxShortTextLength = 100;
    public const int MaxNotesLength = 2000;
    public const int MaxUrlLength = 500;
    public const int MaxGenres = 10;

    /// <summary>The most developers, and the most publishers, a game can have.</summary>
    public const int MaxCompanies = 10;
    public const int MinReleaseYear = 1950;
    public const int MaxReleaseYear = 2100;

    /// <summary>Fewer than two players is no multiplayer.</summary>
    public const int MinMultiplayerPlayers = 2;

    /// <summary>Generous enough for MMOs and battle royales.</summary>
    public const int MaxPlayers = 10_000;

    /// <summary>The most identical accessories (e.g. four of the same controller) one entry can count.</summary>
    public const int MaxAccessoryQuantity = 99;

    /// <summary>The most pictures of their own someone can add to one item.</summary>
    public const int MaxPictures = 20;

    /// <summary>The largest picture that can be added: 10 MB.</summary>
    public const int MaxPictureBytes = 10 * 1024 * 1024;
}
