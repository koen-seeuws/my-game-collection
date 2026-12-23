namespace MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;

public record DeleteAddOnCommand : ICommand
{
    /// <summary>The game it is an add-on of.</summary>
    public required Guid GameKey { get; init; }

    public required Guid Key { get; init; }
}
