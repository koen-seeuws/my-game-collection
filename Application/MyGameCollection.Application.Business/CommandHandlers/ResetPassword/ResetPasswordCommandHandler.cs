using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ResetPassword;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ResetPassword;

/// <summary>Runs for someone who can't sign in: the token from the email is the authorization.</summary>
[NonTransactional]
public class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, ResetPasswordCommandReply>
{
    private readonly IAccountService _accounts;

    public ResetPasswordCommandHandler(IAccountService accounts)
    {
        _accounts = accounts;
    }

    public async Task<ResetPasswordCommandReply> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken) =>
        new() { Errors = await _accounts.ResetPasswordAsync(command.UserId, command.Token, command.Password, cancellationToken) };
}
