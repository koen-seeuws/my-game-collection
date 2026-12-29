using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ChangePreferences;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ChangePreferences;

[NonTransactional]
public class ChangePreferencesCommandHandler : ICommandHandler<ChangePreferencesCommand>
{
    private readonly IAccountService _accounts;
    private readonly IUserContext _userContext;

    public ChangePreferencesCommandHandler(IAccountService accounts, IUserContext userContext)
    {
        _accounts = accounts;
        _userContext = userContext;
    }

    public Task HandleAsync(ChangePreferencesCommand command, CancellationToken cancellationToken) =>
        _accounts.ChangePreferencesAsync(_userContext.UserId, command.CapitaliseNames, cancellationToken);
}
