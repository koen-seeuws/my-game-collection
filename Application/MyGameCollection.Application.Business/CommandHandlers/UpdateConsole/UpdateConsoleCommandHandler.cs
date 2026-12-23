using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UpdateConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.UpdateConsole;

public class UpdateConsoleCommandHandler : ICommandHandler<UpdateConsoleCommand>
{
    private readonly EditableItems<GameConsole> _editableConsoles;
    private readonly IRepository<GameConsole, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<UpdateConsoleCommandHandler> _logger;

    public UpdateConsoleCommandHandler(EditableItems<GameConsole> editableConsoles, IRepository<GameConsole, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<UpdateConsoleCommandHandler> logger)
    {
        _editableConsoles = editableConsoles;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(UpdateConsoleCommand command, CancellationToken cancellationToken)
    {
        var console = await _editableConsoles.GetAsync(command.Key, cancellationToken);
        console.EnsureUnchangedSince(command.Version);

        console = console.Update(
            name: command.Name,
            manufacturer: command.Manufacturer,
            model: command.Model,
            colour: command.Colour,
            region: command.Region,
            condition: command.Condition,
            completeness: command.Completeness,
            status: command.Status,
            releaseDate: command.ReleaseDate,
            purchaseDate: command.PurchaseDate,
            purchasePrice: command.PurchasePrice,
            purchaseOrigin: command.PurchaseOrigin,
            notes: command.Notes,
            thumbnailUrl: command.ThumbnailUrl,
            catalogId: command.CatalogId);

        // Before adding any: that makes room when the item has the most pictures it can have.
        var deleted = command.Pictures.Deleted.Where(console.Pictures.Contains).Distinct().ToList();
        console = console.DeletePictures(deleted);

        List<Guid> added = [];
        try
        {
            // The images go before the console: a picture of it always has an image.
            foreach (var content in command.Pictures.Added)
            {
                var contentType = PictureFormat.ContentTypeOf(content)
                    ?? throw new ArgumentException("The file is not a picture that can be added.");
                console = console.AddPicture(contentType);
                var pictureKey = console.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(console.CollectionKey, CollectionItemType.Console, console.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.Pictures.Thumbnail is { } thumbnail)
                console = console.SelectThumbnail(thumbnail.AddedIndex is { } index ? added[index] : thumbnail.PictureKey);

            await _repository.SaveAsync(console, cancellationToken);

            // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
            // transaction is rolled back and the pictures are still there to delete again.
            await _pictureStorage.DeleteAllAsync(console.CollectionKey, CollectionItemType.Console, console.Key, deleted, CancellationToken.None);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(console.CollectionKey, CollectionItemType.Console, console.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Updated console {ConsoleKey} in the collection of {Owner}, with {AddedPictureCount} pictures added and {DeletedPictureCount} deleted.",
            console.Key, console.CollectionKey, added.Count, deleted.Count);
    }
}
