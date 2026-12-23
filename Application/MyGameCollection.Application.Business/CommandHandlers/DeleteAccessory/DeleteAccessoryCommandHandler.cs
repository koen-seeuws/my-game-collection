using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Pictures;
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

        var pictures = collection.PicturesOf(CollectionItemType.Accessory, command.Key);
        collection.DeleteAccessory(command.Key);

        await _repository.SaveAsync(collection, cancellationToken);

        // Last: when this fails, the transaction is rolled back and the accessory is still there to delete again.
        await _pictureStorage.DeleteAllAsync(collection.AggregateKey, CollectionItemType.Accessory, command.Key,
            pictures.All.Select(p => p.Key), cancellationToken);

        _logger.LogInformation("Deleted accessory {AccessoryKey} and its {PictureCount} pictures from the collection of {Owner}.",
            command.Key, pictures.All.Count, owner);
    }
}
