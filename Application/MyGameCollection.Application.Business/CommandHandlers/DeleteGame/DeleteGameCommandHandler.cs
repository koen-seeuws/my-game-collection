using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteGame;

public class DeleteGameCommandHandler : ICommandHandler<DeleteGameCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly IPictureStorageService _pictureStorage;
    private readonly ILogger<DeleteGameCommandHandler> _logger;

    public DeleteGameCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        IPictureStorageService pictureStorage, ILogger<DeleteGameCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _pictureStorage = pictureStorage;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteGameCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.Key, cancellationToken);

        await _repository.DeleteAsync(game, cancellationToken);

        // Last, as this can't be undone, and not stopped halfway when the browser goes away. When it fails, the
        // transaction is rolled back and the game is still there to delete again.
        await _pictureStorage.DeleteFolderAsync(new PictureFolder(game.CollectionKey, CollectionItemType.Game, game.Key),
            CancellationToken.None);

        _logger.LogInformation("Deleted game {GameKey} and its pictures from the collection of {Owner}.", game.Key, game.CollectionKey);
    }
}
