using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ShareCollection;
using MyGameCollection.Application.Abstractions.Persistence;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Core.Domain;

namespace MyGameCollection.Application.Business.CommandHandlers.ShareCollection;

public class ShareCollectionCommandHandler : ICommandHandler<ShareCollectionCommand>
{
    private readonly IRepository<GameCollection, string> _repository;
    private readonly IAccountService _accounts;
    private readonly IUserContext _userContext;
    private readonly ILogger<ShareCollectionCommandHandler> _logger;

    public ShareCollectionCommandHandler(IRepository<GameCollection, string> repository, IAccountService accounts,
        IUserContext userContext, ILogger<ShareCollectionCommandHandler> logger)
    {
        _repository = repository;
        _accounts = accounts;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task HandleAsync(ShareCollectionCommand command, CancellationToken cancellationToken)
    {
        // Not a KeyNotFoundException: the collection is there, only the person isn't.
        var account = await _accounts.FindAccountByEmailAsync(command.Email.Trim(), cancellationToken)
            ?? throw new InvalidOperationException("Nobody has an account with this email address. An administrator can invite them first.");

        // Somebody's collection is only stored once something is in it, or once it is shared.
        var collection = await _repository.GetAsync(_userContext.UserId, cancellationToken)
            ?? new GameCollection { Key = _userContext.UserId };

        await _repository.SaveAsync(collection.Share(account.UserId, command.Role), cancellationToken);

        _logger.LogInformation("The collection of {Owner} was shared with {UserId} as {Role}.",
            collection.Key, account.UserId, command.Role);
    }
}
