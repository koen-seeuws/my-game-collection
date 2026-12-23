using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireGame;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AcquireGame;

public class AcquireGameCommandHandler : ICommandHandler<AcquireGameCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly ILogger<AcquireGameCommandHandler> _logger;

    public AcquireGameCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        ILogger<AcquireGameCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(AcquireGameCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.Key, cancellationToken);

        game = game.Acquire(command.PurchaseDate, command.PurchasePrice, command.PurchaseOrigin);

        await _repository.SaveAsync(game, cancellationToken);

        _logger.LogInformation("Moved game {GameKey} from the wishlist to the collection of {Owner}.", game.Key, game.CollectionKey);
    }
}
