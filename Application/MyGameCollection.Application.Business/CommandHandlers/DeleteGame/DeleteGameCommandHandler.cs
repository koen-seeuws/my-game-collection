using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteGame;

public class DeleteGameCommandHandler : ICommandHandler<DeleteGameCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<DeleteGameCommandHandler> _logger;

    public DeleteGameCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext, ILogger<DeleteGameCommandHandler> logger)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteGameCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        var pictures = collection.PicturesOf(CollectionItemType.Game, command.Key);
        collection.DeleteGame(command.Key);

        await _repository.SaveAsync(collection, cancellationToken);

        // Last: when this fails, the transaction is rolled back and the game is still there to delete again.
        await _pictureStorage.DeleteAllAsync(collection.AggregateKey, CollectionItemType.Game, command.Key,
            pictures.All.Select(p => p.Key), cancellationToken);

        _logger.LogInformation("Deleted game {GameKey} and its {PictureCount} pictures from the collection of {Owner}.",
            command.Key, pictures.All.Count, owner);
    }
}
