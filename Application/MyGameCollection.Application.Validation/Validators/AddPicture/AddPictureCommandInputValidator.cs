using MyGameCollection.Application.Abstractions.Commands.AddPicture;

namespace MyGameCollection.Application.Validation.Validators.AddPicture;

public sealed class AddPictureCommandInputValidator : CommandInputValidatorBase<AddPictureCommand>
{
    public AddPictureCommandInputValidator()
    {
        RuleFor(c => c.ItemType).ItemType();
        RuleFor(c => c.ItemKey).ItemKey();
        RuleFor(c => c.Content).Picture();
    }
}
