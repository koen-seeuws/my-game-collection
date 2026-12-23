using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.StopSharingCollection;

namespace MyGameCollection.Application.Validation.Validators.StopSharingCollection;

public sealed class StopSharingCollectionCommandInputValidator : CommandInputValidatorBase<StopSharingCollectionCommand>
{
    public StopSharingCollectionCommandInputValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
    }
}
