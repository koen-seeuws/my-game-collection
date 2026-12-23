using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>
/// The pictures of a game, console or accessory: the one at its thumbnail URL (usually IGDB's) and the owner's own, and
/// which of them represents the item.
/// </summary>
public sealed class ItemPicturesModel
{
    /// <summary>The <see cref="WebSource"/> of pictures from IGDB.</summary>
    public const string Igdb = "IGDB";

    public required CollectionItemType ItemType { get; init; }
    public required Guid ItemKey { get; init; }

    /// <summary>The item's thumbnail URL. Stays the same when one of the owner's own pictures is chosen instead.</summary>
    public string? WebUrl { get; set; }

    /// <summary>The owner's own pictures, in the order they were added.</summary>
    public required IReadOnlyList<Guid> Keys { get; set; }

    /// <summary>The own picture chosen as thumbnail. Empty when that is <see cref="WebUrl"/>.</summary>
    public Guid? ThumbnailKey { get; set; }

    /// <summary>
    /// The own picture that represents the item: the chosen one, or the first when nothing was chosen and there is no
    /// thumbnail URL either. Empty when <see cref="WebUrl"/> does.
    /// </summary>
    public Guid? ShownKey => ThumbnailKey ?? (HasWebUrl || Keys.Count == 0 ? null : Keys[0]);

    /// <summary>The URL of the picture that represents the item. Empty when it has none at all.</summary>
    public string? ThumbnailUrl => ShownKey is { } key ? UrlOf(key) : WebUrl;

    public bool HasWebUrl => !string.IsNullOrWhiteSpace(WebUrl);

    /// <summary>Where the picture at <see cref="WebUrl"/> comes from.</summary>
    public string WebSource =>
        Uri.TryCreate(WebUrl, UriKind.Absolute, out var url)
        && (url.Host == "igdb.com" || url.Host.EndsWith(".igdb.com", StringComparison.OrdinalIgnoreCase))
            ? Igdb
            : "Web";

    /// <summary>All pictures in the order they are shown: the one at <see cref="WebUrl"/>, then the owner's own.</summary>
    public IReadOnlyList<ShownPicture> All
    {
        get
        {
            var pictures = Keys.Select((key, i) => new ShownPicture(key, UrlOf(key), "Yours", $"your picture {i + 1}"));
            return HasWebUrl
                ? [new ShownPicture(null, WebUrl!, WebSource, $"the {WebSource} picture"), .. pictures]
                : [.. pictures];
        }
    }

    public string UrlOf(Guid pictureKey) => PicturesApiService.UrlOf(ItemType, ItemKey, pictureKey);

    public static ItemPicturesModel From(GetMyGamesResponse game) => new()
    {
        ItemType = CollectionItemType.Game,
        ItemKey = game.Key,
        WebUrl = game.ThumbnailUrl,
        Keys = game.PictureKeys,
        ThumbnailKey = game.ThumbnailPictureKey
    };

    public static ItemPicturesModel From(GetMyConsolesResponse console) => new()
    {
        ItemType = CollectionItemType.Console,
        ItemKey = console.Key,
        WebUrl = console.ThumbnailUrl,
        Keys = console.PictureKeys,
        ThumbnailKey = console.ThumbnailPictureKey
    };

    public static ItemPicturesModel From(GetMyAccessoriesResponse accessory) => new()
    {
        ItemType = CollectionItemType.Accessory,
        ItemKey = accessory.Key,
        WebUrl = accessory.ThumbnailUrl,
        Keys = accessory.PictureKeys,
        ThumbnailKey = accessory.ThumbnailPictureKey
    };
}
