using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmailChange;

namespace MyGameCollection.Application.Validation.Validators.ConfirmEmailChange;

public sealed class ConfirmEmailChangeCommandInputValidator : CommandInputValidatorBase<ConfirmEmailChangeCommand>
{
    public ConfirmEmailChangeCommandInputValidator()
    {
        RuleFor(c => c.Token).NotEmpty().WithMessage("This link is invalid.");
    }
}
