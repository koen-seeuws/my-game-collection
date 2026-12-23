using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Infrastructure.EFC.DataModel;
using static MyGameCollection.Infrastructure.EFC.Repositories.ItemRowMapping;
using Domain = MyGameCollection.Core.Domain;

namespace MyGameCollection.Infrastructure.EFC.Repositories;

public class GameRepository : CollectionItemRepository<Domain.Game, Game>
{
    public GameRepository(GameCollectionDbContext dbContext) : base(dbContext)
    {
    }

    protected override IQueryable<Game> Query() => base.Query()
        .Include(row => row.AddOns)
        .Include(row => row.Pictures)
        .AsSplitQuery();

    protected override Game CreateRow(Domain.Game game) => new()
    {
        Key = game.Key, Title = game.Title, Platform = game.Platform
    };

    protected override Domain.Game ToAggregate(Game row) => new()
    {
        Key = row.Key,
        CollectionKey = row.GameCollection.Owner,
        Version = row.Version,
        Title = row.Title,
        Platform = row.Platform,
        Edition = row.Edition,
        Genres = row.Genres.ToList(),
        Developers = row.Developers.ToList(),
        Publishers = row.Publishers.ToList(),
        Series = row.Series,
        Type = row.Type,
        AgeRating = row.AgeRating,
        Format = row.Format,
        Players = ToPlayerModes(row),
        Region = row.Region,
        Condition = row.Condition,
        Completeness = row.Completeness,
        Status = row.Status,
        ReleaseDate = ToReleaseDate(row),
        PurchaseDate = row.PurchaseDate,
        PurchasePrice = row.PurchasePrice,
        PurchaseOrigin = row.PurchaseOrigin,
        PlayStatus = row.PlayStatus,
        CompletedOn = row.CompletedOn,
        Notes = row.Notes,
        ThumbnailUrl = row.ThumbnailUrl,
        CatalogId = row.CatalogId,
        Pictures = ToItemPictures(row.Pictures),
        AddOns = row.AddOns
            .OrderBy(a => a.Position)
            .Select(a => new Domain.AddOn
            {
                Key = a.Key,
                Version = a.Version,
                Title = a.Title,
                Type = a.Type,
                Format = a.Format,
                Condition = a.Condition,
                Completeness = a.Completeness,
                Status = a.Status,
                ReleaseDate = ToReleaseDate(a),
                PurchaseDate = a.PurchaseDate,
                PurchasePrice = a.PurchasePrice,
                PurchaseOrigin = a.PurchaseOrigin,
                Notes = a.Notes,
                ThumbnailUrl = a.ThumbnailUrl,
                CatalogId = a.CatalogId
            })
            .ToImmutableList()
    };

    protected override void ApplyToEntity(Domain.Game game, Game row)
    {
        row.Title = game.Title;
        row.Platform = game.Platform;
        row.Edition = game.Edition;
        row.Genres = game.Genres.ToList();
        row.Developers = game.Developers.ToList();
        row.Publishers = game.Publishers.ToList();
        row.Series = game.Series;
        row.Type = game.Type;
        row.AgeRating = game.AgeRating;
        row.CatalogId = game.CatalogId;
        row.Format = game.Format;
        row.PlayStatus = game.PlayStatus;
        row.CompletedOn = game.CompletedOn;
        ApplyPlayerModes(row, game.Players);
        row.Region = game.Region;
        ApplyCommon(row, game.Condition, game.Completeness, game.Status, game.ReleaseDate, game.PurchaseDate,
            game.PurchasePrice, game.PurchaseOrigin, game.Notes, game.ThumbnailUrl);
        SynchronisePictures(row.Pictures, game.Pictures,
            create: p => new GamePicture { Key = p.Key, ContentType = p.ContentType });

        Synchronise(row.AddOns, game.AddOns, a => a.Key,
            create: a => new AddOn { Key = a.Key, Title = a.Title },
            apply: (a, addOnRow) =>
            {
                addOnRow.Title = a.Title;
                addOnRow.Type = a.Type;
                addOnRow.Format = a.Format;
                addOnRow.CatalogId = a.CatalogId;
                ApplyCommon(addOnRow, a.Condition, a.Completeness, a.Status, a.ReleaseDate, a.PurchaseDate,
                    a.PurchasePrice, a.PurchaseOrigin, a.Notes, a.ThumbnailUrl);
            });
    }

    private static void ApplyPlayerModes(Game row, PlayerModes? players)
    {
        row.SinglePlayer = players?.SinglePlayer ?? false;
        row.Multiplayer = players?.Multiplayer ?? false;
        row.MaxLocalPlayers = players?.MaxLocalPlayers;
        row.MaxOnlinePlayers = players?.MaxOnlinePlayers;
        row.CouchCoop = players?.CouchCoop ?? false;
        row.OnlineCoop = players?.OnlineCoop ?? false;
        row.SplitScreen = players?.SplitScreen ?? false;
    }

    private static PlayerModes? ToPlayerModes(Game row) => new PlayerModes
    {
        SinglePlayer = row.SinglePlayer,
        Multiplayer = row.Multiplayer,
        MaxLocalPlayers = row.MaxLocalPlayers,
        MaxOnlinePlayers = row.MaxOnlinePlayers,
        CouchCoop = row.CouchCoop,
        OnlineCoop = row.OnlineCoop,
        SplitScreen = row.SplitScreen
    }.Normalised();
}
