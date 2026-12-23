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

    /// <summary>The item's key. Empty for an item that is not saved yet: its pictures are kept here until it is.</summary>
    public required Guid? ItemKey { get; init; }

    public bool IsNew => ItemKey is null;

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

    public string UrlOf(Guid pictureKey) => ItemKey is { } itemKey
        ? PicturesApiService.UrlOf(ItemType, itemKey, pictureKey)
        : _newPictures[pictureKey].Url;

    // ---- Of an item that is not saved yet ----

    private readonly Dictionary<Guid, NewPicture> _newPictures = [];

    /// <summary>Done once all pictures chosen so far are in <see cref="Keys"/>: making them smaller takes a moment.</summary>
    public Task Adding { get; set; } = Task.CompletedTask;

    /// <summary>Keeps a picture until the item is saved.</summary>
    /// <returns>A key for it until then; it gets another one when it is really added.</returns>
    public Guid Keep(NewPicture picture)
    {
        var key = Guid.NewGuid();
        _newPictures.Add(key, picture);
        return key;
    }

    /// <summary>One of the pictures in <see cref="Keys"/> of an item that is not saved yet.</summary>
    public NewPicture NewPictureOf(Guid key) => _newPictures[key];

    public static ItemPicturesModel ForNew(CollectionItemType itemType) => new() { ItemType = itemType, ItemKey = null, Keys = [] };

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
