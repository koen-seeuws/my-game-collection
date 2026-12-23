using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddAccessory;

public class AddAccessoryCommandHandler : ICommandHandler<AddAccessoryCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<AddAccessoryCommandHandler> _logger;

    public AddAccessoryCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext, ILogger<AddAccessoryCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(AddAccessoryCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var key = collection.AddAccessory(
            name: command.Name,
            type: command.Type,
            platform: command.Platform,
            manufacturer: command.Manufacturer,
            model: command.Model,
            colour: command.Colour,
            quantity: command.Quantity,
            region: command.Region,
            condition: command.Condition,
            completeness: command.Completeness,
            status: command.Status,
            purchaseDate: command.PurchaseDate,
            purchasePrice: command.PurchasePrice,
            purchaseOrigin: command.PurchaseOrigin,
            notes: command.Notes,
            thumbnailUrl: command.ThumbnailUrl);

        List<Guid> added = [];
        try
        {
            // The images go before the collection: a picture in there always has an image.
            foreach (var content in command.Pictures)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                var pictureKey = collection.AddPicture(CollectionItemType.Accessory, key, contentType);
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(collection.AggregateKey, CollectionItemType.Accessory, key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.ThumbnailPictureIndex is { } index)
                collection.SelectThumbnail(CollectionItemType.Accessory, key, added[index]);

            await _repository.SaveAsync(collection, cancellationToken);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(collection.AggregateKey, CollectionItemType.Accessory, key, added, _logger);
            throw;
        }

        _logger.LogInformation("Added accessory {AccessoryKey} with {PictureCount} pictures to the collection of {Owner}.",
            key, added.Count, owner);
    }
}
