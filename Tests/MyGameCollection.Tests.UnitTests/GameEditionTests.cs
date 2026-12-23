using MyGameCollection.Core.Domain;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class GameEditionTests
{
    [Fact]
    public void AddGame_WithoutEdition_IsTheStandardRelease()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5");

        game.Edition.Should().BeNull();
    }

    [Fact]
    public void AddGame_WithEdition_StoresItTrimmed()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", edition: "  Pre-Udder Edition ");

        game.Edition.Should().Be("Pre-Udder Edition");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddGame_WithBlankEdition_StoresNoEdition(string edition)
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", edition: edition);

        game.Edition.Should().BeNull();
    }

    [Fact]
    public void AddGame_WithTooLongEdition_Throws()
    {
        FluentActions.Invoking(() => Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", edition: new string('x', 101)))
            .Should().Throw<ArgumentException>()
            .WithParameterName("edition");
    }

    [Fact]
    public void UpdateGame_ChangesAndClearsTheEdition()
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5");

        game = game.Update("Goat Simulator 3", "PlayStation 5", edition: "Goat in a Box Edition");
        game.Edition.Should().Be("Goat in a Box Edition");

        game = game.Update("Goat Simulator 3", "PlayStation 5");
        game.Edition.Should().BeNull();
    }
}
