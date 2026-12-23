using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class UpdateGameTests
{
    [Fact]
    public void UpdateGame_ReplacesDetailsAndKeepsKeyAndCollection()
    {
        var game = SomeGame("Before");

        var updated = game.Update("Changed", "Game Boy", completeness: Completeness.Sealed);

        // By members: the genres list is a new (equal) instance after validation.
        updated.Should().BeEquivalentTo(game with { Title = "Changed", Platform = "Game Boy", Completeness = Completeness.Sealed },
            options => options.ComparingRecordsByMembers());
    }

    [Fact]
    public void UpdateGame_InvalidDetails_Throws()
    {
        SomeGame().Invoking(g => g.Update("", "Super Nintendo")).Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(Owner, true)]
    [InlineData("COLLECTOR@example.com", true)]
    [InlineData("somebody.else@example.com", false)]
    public void AnItem_IsOnlyInItsOwnCollection(string collectionKey, bool expected)
    {
        SomeGame().IsIn(collectionKey).Should().Be(expected);
    }
}
