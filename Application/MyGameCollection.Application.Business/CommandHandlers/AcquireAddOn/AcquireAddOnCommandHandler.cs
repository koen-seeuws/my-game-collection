using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AcquireAddOn;

public class AcquireAddOnCommandHandler : ICommandHandler<AcquireAddOnCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly ILogger<AcquireAddOnCommandHandler> _logger;

    public AcquireAddOnCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        ILogger<AcquireAddOnCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(AcquireAddOnCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.GameKey, cancellationToken);

        game = game.AcquireAddOn(command.Key, command.PurchaseDate, command.PurchasePrice, command.PurchaseOrigin);

        await _repository.SaveAsync(game, cancellationToken);

        _logger.LogInformation("Moved add-on {AddOnKey} of game {GameKey} from the wishlist to the collection of {Owner}.",
            command.Key, game.Key, game.CollectionKey);
    }
}
