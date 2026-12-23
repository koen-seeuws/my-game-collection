using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteAccessory;

public class DeleteAccessoryCommandHandler : ICommandHandler<DeleteAccessoryCommand>
{
    private readonly EditableItems<Accessory> _editableAccessories;
    private readonly IRepository<Accessory, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<DeleteAccessoryCommandHandler> _logger;

    public DeleteAccessoryCommandHandler(EditableItems<Accessory> editableAccessories, IRepository<Accessory, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<DeleteAccessoryCommandHandler> logger)
    {
        _editableAccessories = editableAccessories;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteAccessoryCommand command, CancellationToken cancellationToken)
    {
        var accessory = await _editableAccessories.GetAsync(command.Key, cancellationToken);

        await _repository.DeleteAsync(accessory, cancellationToken);

        // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
        // transaction is rolled back and the accessory is still there to delete again.
        await _pictureStorage.DeleteFolderAsync(new PictureFolder(accessory.CollectionKey, CollectionItemType.Accessory, accessory.Key),
            CancellationToken.None);

        _logger.LogInformation("Deleted accessory {AccessoryKey} and its pictures from the collection of {Owner}.", accessory.Key, accessory.CollectionKey);
    }
}
