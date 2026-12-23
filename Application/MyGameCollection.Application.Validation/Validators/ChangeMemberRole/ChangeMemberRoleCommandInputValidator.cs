using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ChangeMemberRole;

namespace MyGameCollection.Application.Validation.Validators.ChangeMemberRole;

public sealed class ChangeMemberRoleCommandInputValidator : CommandInputValidatorBase<ChangeMemberRoleCommand>
{
    public ChangeMemberRoleCommandInputValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.Role).MemberRole();
    }
}
