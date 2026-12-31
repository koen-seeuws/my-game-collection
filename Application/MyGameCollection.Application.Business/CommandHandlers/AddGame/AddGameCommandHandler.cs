using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddGame;

public class AddGameCommandHandler : ICommandHandler<AddGameCommand, AddGameCommandReply>
{
    private readonly IRepository<Game, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly EditableCollections _editableCollections;
    private readonly TimeProvider _time;
    private readonly ILogger<AddGameCommandHandler> _logger;

    public AddGameCommandHandler(IRepository<Game, Guid> repository, IPictureStorageService pictureStorage,
        EditableCollections editableCollections, TimeProvider time, ILogger<AddGameCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _editableCollections = editableCollections;
        _time = time;
        _logger = logger;
    }

    public async Task<AddGameCommandReply> HandleAsync(AddGameCommand command, CancellationToken cancellationToken)
    {
        var collectionKey = await _editableCollections.GetKeyAsync(command.CollectionKey, cancellationToken);

        var game = Game.Create(
            collectionKey,
            title: command.Title,
            platform: command.Platform,
            edition: command.Edition,
            genres: command.Genres,
            developers: command.Developers,
            publishers: command.Publishers,
            series: command.Series,
            type: command.Type,
            ageRating: command.AgeRating,
            format: command.Format,
            players: command.Players,
            region: command.Region,
            condition: command.Condition,
            completeness: command.Completeness,
            status: command.Status,
            releaseDate: command.ReleaseDate,
            purchaseDate: command.PurchaseDate,
            purchasePrice: command.PurchasePrice,
            purchaseOrigin: command.PurchaseOrigin,
            playStatus: command.PlayStatus,
            completedOn: command.CompletedOn,
            notes: command.Notes,
            thumbnailUrl: command.ThumbnailUrl,
            catalogId: command.CatalogId,
            addedAt: _time.GetUtcNow().UtcDateTime);

        List<Guid> added = [];
        try
        {
            // The images go before the game: a picture of it always has an image.
            foreach (var content in command.Pictures)
            {
                // The validator only lets pictures through.
                var contentType = PictureFormat.ContentTypeOf(content)!;
                game = game.AddPicture(contentType);
                var pictureKey = game.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(game.CollectionKey, CollectionItemType.Game, game.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.ThumbnailPictureIndex is { } index)
                game = game.SelectThumbnail(added[index]);

            await _repository.SaveAsync(game, cancellationToken);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(game.CollectionKey, CollectionItemType.Game, game.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Added game {GameKey} with {PictureCount} pictures to the collection of {Owner}.",
            game.Key, added.Count, game.CollectionKey);

        return new AddGameCommandReply { Key = game.Key };
    }
}
