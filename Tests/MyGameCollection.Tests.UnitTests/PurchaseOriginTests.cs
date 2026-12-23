using MyGameCollection.Application.Abstractions.Commands.AddConsole;
using MyGameCollection.Application.Validation.Validators.AddConsole;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class PurchaseOriginTests
{
    private static readonly DateOnly Today = new(2026, 11, 27);

    [Fact]
    public void AddGame_WithoutOrigin_IsUnknown()
    {
        var game = Game.Create(Owner, "Super Metroid", "Super Nintendo");

        game.PurchaseOrigin.Should().BeNull();
    }

    [Theory]
    [InlineData(PurchaseOrigin.New)]
    [InlineData(PurchaseOrigin.Secondhand)]
    public void AddGame_PhysicalOwnedWithOrigin_StoresIt(PurchaseOrigin origin)
    {
        var game = Game.Create(Owner, "Super Metroid", "Super Nintendo", purchaseOrigin: origin);

        game.PurchaseOrigin.Should().Be(origin);
    }

    [Theory]
    [InlineData(GameFormat.Digital)]
    [InlineData(GameFormat.Subscription)]
    public void AddGame_NotPhysical_HasNoOrigin(GameFormat format)
    {
        var game = Game.Create(Owner, "Goat Simulator 3", "PlayStation 5", format: format, purchaseOrigin: PurchaseOrigin.Secondhand);

        game.PurchaseOrigin.Should().BeNull();
    }

    [Fact]
    public void AddGame_OnWishlist_HasNoOrigin()
    {
        var game = Game.Create(Owner, "Super Metroid", "Super Nintendo", status: CollectionStatus.Wishlist,
            purchaseOrigin: PurchaseOrigin.New);

        game.PurchaseOrigin.Should().BeNull();
    }

    [Fact]
    public void UpdateGame_ChangesTheOrigin()
    {
        var game = Game.Create(Owner, "Super Metroid", "Super Nintendo", purchaseOrigin: PurchaseOrigin.New);

        game = game.Update("Super Metroid", "Super Nintendo", purchaseOrigin: PurchaseOrigin.Secondhand);

        game.PurchaseOrigin.Should().Be(PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void AddConsole_WithOrigin_StoresIt()
    {
        var console = GameConsole.Create(Owner, "Super Nintendo", "Nintendo", purchaseOrigin: PurchaseOrigin.Secondhand);

        console.PurchaseOrigin.Should().Be(PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void UpdateConsole_OnWishlist_DropsTheOrigin()
    {
        var console = GameConsole.Create(Owner, "Super Nintendo", "Nintendo", purchaseOrigin: PurchaseOrigin.New);

        console = console.Update("Super Nintendo", "Nintendo", status: CollectionStatus.Wishlist,
            purchaseOrigin: PurchaseOrigin.New);

        console.PurchaseOrigin.Should().BeNull();
    }

    [Fact]
    public void AcquireGame_WithOrigin_StoresIt()
    {
        var wished = SomeGame("Chrono Trigger", CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, 120m, PurchaseOrigin.Secondhand);

        acquired.PurchaseOrigin.Should().Be(PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void AcquireGame_Digital_HasNoOrigin()
    {
        var wished = SomeGame("Chrono Trigger", CollectionStatus.Wishlist) with { Format = GameFormat.Digital };

        var acquired = wished.Acquire(Today, 9.99m, PurchaseOrigin.New);

        acquired.PurchaseOrigin.Should().BeNull();
    }

    [Fact]
    public void AcquireConsole_WithOrigin_StoresIt()
    {
        var wished = SomeConsole("Neo Geo AES", CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, 450m, PurchaseOrigin.Secondhand);

        acquired.PurchaseOrigin.Should().Be(PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void AddConsoleCommand_WithUnknownOrigin_IsInvalid()
    {
        var result = new AddConsoleCommandInputValidator().Validate(new AddConsoleCommand
        {
            Name = "Super Nintendo",
            Manufacturer = "Nintendo",
            PurchaseOrigin = (PurchaseOrigin)42
        });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(AddConsoleCommand.PurchaseOrigin));
    }
}
