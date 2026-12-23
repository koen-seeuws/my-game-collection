using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteAddOn;

public class DeleteAddOnCommandHandler : ICommandHandler<DeleteAddOnCommand>
{
    private readonly EditableItems<Game> _editableGames;
    private readonly IRepository<Game, Guid> _repository;
    private readonly ILogger<DeleteAddOnCommandHandler> _logger;

    public DeleteAddOnCommandHandler(EditableItems<Game> editableGames, IRepository<Game, Guid> repository,
        ILogger<DeleteAddOnCommandHandler> logger)
    {
        _editableGames = editableGames;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteAddOnCommand command, CancellationToken cancellationToken)
    {
        var game = await _editableGames.GetAsync(command.GameKey, cancellationToken);

        game = game.DeleteAddOn(command.Key);

        await _repository.SaveAsync(game, cancellationToken);

        _logger.LogInformation("Deleted add-on {AddOnKey} of game {GameKey} from the collection of {Owner}.",
            command.Key, game.Key, game.CollectionKey);
    }
}
