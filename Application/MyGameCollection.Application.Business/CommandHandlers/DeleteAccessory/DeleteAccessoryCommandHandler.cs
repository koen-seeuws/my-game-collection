using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteAccessory;

public class DeleteAccessoryCommandHandler : ICommandHandler<DeleteAccessoryCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<DeleteAccessoryCommandHandler> _logger;

    public DeleteAccessoryCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext, ILogger<DeleteAccessoryCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteAccessoryCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.DeleteAccessory(command.Key);

        await _repository.SaveAsync(collection, cancellationToken);

        // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
        // transaction is rolled back and the accessory is still there to delete again.
        await _pictureStorage.DeleteFolderAsync(new PictureFolder(collection.AggregateKey, CollectionItemType.Accessory, command.Key),
            CancellationToken.None);

        _logger.LogInformation("Deleted accessory {AccessoryKey} and its pictures from the collection of {Owner}.", command.Key, owner);
    }
}
