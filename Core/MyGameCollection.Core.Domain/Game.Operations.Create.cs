using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public partial record Game
{
    /// <summary>A game that is new in the collection (or on the wishlist) <paramref name="collectionKey"/>.</summary>
    public static Game Create(
        string collectionKey,
        string title,
        string platform,
        string? edition = null,
        IEnumerable<string>? genres = null,
        IEnumerable<string>? developers = null,
        IEnumerable<string>? publishers = null,
        string? series = null,
        GameType? type = null,
        string? ageRating = null,
        GameFormat format = GameFormat.Physical,
        PlayerModes? players = null,
        Region region = Region.Pal,
        ItemCondition condition = ItemCondition.Good,
        Completeness completeness = Completeness.Loose,
        CollectionStatus status = CollectionStatus.Owned,
        ReleaseDate? releaseDate = null,
        DateOnly? purchaseDate = null,
        decimal? purchasePrice = null,
        PurchaseOrigin? purchaseOrigin = null,
        PlayStatus? playStatus = null,
        DateOnly? completedOn = null,
        string? notes = null,
        string? thumbnailUrl = null,
        long? catalogId = null,
        DateTime? addedAt = null)
    {
        return ItemValidation.Validated(new Game
        {
            Key = Guid.NewGuid(),
            CollectionKey = collectionKey,
            Title = title,
            Platform = platform,
            Edition = edition,
            Genres = genres?.ToList() ?? [],
            Developers = developers?.ToList() ?? [],
            Publishers = publishers?.ToList() ?? [],
            Series = series,
            Type = type,
            AgeRating = ageRating,
            Format = format,
            Players = players,
            Region = region,
            Condition = condition,
            Completeness = completeness,
            Status = status,
            ReleaseDate = releaseDate,
            PurchaseDate = purchaseDate,
            PurchasePrice = purchasePrice,
            PurchaseOrigin = purchaseOrigin,
            PlayStatus = playStatus,
            CompletedOn = completedOn,
            Notes = notes,
            ThumbnailUrl = thumbnailUrl,
            CatalogId = catalogId,
            AddedAt = addedAt
        });
    }
}
