using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UpdateGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.UpdateGame;

public class UpdateGameCommandHandler : ICommandHandler<UpdateGameCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<UpdateGameCommandHandler> _logger;

    public UpdateGameCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext, ILogger<UpdateGameCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(UpdateGameCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.UpdateGame(
            command.Key,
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
        var deleted = collection.DeletePictures(CollectionItemType.Game, command.Key, command.Pictures.Deleted);

        List<Guid> added = [];
        try
        {
            // The images go before the collection: a picture in there always has an image.
            foreach (var content in command.Pictures.Added)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                var pictureKey = collection.AddPicture(CollectionItemType.Game, command.Key, contentType);
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(collection.AggregateKey, CollectionItemType.Game, command.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.Pictures.Thumbnail is { } thumbnail)
                collection.SelectThumbnail(CollectionItemType.Game, command.Key, thumbnail.AddedIndex is { } index ? added[index] : thumbnail.PictureKey);

            await _repository.SaveAsync(collection, cancellationToken);

            // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
            // transaction is rolled back and the pictures are still there to delete again.
            await _pictureStorage.DeleteAllAsync(collection.AggregateKey, CollectionItemType.Game, command.Key, deleted, CancellationToken.None);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(collection.AggregateKey, CollectionItemType.Game, command.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Updated game {GameKey} in the collection of {Owner}, with {AddedPictureCount} pictures added and {DeletedPictureCount} deleted.",
            command.Key, owner, added.Count, deleted.Count);
    }
}
