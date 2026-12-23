using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ShareCollection;

namespace MyGameCollection.Application.Validation.Validators.ShareCollection;

public sealed class ShareCollectionCommandInputValidator : CommandInputValidatorBase<ShareCollectionCommand>
{
    public ShareCollectionCommandInputValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Enter their email address.")
            .EmailAddress().WithMessage("Enter a valid email address.");
        RuleFor(c => c.Role).MemberRole();
    }
}
