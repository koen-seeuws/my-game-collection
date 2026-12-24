using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmail;

namespace MyGameCollection.Application.Validation.Validators.ConfirmEmail;

public sealed class ConfirmEmailCommandInputValidator : CommandInputValidatorBase<ConfirmEmailCommand>
{
    public ConfirmEmailCommandInputValidator()
    {
        RuleFor(c => c.Token).NotEmpty().WithMessage("This link is invalid.");
    }
}
