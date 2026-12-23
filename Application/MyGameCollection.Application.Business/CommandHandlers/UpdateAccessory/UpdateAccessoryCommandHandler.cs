using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UpdateAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.UpdateAccessory;

public class UpdateAccessoryCommandHandler : ICommandHandler<UpdateAccessoryCommand>
{
    private readonly EditableItems<Accessory> _editableAccessories;
    private readonly IRepository<Accessory, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<UpdateAccessoryCommandHandler> _logger;

    public UpdateAccessoryCommandHandler(EditableItems<Accessory> editableAccessories, IRepository<Accessory, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<UpdateAccessoryCommandHandler> logger)
    {
        _editableAccessories = editableAccessories;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(UpdateAccessoryCommand command, CancellationToken cancellationToken)
    {
        var accessory = await _editableAccessories.GetAsync(command.Key, cancellationToken);
        accessory.EnsureUnchangedSince(command.Version);

        accessory = accessory.Update(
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

        // Before adding any: that makes room when the item has the most pictures it can have.
        var deleted = command.Pictures.Deleted.Where(accessory.Pictures.Contains).Distinct().ToList();
        accessory = accessory.DeletePictures(deleted);

        List<Guid> added = [];
        try
        {
            // The images go before the accessory: a picture of it always has an image.
            foreach (var content in command.Pictures.Added)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                accessory = accessory.AddPicture(contentType);
                var pictureKey = accessory.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.Pictures.Thumbnail is { } thumbnail)
                accessory = accessory.SelectThumbnail(thumbnail.AddedIndex is { } index ? added[index] : thumbnail.PictureKey);

            await _repository.SaveAsync(accessory, cancellationToken);

            // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
            // transaction is rolled back and the pictures are still there to delete again.
            await _pictureStorage.DeleteAllAsync(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key, deleted, CancellationToken.None);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Updated accessory {AccessoryKey} in the collection of {Owner}, with {AddedPictureCount} pictures added and {DeletedPictureCount} deleted.",
            accessory.Key, accessory.CollectionKey, added.Count, deleted.Count);
    }
}
