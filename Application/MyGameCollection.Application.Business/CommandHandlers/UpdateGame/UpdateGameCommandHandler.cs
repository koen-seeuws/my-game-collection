using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.UpdateGame;

public class UpdateGameCommandHandler : ICommandHandler<UpdateGameCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<UpdateGameCommandHandler> _logger;

    public UpdateGameCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<UpdateGameCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(UpdateGameCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.Key, cancellationToken);
        game.EnsureUnchangedSince(command.Version);

        game = game.Update(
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
            catalogId: command.CatalogId);

        // Before adding any: that makes room when the item has the most pictures it can have.
        var deleted = command.Pictures.Deleted.Where(game.Pictures.Contains).Distinct().ToList();
        game = game.DeletePictures(deleted);

        List<Guid> added = [];
        try
        {
            // The images go before the game: a picture of it always has an image.
            foreach (var content in command.Pictures.Added)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                game = game.AddPicture(contentType);
                var pictureKey = game.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(game.CollectionKey, CollectionItemType.Game, game.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.Pictures.Thumbnail is { } thumbnail)
                game = game.SelectThumbnail(thumbnail.AddedIndex is { } index ? added[index] : thumbnail.PictureKey);

            await _repository.SaveAsync(game, cancellationToken);

            // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
            // transaction is rolled back and the pictures are still there to delete again.
            await _pictureStorage.DeleteAllAsync(game.CollectionKey, CollectionItemType.Game, game.Key, deleted, CancellationToken.None);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(game.CollectionKey, CollectionItemType.Game, game.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Updated game {GameKey} in the collection of {Owner}, with {AddedPictureCount} pictures added and {DeletedPictureCount} deleted.",
            game.Key, game.CollectionKey, added.Count, deleted.Count);
    }
}
