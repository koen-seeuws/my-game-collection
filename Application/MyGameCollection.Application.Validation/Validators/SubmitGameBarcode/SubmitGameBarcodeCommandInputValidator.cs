using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.SubmitGameBarcode;
using MyGameCollection.Application.Abstractions.Services.Barcodes;

namespace MyGameCollection.Application.Validation.Validators.SubmitGameBarcode;

public sealed class SubmitGameBarcodeCommandInputValidator : CommandInputValidatorBase<SubmitGameBarcodeCommand>
{
    public SubmitGameBarcodeCommandInputValidator()
    {
        RuleFor(c => c.Barcode)
            .Must(barcode => Barcode.TryParse(barcode, out _))
            .WithMessage("Enter the 8 to 14 digits under the stripes of the barcode.");
        RuleFor(c => c.CatalogGameId).GreaterThan(0).WithMessage("Pick the game from IGDB.");
        RuleFor(c => c.CatalogPlatformId).GreaterThan(0).WithMessage("Pick the platform the copy is for.");
    }
}
