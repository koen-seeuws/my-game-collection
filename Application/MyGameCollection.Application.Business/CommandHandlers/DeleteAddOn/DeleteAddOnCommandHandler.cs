using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.DeleteAddOn;

public class DeleteAddOnCommandHandler : ICommandHandler<DeleteAddOnCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;
    private readonly ILogger<DeleteAddOnCommandHandler> _logger;

    public DeleteAddOnCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext,
        ILogger<DeleteAddOnCommandHandler> logger)
    {
        _repository = repository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(DeleteAddOnCommand command, CancellationToken cancellationToken)
    {
        var owner = _userContext.UserId;
        var collection = await _repository.GetAsync(owner, cancellationToken)
            ?? throw new InvalidOperationException($"No game collection could be loaded for owner '{owner}'.");

        collection.DeleteAddOn(command.Key);

        await _repository.SaveAsync(collection, cancellationToken);

        _logger.LogInformation("Deleted add-on {AddOnKey} from the collection of {Owner}.", command.Key, owner);
    }
}
