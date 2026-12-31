using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.AddConsole;

public class AddConsoleCommandHandler : ICommandHandler<AddConsoleCommand, AddConsoleCommandReply>
{
    private readonly IRepository<GameConsole, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly EditableCollections _editableCollections;
    private readonly TimeProvider _time;
    private readonly ILogger<AddConsoleCommandHandler> _logger;

    public AddConsoleCommandHandler(IRepository<GameConsole, Guid> repository, IPictureStorageService pictureStorage,
        EditableCollections editableCollections, TimeProvider time, ILogger<AddConsoleCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _editableCollections = editableCollections;
        _time = time;
        _logger = logger;
    }

    public async Task<AddConsoleCommandReply> HandleAsync(AddConsoleCommand command, CancellationToken cancellationToken)
    {
        var collectionKey = await _editableCollections.GetKeyAsync(command.CollectionKey, cancellationToken);

        var console = GameConsole.Create(
            collectionKey,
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
            catalogId: command.CatalogId,
            addedAt: _time.GetUtcNow().UtcDateTime);

        List<Guid> added = [];
        try
        {
            // The images go before the console: a picture of it always has an image.
            foreach (var content in command.Pictures)
            {
                // The validator only lets pictures through.
                var contentType = PictureFormat.ContentTypeOf(content)!;
                console = console.AddPicture(contentType);
                var pictureKey = console.Pictures.All[^1].Key;
                added.Add(pictureKey);

                using var image = new MemoryStream(content, writable: false);
                await _pictureStorage.UploadAsync(new PictureLocation(console.CollectionKey, CollectionItemType.Console, console.Key, pictureKey),
                    image, contentType, cancellationToken);
            }

            if (command.ThumbnailPictureIndex is { } index)
                console = console.SelectThumbnail(added[index]);

            await _repository.SaveAsync(console, cancellationToken);
        }
        catch
        {
            // Nothing is saved, so nothing refers to the new images.
            await _pictureStorage.TryDeleteAllAsync(console.CollectionKey, CollectionItemType.Console, console.Key, added, _logger);
            throw;
        }

        _logger.LogInformation("Added console {ConsoleKey} with {PictureCount} pictures to the collection of {Owner}.",
            console.Key, added.Count, console.CollectionKey);

        return new AddConsoleCommandReply { Key = console.Key };
    }
}
