using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteConsole;

public class DeleteConsoleCommandHandler : ICommandHandler<DeleteConsoleCommand>
{
    private readonly EditableItems<GameConsole> _editableConsoles;
    private readonly IRepository<GameConsole, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<DeleteConsoleCommandHandler> _logger;

    public DeleteConsoleCommandHandler(EditableItems<GameConsole> editableConsoles, IRepository<GameConsole, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<DeleteConsoleCommandHandler> logger)
    {
        _editableConsoles = editableConsoles;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteConsoleCommand command, CancellationToken cancellationToken)
    {
        var console = await _editableConsoles.GetAsync(command.Key, cancellationToken);

        await _repository.DeleteAsync(console, cancellationToken);

        // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
        // transaction is rolled back and the console is still there to delete again.
        await _pictureStorage.DeleteFolderAsync(new PictureFolder(console.CollectionKey, CollectionItemType.Console, console.Key),
            CancellationToken.None);

        _logger.LogInformation("Deleted console {ConsoleKey} and its pictures from the collection of {Owner}.", console.Key, console.CollectionKey);
    }
}
