using MyGameCollection.Application.Abstractions.Commands.AddGame;
using MyGameCollection.Application.Validation.Validators.AddGame;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class GameFormatTests
{
    [Fact]
    public void AddGame_WithoutFormat_IsPhysical()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5");

        game.Format.Should().Be(GameFormat.Physical);
    }

    [Theory]
    [InlineData(GameFormat.Digital)]
    [InlineData(GameFormat.Subscription)]
    public void AddGame_WithFormat_StoresIt(GameFormat format)
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", format: format);

        game.Format.Should().Be(format);
    }

    [Fact]
    public void UpdateGame_ChangesTheFormat()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", format: GameFormat.Subscription);

        game = game.Update("Goat Simulator 3", "PlayStation 5", format: GameFormat.Digital);

        game.Format.Should().Be(GameFormat.Digital);
    }

    [Fact]
    public void AddGameCommand_WithUnknownFormat_IsInvalid()
    {
        var result = new AddGameCommandInputValidator().Validate(new AddGameCommand
        {
            Title = "Goat Simulator 3",
            Platform = "PlayStation 5",
            Format = (GameFormat)42
        });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(AddGameCommand.Format));
    }
}
