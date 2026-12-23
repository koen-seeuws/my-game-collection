using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddGame;

public class AddGameCommandHandler : ICommandHandler<AddGameCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<AddGameCommandHandler> _logger;

    public AddGameCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext, ILogger<AddGameCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(AddGameCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var key = collection.AddGame(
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

        List<Guid> added = [];
        try
        {
            // The images go before the collection: a picture in there always has an image.
            foreach (var content in command.Pictures)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                var pictureKey = collection.AddPicture(CollectionItemType.Game, key, contentType);
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(collection.AggregateKey, CollectionItemType.Game, key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.ThumbnailPictureIndex is { } index)
                collection.SelectThumbnail(CollectionItemType.Game, key, added[index]);

            await _repository.SaveAsync(collection, cancellationToken);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(collection.AggregateKey, CollectionItemType.Game, key, added, _logger);
            throw;
        }

        _logger.LogInformation("Added game {GameKey} with {PictureCount} pictures to the collection of {Owner}.",
            key, added.Count, owner);
    }
}
