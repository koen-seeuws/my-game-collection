using MyGameCollection.Application.Abstractions.Commands.AcquireAddOn;
using MyGameCollection.Application.Abstractions.Commands.AddAddOn;
using MyGameCollection.Application.Abstractions.Commands.DeleteAddOn;
using MyGameCollection.Application.Abstractions.Commands.UpdateAddOn;
using MyGameCollection.Application.Validation.Validators.AcquireAddOn;
using MyGameCollection.Application.Validation.Validators.AddAddOn;
using MyGameCollection.Application.Validation.Validators.DeleteAddOn;
using MyGameCollection.Application.Validation.Validators.UpdateAddOn;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class AddOnTests
{
    private static readonly DateOnly Today = new(2026, 11, 27);

    [Fact]
    public void AddAddOn_AddsItWithItsDetails()
    {
        var game = SomeGame("The Witcher 3").AddAddOn(" Hearts of Stone ", AddOnType.Expansion, GameFormat.Digital,
            purchasePrice: 9.99m, catalogId: 12503);

        var addOn = game.AddOns.Should().ContainSingle().Subject;
        addOn.Key.Should().NotBeEmpty();
        addOn.Title.Should().Be("Hearts of Stone");
        addOn.Type.Should().Be(AddOnType.Expansion);
        addOn.PurchasePrice.Should().Be(9.99m);
        addOn.CatalogId.Should().Be(12503);
    }

    [Fact]
    public void AddAddOn_WithoutTitle_Throws()
    {
        SomeGame().Invoking(g => g.AddAddOn(" ")).Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AddAddOn_DigitalOrWishlist_DropsPurchaseOrigin()
    {
        var game = SomeGame()
            .AddAddOn("Download", format: GameFormat.Digital, purchaseOrigin: PurchaseOrigin.Secondhand)
            .AddAddOn("Wished", format: GameFormat.Physical, status: CollectionStatus.Wishlist, purchaseOrigin: PurchaseOrigin.Secondhand)
            .AddAddOn("Box", format: GameFormat.Physical, purchaseOrigin: PurchaseOrigin.Secondhand);

        game.AddOns.Select(a => a.PurchaseOrigin).Should().Equal(null, null, PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void UpdateAddOn_ChangesItAndKeepsItsKeyAndPosition()
    {
        var game = SomeGame().AddAddOn("First").AddAddOn("Second").AddAddOn("Third");
        var keys = game.AddOns.Select(a => a.Key).ToList();

        game = game.UpdateAddOn(keys[1], "Season Pass", AddOnType.SeasonPass);

        game.AddOns.Select(a => (a.Key, a.Title, a.Type)).Should().Equal(
            (keys[0], "First", AddOnType.Dlc), (keys[1], "Season Pass", AddOnType.SeasonPass), (keys[2], "Third", AddOnType.Dlc));
    }

    [Fact]
    public void UpdateGame_KeepsItsAddOns()
    {
        var game = SomeGame().AddAddOn("Hearts of Stone");

        game = game.Update("The Witcher 3: Wild Hunt", "PC");

        game.AddOns.Should().ContainSingle().Which.Title.Should().Be("Hearts of Stone");
    }

    [Fact]
    public void AcquireAddOn_WishlistAddOn_BecomesOwned()
    {
        var game = SomeGame().AddAddOn("Blood and Wine", status: CollectionStatus.Wishlist);

        game = game.AcquireAddOn(game.AddOns[0].Key, Today, 19.99m);

        var addOn = game.AddOns.Should().ContainSingle().Subject;
        addOn.Status.Should().Be(CollectionStatus.Owned);
        addOn.PurchaseDate.Should().Be(Today);
        addOn.PurchasePrice.Should().Be(19.99m);
    }

    [Fact]
    public void AcquireAddOn_AlreadyOwned_ThrowsInvalidOperationException()
    {
        var game = SomeGame().AddAddOn("Blood and Wine");

        game.Invoking(g => g.AcquireAddOn(g.AddOns[0].Key, Today, null)).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void DeleteAddOn_RemovesOnlyThatAddOn()
    {
        var game = SomeGame().AddAddOn("Kept").AddAddOn("Deleted");
        var deleted = game.AddOns[1].Key;

        game = game.DeleteAddOn(deleted);

        game.AddOns.Should().ContainSingle().Which.Title.Should().Be("Kept");
        game.Invoking(g => g.DeleteAddOn(deleted)).Should().Throw<KeyNotFoundException>();
    }

    [Fact]
    public void AnAddOnOfAnotherGame_CannotBeChanged()
    {
        var other = SomeGame("Other").AddAddOn("Hearts of Stone", status: CollectionStatus.Wishlist).AddOns[0].Key;
        var game = SomeGame().AddAddOn("Blood and Wine");

        game.Invoking(g => g.UpdateAddOn(other, "Mine now")).Should().Throw<KeyNotFoundException>();
        game.Invoking(g => g.AcquireAddOn(other, Today, null)).Should().Throw<KeyNotFoundException>();
        game.Invoking(g => g.DeleteAddOn(other)).Should().Throw<KeyNotFoundException>();
    }

    [Fact]
    public void AddAddOnCommand_WithoutGameOrTitle_IsInvalid()
    {
        var validator = new AddAddOnCommandInputValidator();

        validator.Validate(new AddAddOnCommand { GameKey = Guid.NewGuid(), Title = "Hearts of Stone" }).IsValid.Should().BeTrue();
        validator.Validate(new AddAddOnCommand { GameKey = Guid.Empty, Title = "Hearts of Stone" }).IsValid.Should().BeFalse();
        validator.Validate(new AddAddOnCommand { GameKey = Guid.NewGuid(), Title = "" }).IsValid.Should().BeFalse();
        validator.Validate(new AddAddOnCommand { GameKey = Guid.NewGuid(), Title = "X", Type = (AddOnType)99 }).IsValid.Should().BeFalse();
    }

    [Fact]
    public void ChangingAnAddOn_WithoutItsGame_IsInvalid()
    {
        var key = Guid.NewGuid();

        new UpdateAddOnCommandInputValidator().Validate(new UpdateAddOnCommand { GameKey = Guid.Empty, Key = key, Version = 0, Title = "X" })
            .Errors.Should().ContainSingle(e => e.PropertyName == "GameKey");
        new AcquireAddOnCommandInputValidator().Validate(new AcquireAddOnCommand { GameKey = Guid.Empty, Key = key, PurchaseDate = Today })
            .Errors.Should().ContainSingle(e => e.PropertyName == "GameKey");
        new DeleteAddOnCommandInputValidator().Validate(new DeleteAddOnCommand { GameKey = Guid.Empty, Key = key })
            .Errors.Should().ContainSingle(e => e.PropertyName == "GameKey");
    }
}
