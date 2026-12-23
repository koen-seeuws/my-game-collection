using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Queries.FindGameByBarcode;
using MyGameCollection.Application.Abstractions.Queries.GetMyGames;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Games;
using Domain = MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns game requests into commands, and game DTOs into responses.</summary>
internal static class GameMappings
{
    public static AddGameCommand ToCommand(this AddGameRequest request, string? collectionKey, IReadOnlyList<byte[]> pictures) => new()
    {
        CollectionKey = collectionKey,
        Title = request.Title,
        Platform = request.Platform,
        Edition = request.Edition,
        Genres = request.Genres,
        Developers = request.Developers,
        Publishers = request.Publishers,
        Series = request.Series,
        Type = request.Type?.Map<Domain.GameType>(),
        AgeRating = request.AgeRating,
        Format = request.Format.Map<Domain.GameFormat>(),
        Players = request.Players?.ToDomain(),
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        PlayStatus = request.PlayStatus?.Map<Domain.PlayStatus>(),
        CompletedOn = request.CompletedOn,
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId,
        Pictures = pictures,
        ThumbnailPictureIndex = request.ThumbnailPictureIndex
    };

    public static UpdateGameCommand ToCommand(this UpdateGameRequest request, Guid key, IReadOnlyList<byte[]> addedPictures) => new()
    {
        Key = key,
        Version = request.Version,
        Title = request.Title,
        Platform = request.Platform,
        Edition = request.Edition,
        Genres = request.Genres,
        Developers = request.Developers,
        Publishers = request.Publishers,
        Series = request.Series,
        Type = request.Type?.Map<Domain.GameType>(),
        AgeRating = request.AgeRating,
        Format = request.Format.Map<Domain.GameFormat>(),
        Players = request.Players?.ToDomain(),
        Region = request.Region.Map<Domain.Region>(),
        Condition = request.Condition.Map<Domain.ItemCondition>(),
        Completeness = request.Completeness.Map<Domain.Completeness>(),
        Status = request.Status.Map<Domain.CollectionStatus>(),
        ReleaseDate = request.ReleaseDate?.ToDomain(),
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>(),
        PlayStatus = request.PlayStatus?.Map<Domain.PlayStatus>(),
        CompletedOn = request.CompletedOn,
        Notes = request.Notes,
        ThumbnailUrl = request.ThumbnailUrl,
        CatalogId = request.CatalogId,
        Pictures = request.Pictures.ToPictureChanges(addedPictures)
    };

    public static AcquireGameCommand ToAcquireGameCommand(this AcquireItemRequest request, Guid key) => new()
    {
        Key = key,
        PurchaseDate = request.PurchaseDate,
        PurchasePrice = request.PurchasePrice,
        PurchaseOrigin = request.PurchaseOrigin?.Map<Domain.PurchaseOrigin>()
    };

    public static SubmitGameBarcodeCommand ToCommand(this SubmitGameBarcodeRequest request) => new()
    {
        Barcode = request.Barcode,
        CatalogGameId = request.CatalogGameId,
        CatalogPlatformId = request.CatalogPlatformId
    };

    public static GetMyGamesResponse ToResponse(this GetMyGamesQueryReply game) => new()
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
        Type = game.Type?.Map<GameType>(),
        AgeRating = game.AgeRating,
        Format = game.Format.Map<GameFormat>(),
        Players = game.Players?.ToDto(),
        Region = game.Region.Map<Region>(),
        Condition = game.Condition.Map<ItemCondition>(),
        Completeness = game.Completeness.Map<Completeness>(),
        Status = game.Status.Map<CollectionStatus>(),
        ReleaseDate = game.ReleaseDate?.ToDto(),
        PurchaseDate = game.PurchaseDate,
        PurchasePrice = game.PurchasePrice,
        PurchaseOrigin = game.PurchaseOrigin?.Map<PurchaseOrigin>(),
        PlayStatus = game.PlayStatus?.Map<PlayStatus>(),
        CompletedOn = game.CompletedOn,
        Notes = game.Notes,
        ThumbnailUrl = game.ThumbnailUrl,
        PictureKeys = game.PictureKeys,
        ThumbnailPictureKey = game.ThumbnailPictureKey,
        CatalogId = game.CatalogId,
        AddOns = game.AddOns.Select(x => x.ToResponse()).ToList()
    };

    public static GetMyGamesResponse.AddOnResponse ToResponse(this GetMyGamesQueryReply.AddOnReply addOn) => new()
    {
        Key = addOn.Key,
        Version = addOn.Version,
        Title = addOn.Title,
        Type = addOn.Type.Map<AddOnType>(),
        Format = addOn.Format.Map<GameFormat>(),
        Condition = addOn.Condition.Map<ItemCondition>(),
        Completeness = addOn.Completeness.Map<Completeness>(),
        Status = addOn.Status.Map<CollectionStatus>(),
        ReleaseDate = addOn.ReleaseDate?.ToDto(),
        PurchaseDate = addOn.PurchaseDate,
        PurchasePrice = addOn.PurchasePrice,
        PurchaseOrigin = addOn.PurchaseOrigin?.Map<PurchaseOrigin>(),
        Notes = addOn.Notes,
        ThumbnailUrl = addOn.ThumbnailUrl,
        CatalogId = addOn.CatalogId
    };

    public static FindGameByBarcodeResponse ToResponse(this FindGameByBarcodeQueryReply barcodeGame) => new()
    {
        Game = barcodeGame.Game.ToResponse(),
        PlatformName = barcodeGame.PlatformName
    };
}
