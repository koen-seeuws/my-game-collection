using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.AcquireAccessory;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.AcquireAccessory;

public class AcquireAccessoryCommandHandler : ICommandHandler<AcquireAccessoryCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;
    private readonly ILogger<AcquireAccessoryCommandHandler> _logger;

    public AcquireAccessoryCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext,
        ILogger<AcquireAccessoryCommandHandler> logger)
    {
        _repository = repository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(AcquireAccessoryCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.AcquireAccessory(command.Key, command.PurchaseDate, command.PurchasePrice, command.PurchaseOrigin);

        await _repository.SaveAsync(collection, cancellationToken);

        _logger.LogInformation("Moved accessory {AccessoryKey} from the wishlist to the collection of {Owner}.", command.Key, owner);
    }
}
