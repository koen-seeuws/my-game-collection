using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireConsole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Business.Access;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AcquireConsole;

public class AcquireConsoleCommandHandler : ICommandHandler<AcquireConsoleCommand>
{
    private readonly EditableItems<GameConsole> _editableConsoles;
    private readonly IRepository<GameConsole, Guid> _repository;
    private readonly ILogger<AcquireConsoleCommandHandler> _logger;

    public AcquireConsoleCommandHandler(EditableItems<GameConsole> editableConsoles, IRepository<GameConsole, Guid> repository,
        ILogger<AcquireConsoleCommandHandler> logger)
    {
        _editableConsoles = editableConsoles;
        _repository = repository;
        _logger = logger;
    }

    public async Task HandleAsync(AcquireConsoleCommand command, CancellationToken cancellationToken)
    {
        var console = await _editableConsoles.GetAsync(command.Key, cancellationToken);

        console = console.Acquire(command.PurchaseDate, command.PurchasePrice, command.PurchaseOrigin);

        await _repository.SaveAsync(console, cancellationToken);

        _logger.LogInformation("Moved console {ConsoleKey} from the wishlist to the collection of {Owner}.", console.Key, console.CollectionKey);
    }
}
