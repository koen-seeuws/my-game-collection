using MyGameCollection.Application.Abstractions.Commands.ClearThumbnailUrl;

namespace MyGameCollection.Application.Validation.Validators.ClearThumbnailUrl;

public sealed class ClearThumbnailUrlCommandInputValidator : CommandInputValidatorBase<ClearThumbnailUrlCommand>
{
    public ClearThumbnailUrlCommandInputValidator()
    {
        RuleFor(c => c.ItemType).ItemType();
        RuleFor(c => c.ItemKey).ItemKey();
    }
}
