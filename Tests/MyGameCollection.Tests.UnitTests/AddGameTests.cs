using MyGameCollection.Core.Domain.Abstractions;
using MyGameCollection.Core.Domain;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class AddGameTests
{
    [Fact]
    public void AddGame_CreatesAGameWithGivenDetails()
    {
        var game = Game.Create(Owner, "Sonic the Hedgehog", "Mega Drive", releaseDate: new ReleaseDate(1991, 6, 23), purchasePrice: 15m);

        game.Key.Should().NotBeEmpty();
        game.CollectionKey.Should().Be(Owner);
        game.Title.Should().Be("Sonic the Hedgehog");
        game.Platform.Should().Be("Mega Drive");
        game.ReleaseDate.Should().Be(new ReleaseDate(1991, 6, 23));
        game.PurchasePrice.Should().Be(15m);
    }

    [Fact]
    public void AddGame_SameGameTwice_GetsItsOwnKey()
    {
        var first = Game.Create(Owner, "Super Mario World", "Super Nintendo");
        var second = Game.Create(Owner, "Super Mario World", "Super Nintendo");

        first.Key.Should().NotBe(second.Key);
    }

    [Fact]
    public void AddGame_TrimsTextAndDropsBlankOptionalText()
    {
        var game = Game.Create(Owner, "  Zelda  ", "  NES ", notes: "   ");

        game.Title.Should().Be("Zelda");
        game.Platform.Should().Be("NES");
        game.Notes.Should().BeNull();
    }

    [Theory]
    [InlineData("", "NES")]
    [InlineData("   ", "NES")]
    [InlineData("Zelda", "")]
    public void AddGame_WithoutTitleOrPlatform_Throws(string title, string platform)
    {
        FluentActions.Invoking(() => Game.Create(Owner, title, platform)).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddGame_WithTooLongTitle_Throws()
    {
        FluentActions.Invoking(() => Game.Create(Owner, new string('x', 201), "Super Nintendo")).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddGame_WithNegativePrice_Throws()
    {
        FluentActions.Invoking(() => Game.Create(Owner, "Super Mario World", "Super Nintendo", purchasePrice: -1m))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(1949)]
    [InlineData(2101)]
    public void AddGame_WithImplausibleReleaseYear_Throws(int year)
    {
        FluentActions.Invoking(() => Game.Create(Owner, "Super Mario World", "Super Nintendo", releaseDate: new ReleaseDate(year)))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AddGame_WithThumbnailUrl_KeepsTrimmedUrl()
    {
        var game = Game.Create(Owner, "Super Mario World", "Super Nintendo", thumbnailUrl: "  https://images.igdb.com/igdb/image/upload/t_cover_big/co1.png ");

        game.ThumbnailUrl.Should().Be("https://images.igdb.com/igdb/image/upload/t_cover_big/co1.png");
    }

    [Fact]
    public void AddGame_WithBlankThumbnailUrl_DropsIt()
    {
        var game = Game.Create(Owner, "Super Mario World", "Super Nintendo", thumbnailUrl: "  ");

        game.ThumbnailUrl.Should().BeNull();
    }

    [Theory]
    [InlineData("not a url")]
    [InlineData("/relative/cover.png")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://example.com/cover.png")]
    public void AddGame_WithInvalidThumbnailUrl_Throws(string url)
    {
        FluentActions.Invoking(() => Game.Create(Owner, "Super Mario World", "Super Nintendo", thumbnailUrl: url))
            .Should().Throw<ArgumentException>();
    }
}
