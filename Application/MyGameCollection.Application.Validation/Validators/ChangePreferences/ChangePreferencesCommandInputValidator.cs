using MyGameCollection.Application.Abstractions.Commands.ChangePreferences;

namespace MyGameCollection.Application.Validation.Validators.ChangePreferences;

/// <summary>Nothing can be wrong with a preference that is only on or off, but every command needs a validator.</summary>
public sealed class ChangePreferencesCommandInputValidator : CommandInputValidatorBase<ChangePreferencesCommand>;
