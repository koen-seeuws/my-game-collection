using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ChangeMemberRole;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.ChangeMemberRole;

public class ChangeMemberRoleCommandHandler : ICommandHandler<ChangeMemberRoleCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IUserContext _userContext;
    private readonly ILogger<ChangeMemberRoleCommandHandler> _logger;

    public ChangeMemberRoleCommandHandler(IRepository<GameCollection, string> repository, IUserContext userContext,
        ILogger<ChangeMemberRoleCommandHandler> logger)
    {
        _repository = repository;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(ChangeMemberRoleCommand command, CancellationToken cancellationToken)
    {
        // Always their own collection, so only the owner can do this.
        var collection = await _repository.GetAsync(_userContext.UserId, cancellationToken)
            ?? new GameCollection { Key = _userContext.UserId };

        await _repository.SaveAsync(collection.ChangeRole(command.UserId, command.Role), cancellationToken);

        _logger.LogInformation("The role of {UserId} in the collection of {Owner} is {Role} now.",
            command.UserId, collection.Key, command.Role);
    }
}
