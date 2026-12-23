using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.LeaveCollection;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.LeaveCollection;

public class LeaveCollectionCommandHandler : ICommandHandler<LeaveCollectionCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;
    private readonly ILogger<LeaveCollectionCommandHandler> _logger;

    public LeaveCollectionCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext,
        ILogger<LeaveCollectionCommandHandler> logger)
    {
        _repository = repository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(LeaveCollectionCommand command, CancellationToken cancellationToken)
    {
        // One that doesn't exist answers the same as one that is not shared with them.
        var collection = await _repository.GetAsync(command.CollectionKey, cancellationToken)
            ?? new GameCollection { Key = command.CollectionKey };

        await _repository.SaveAsync(collection.RemoveMember(_userContext.UserId), cancellationToken);

        _logger.LogInformation("{UserId} left the collection of {Owner}.", _userContext.UserId, collection.Key);
    }
}
