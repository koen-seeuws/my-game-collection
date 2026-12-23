using MyGameCollection.Core.Domain;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class ConsoleTests
{
    [Fact]
    public void AddConsole_CreatesAConsoleWithNormalisedDetails()
    {
        var console = GameConsole.Create(Owner, " PlayStation ", " Sony ", model: "  ", colour: " Tribal Edition ");

        console.Key.Should().NotBeEmpty();
        console.CollectionKey.Should().Be(Owner);
        console.Name.Should().Be("PlayStation");
        console.Manufacturer.Should().Be("Sony");
        console.Model.Should().BeNull();
        console.Colour.Should().Be("Tribal Edition");
    }

    [Theory]
    [InlineData("", "Sony")]
    [InlineData("PlayStation", " ")]
    public void AddConsole_WithoutNameOrManufacturer_Throws(string name, string manufacturer)
    {
        FluentActions.Invoking(() => GameConsole.Create(Owner, name, manufacturer)).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void UpdateConsole_ReplacesDetails()
    {
        var console = SomeConsole("Mega Drive");

        var updated = console.Update("Mega Drive", "Sega", model: "Model 2", colour: "Pearl Pink");

        updated.Key.Should().Be(console.Key);
        updated.Model.Should().Be("Model 2");
        updated.Colour.Should().Be("Pearl Pink");
    }
}
