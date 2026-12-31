using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddAccessory;

public class AddAccessoryCommandHandler : ICommandHandler<AddAccessoryCommand, AddAccessoryCommandReply>
{
    private readonly IRepository<Accessory, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly EditableCollections _editableCollections;
    private readonly TimeProvider _time;
    private readonly ILogger<AddAccessoryCommandHandler> _logger;

    public AddAccessoryCommandHandler(IRepository<Accessory, Guid> repository, IPictureStorageService pictureStorage,
        EditableCollections editableCollections, TimeProvider time, ILogger<AddAccessoryCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _editableCollections = editableCollections;
        _time = time;
        _logger = logger;
    }

    public async Task<AddAccessoryCommandReply> HandleAsync(AddAccessoryCommand command, CancellationToken cancellationToken)
    {
        var collectionKey = await _editableCollections.GetKeyAsync(command.CollectionKey, cancellationToken);

        var accessory = Accessory.Create(
            collectionKey,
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
            thumbnailUrl: command.ThumbnailUrl,
            addedAt: _time.GetUtcNow().UtcDateTime);

        List<Guid> added = [];
        try
        {
            // The images go before the accessory: a picture of it always has an image.
            foreach (var content in command.Pictures)
            {
                // The validator only lets pictures through.
                var contentType = PictureFormat.ContentTypeOf(content)!;
                accessory = accessory.AddPicture(contentType);
                var pictureKey = accessory.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.ThumbnailPictureIndex is { } index)
                accessory = accessory.SelectThumbnail(added[index]);

            await _repository.SaveAsync(accessory, cancellationToken);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Added accessory {AccessoryKey} with {PictureCount} pictures to the collection of {Owner}.",
            accessory.Key, added.Count, accessory.CollectionKey);

        return new AddAccessoryCommandReply { Key = accessory.Key };
    }
}
