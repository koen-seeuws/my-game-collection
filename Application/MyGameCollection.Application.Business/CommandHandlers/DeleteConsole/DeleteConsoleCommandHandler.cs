using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteConsole;

public class DeleteConsoleCommandHandler : ICommandHandler<DeleteConsoleCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;

    public DeleteConsoleCommandHandler(IRepository<GameCollection, string> repository, IPictureStorageService pictureStorage,
        IUserContext userContext)
    {
        _repository = repository;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
    }

    public async Task HandleAsync(DeleteConsoleCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.DeleteConsole(command.Key);

        await _repository.SaveAsync(collection, cancellationToken);

        // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
        // transaction is rolled back and the console is still there to delete again.
        await _pictureStorage.DeleteFolderAsync(new PictureFolder(collection.AggregateKey, CollectionItemType.Console, command.Key),
            CancellationToken.None);
    }
}
