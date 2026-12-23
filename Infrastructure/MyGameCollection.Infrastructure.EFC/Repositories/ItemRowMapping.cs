using System.Collections.Immutable;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC.DataModel;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

/// <summary>Maps what the rows of games, consoles, accessories and add-ons have in common.</summary>
internal static class ItemRowMapping
{
    public static void SynchronisePictures<TPicture>(List<TPicture> rows, Domain.ItemPictures pictures,
        Func<Domain.ItemPicture, TPicture> create)
        where TPicture : PictureRow =>
        Synchronise(rows, pictures.All, p => p.Key, create,
            apply: (p, row) =>
            {
                row.ContentType = p.ContentType;
                row.IsThumbnail = p.Key == pictures.ThumbnailKey;
            });

    public static Domain.ItemPictures ToItemPictures(IReadOnlyCollection<PictureRow> rows) => new()
    {
        All = rows
            .OrderBy(p => p.Position)
            .Select(p => new Domain.ItemPicture { Key = p.Key, ContentType = p.ContentType })
            .ToImmutableList(),
        ThumbnailKey = rows.FirstOrDefault(p => p.IsThumbnail)?.Key
    };

    /// <summary>
    /// Makes the tracked child rows match the items of the aggregate: removes rows of deleted items,
    /// adds rows for new items, and updates every row (including its position).
    /// </summary>
    public static void Synchronise<TItem, TRow>(List<TRow> rows, IReadOnlyList<TItem> items, Func<TItem, Guid> keyOf,
        Func<TItem, TRow> create, Action<TItem, TRow> apply)
        where TRow : IPositionedRow
    {
        var existing = rows.ToDictionary(r => r.Key);
        var keysInAggregate = items.Select(keyOf).ToHashSet();

        // Deleted: removing from the required relationship makes EF delete the orphaned row.
        rows.RemoveAll(r => !keysInAggregate.Contains(r.Key));

        for (var position = 0; position < items.Count; position++)
        {
            var item = items[position];

            if (!existing.TryGetValue(keyOf(item), out var row))
            {
                // Added
                row = create(item);
                rows.Add(row);
            }

            apply(item, row);
            row.Position = position;
        }
    }

    public static void ApplyCommon(ItemRow row,
        ItemCondition condition, Completeness completeness,
        CollectionStatus status, ReleaseDate? releaseDate, DateOnly? purchaseDate,
        decimal? purchasePrice, PurchaseOrigin? purchaseOrigin, string? notes, string? thumbnailUrl)
    {
        row.Condition = condition;
        row.Completeness = completeness;
        row.Status = status;
        row.ReleaseYear = releaseDate?.Year;
        row.ReleaseMonth = releaseDate?.Month;
        row.ReleaseDay = releaseDate?.Day;
        row.PurchaseDate = purchaseDate;
        row.PurchasePrice = purchasePrice;
        row.PurchaseOrigin = purchaseOrigin;
        row.Notes = notes;
        row.ThumbnailUrl = thumbnailUrl;
    }

    public static ReleaseDate? ToReleaseDate(ItemRow row) =>
        row.ReleaseYear is { } year ? new ReleaseDate(year, row.ReleaseMonth, row.ReleaseDay) : null;
}
