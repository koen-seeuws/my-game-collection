using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Models;

/// <summary>
/// The pictures of a game, console or accessory: the one at its thumbnail URL (usually IGDB's) and the owner's own, and
/// which of them represents the item. Changes stay in here until they are saved, together with the item.
/// </summary>
public sealed class ItemPicturesModel
{
    /// <summary>The <see cref="WebSource"/> of pictures from IGDB.</summary>
    public const string Igdb = "IGDB";

    private readonly Dictionary<Guid, NewPicture> _newPictures = [];
    private readonly Dictionary<Guid, string> _formUrls = [];
    private readonly List<Guid> _savedKeys;
    private Guid? _savedThumbnailKey;

    private ItemPicturesModel(CollectionItemType itemType, Guid? itemKey, string? webUrl, IReadOnlyList<Guid> keys, Guid? thumbnailKey)
    {
        ItemType = itemType;
        WebUrl = webUrl;
        Keys = keys;
        ThumbnailKey = _savedThumbnailKey = thumbnailKey;
        ItemKey = itemKey;
        _savedKeys = [.. keys];
    }

    public CollectionItemType ItemType { get; }

    /// <summary>The item's key. Empty until the item itself is saved for the first time.</summary>
    public Guid? ItemKey { get; set; }

    public bool IsNew => ItemKey is null;

    /// <summary>The item's thumbnail URL. Stays the same when one of the owner's own pictures is chosen instead.</summary>
    public string? WebUrl { get; set; }

    /// <summary>The owner's own pictures, in the order they were added.</summary>
    public IReadOnlyList<Guid> Keys { get; private set; }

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

    public string UrlOf(Guid pictureKey) => _formUrls.TryGetValue(pictureKey, out var url)
        ? url
        : PicturesApiService.UrlOf(ItemType, ItemKey!.Value, pictureKey);

    // ---- Changes that are not saved yet ----

    /// <summary>Done once all pictures chosen so far are in <see cref="Keys"/>: making them smaller takes a moment.</summary>
    public Task Adding { get; set; } = Task.CompletedTask;

    /// <summary>The pictures still to add, by the key they have here until then.</summary>
    public IReadOnlyDictionary<Guid, NewPicture> Added => _newPictures;

    /// <summary>The saved pictures still to delete.</summary>
    public IReadOnlyList<Guid> Deleted => _savedKeys.Except(Keys).ToList();

    /// <summary>Whether another thumbnail is still to be chosen. That has to wait while the picture is in <see cref="Added"/>.</summary>
    public bool IsThumbnailChanged =>
        ThumbnailKey != _savedThumbnailKey && !(ThumbnailKey is { } key && _newPictures.ContainsKey(key));

    /// <returns>A key for the picture until it is saved; it gets another one then.</returns>
    public Guid Add(NewPicture picture)
    {
        var key = Guid.NewGuid();
        _newPictures.Add(key, picture);
        _formUrls.Add(key, picture.Url);
        Keys = [.. Keys, key];
        return key;
    }

    /// <summary>Deletes one of the owner's own pictures. When it was the thumbnail, <see cref="WebUrl"/> is again.</summary>
    public void Delete(Guid key)
    {
        _newPictures.Remove(key);
        Keys = Keys.Where(k => k != key).ToList();
        if (ThumbnailKey == key)
            ThumbnailKey = null;
    }

    /// <summary>Remembers that a picture in <see cref="Added"/> is saved, and the key it has from now on.</summary>
    public void MarkAdded(Guid key, Guid savedKey)
    {
        _newPictures.Remove(key);
        _savedKeys.Add(savedKey);
        // The form already shows it: no need to load it from the server.
        _formUrls.Add(savedKey, _formUrls[key]);
        Keys = Keys.Select(k => k == key ? savedKey : k).ToList();
        if (ThumbnailKey == key)
            ThumbnailKey = savedKey;
    }

    /// <summary>Remembers that a picture in <see cref="Deleted"/> is gone.</summary>
    public void MarkDeleted(Guid key)
    {
        _savedKeys.Remove(key);
        if (_savedThumbnailKey == key)
            _savedThumbnailKey = null;
    }

    /// <summary>Remembers that the chosen thumbnail is saved.</summary>
    public void MarkThumbnailChosen() => _savedThumbnailKey = ThumbnailKey;

    public static ItemPicturesModel ForNew(CollectionItemType itemType) => new(itemType, null, null, [], null);

    public static ItemPicturesModel From(GetMyGamesResponse game) =>
        new(CollectionItemType.Game, game.Key, game.ThumbnailUrl, game.PictureKeys, game.ThumbnailPictureKey);

    public static ItemPicturesModel From(GetMyConsolesResponse console) =>
        new(CollectionItemType.Console, console.Key, console.ThumbnailUrl, console.PictureKeys, console.ThumbnailPictureKey);

    public static ItemPicturesModel From(GetMyAccessoriesResponse accessory) =>
        new(CollectionItemType.Accessory, accessory.Key, accessory.ThumbnailUrl, accessory.PictureKeys, accessory.ThumbnailPictureKey);
}
