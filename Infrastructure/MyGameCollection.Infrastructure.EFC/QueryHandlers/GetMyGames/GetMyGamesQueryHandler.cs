using MyGameCollection.Core.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Infrastructure.EFC.Access;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyGames;

public record GetMyGamesQueryHandler : IQueryHandler<GetMyGamesQuery, IReadOnlyList<GetMyGamesQueryReply>>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly ReadableCollections _readableCollections;

    public GetMyGamesQueryHandler(GameCollectionDbContext dbContext, ReadableCollections readableCollections)
    {
        _dbContext = dbContext;
        _readableCollections = readableCollections;
    }

    public async Task<IReadOnlyList<GetMyGamesQueryReply>> HandleAsync(GetMyGamesQuery query, CancellationToken ct = default)
    {
        var (owner, role) = await _readableCollections.GetAsync(query.CollectionKey, ct);
        var seesPricesAndNotes = role.SeesPricesAndNotes();

        var games = await _dbContext.Games
            .Where(game => game.GameCollection.Owner.ToUpper() == owner.ToUpper())
            .OrderBy(game => game.Platform).ThenBy(game => game.Title)
            .Select(game => new GetMyGamesQueryReply
            {
                Key = game.Key,
                Version = game.Version,
                Title = game.Title,
                Platform = game.Platform,
                Edition = game.Edition,
                Genres = game.Genres,
                Developers = game.Developers,
                Publishers = game.Publishers,
                Series = game.Series,
                Type = game.Type,
                AgeRating = game.AgeRating,
                Format = game.Format,
                Region = game.Region,
                Condition = game.Condition,
                Completeness = game.Completeness,
                Status = game.Status,
                ReleaseDate = game.ReleaseYear == null ? null : new ReleaseDate(game.ReleaseYear.Value, game.ReleaseMonth, game.ReleaseDay),
                PurchaseDate = game.PurchaseDate,
                PurchasePrice = seesPricesAndNotes ? game.PurchasePrice : null,
                PurchaseOrigin = game.PurchaseOrigin,
                PlayStatus = game.PlayStatus,
                CompletedOn = game.CompletedOn,
                Notes = seesPricesAndNotes ? game.Notes : null,
                ThumbnailUrl = game.ThumbnailUrl,
                PictureKeys = game.Pictures.OrderBy(picture => picture.Position).Select(picture => picture.Key).ToList(),
                ThumbnailPictureKey = game.Pictures
                    .Where(picture => picture.IsThumbnail)
                    .Select(picture => (Guid?)picture.Key)
                    .FirstOrDefault(),
                CatalogId = game.CatalogId,
                Players = new PlayerModes
                {
                    SinglePlayer = game.SinglePlayer,
                    Multiplayer = game.Multiplayer,
                    MaxLocalPlayers = game.MaxLocalPlayers,
                    MaxOnlinePlayers = game.MaxOnlinePlayers,
                    CouchCoop = game.CouchCoop,
                    OnlineCoop = game.OnlineCoop,
                    SplitScreen = game.SplitScreen
                },
                AddOns = game.AddOns
                    .OrderBy(addOn => addOn.Position)
                    .Select(addOn => new GetMyGamesQueryReply.AddOnReply
                    {
                        Key = addOn.Key,
                        Version = addOn.Version,
                        Title = addOn.Title,
                        Type = addOn.Type,
                        Format = addOn.Format,
                        Condition = addOn.Condition,
                        Completeness = addOn.Completeness,
                        Status = addOn.Status,
                        ReleaseDate = addOn.ReleaseYear == null ? null : new ReleaseDate(addOn.ReleaseYear.Value, addOn.ReleaseMonth, addOn.ReleaseDay),
                        PurchaseDate = addOn.PurchaseDate,
                        PurchasePrice = seesPricesAndNotes ? addOn.PurchasePrice : null,
                        PurchaseOrigin = addOn.PurchaseOrigin,
                        Notes = seesPricesAndNotes ? addOn.Notes : null,
                        ThumbnailUrl = addOn.ThumbnailUrl,
                        CatalogId = addOn.CatalogId
                    })
                    .ToList()
            })
            .AsSplitQuery()
            .ToListAsync(ct);

        // Rows without any player details mean "unknown", like a game the catalog knows nothing about.
        return games.Select(g => g.Players!.IsEmpty ? g with { Players = null } : g).ToList();
    }
}
