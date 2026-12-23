using MyGameCollection.Application.Abstractions.Commands.AddAccessory;
using MyGameCollection.Application.Validation.Validators.AddAccessory;
using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class AccessoryTests
{
    private static readonly DateOnly Today = new(2026, 11, 27);

    [Fact]
    public void AddAccessory_CreatesAnAccessoryWithNormalisedDetails()
    {
        var accessory = Accessory.Create(Owner, " Zapper ", AccessoryType.Peripheral, platform: " NES ", manufacturer: "  ",
            colour: " Orange ", quantity: 2);

        accessory.Key.Should().NotBeEmpty();
        accessory.CollectionKey.Should().Be(Owner);
        accessory.Name.Should().Be("Zapper");
        accessory.Type.Should().Be(AccessoryType.Peripheral);
        accessory.Platform.Should().Be("NES");
        accessory.Manufacturer.Should().BeNull();
        accessory.Colour.Should().Be("Orange");
        accessory.Quantity.Should().Be(2);
    }

    [Fact]
    public void AddAccessory_WithoutPlatform_WorksWithAnySystem()
    {
        var accessory = Accessory.Create(Owner, "HDMI cable", AccessoryType.CableOrPower, platform: " ");

        accessory.Platform.Should().BeNull();
    }

    [Fact]
    public void AddAccessory_WithoutName_Throws()
    {
        FluentActions.Invoking(() => Accessory.Create(Owner, " ")).Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(CollectionItemLimits.MaxAccessoryQuantity + 1)]
    public void AddAccessory_QuantityOutOfRange_Throws(int quantity)
    {
        FluentActions.Invoking(() => Accessory.Create(Owner, "Wii Remote", quantity: quantity))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AddAccessory_UnknownType_Throws()
    {
        FluentActions.Invoking(() => Accessory.Create(Owner, "Thing", (AccessoryType)99)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AddAccessory_OnWishlist_DropsPurchaseOrigin()
    {
        var accessory = Accessory.Create(Owner, "GameCube Controller", status: CollectionStatus.Wishlist, purchaseOrigin: PurchaseOrigin.New);

        accessory.PurchaseOrigin.Should().BeNull();
    }

    [Fact]
    public void UpdateAccessory_ReplacesDetails()
    {
        var accessory = SomeAccessory();

        var updated = accessory.Update("DualShock 2", AccessoryType.Controller, platform: "PlayStation 2",
            colour: "Ocean Blue", quantity: 3);

        updated.Key.Should().Be(accessory.Key);
        updated.Colour.Should().Be("Ocean Blue");
        updated.Quantity.Should().Be(3);
    }

    [Fact]
    public void AcquireAccessory_WishlistAccessory_BecomesOwnedWithPurchaseDetails()
    {
        var wished = SomeAccessory(status: CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, 25m, PurchaseOrigin.Secondhand);

        acquired.Status.Should().Be(CollectionStatus.Owned);
        acquired.PurchaseDate.Should().Be(Today);
        acquired.PurchasePrice.Should().Be(25m);
        acquired.PurchaseOrigin.Should().Be(PurchaseOrigin.Secondhand);
    }

    [Fact]
    public void AcquireAccessory_AlreadyOwned_ThrowsInvalidOperationException()
    {
        var owned = SomeAccessory();

        owned.Invoking(i => i.Acquire(Today, 10m)).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AcquireAccessory_NegativePrice_Throws()
    {
        var wished = SomeAccessory(status: CollectionStatus.Wishlist);

        wished.Invoking(i => i.Acquire(Today, -5m)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(CollectionItemLimits.MaxAccessoryQuantity + 1)]
    public void AddAccessoryCommand_QuantityOutOfRange_IsRejected(int quantity)
    {
        var result = new AddAccessoryCommandInputValidator().Validate(new AddAccessoryCommand
        {
            Name = "Wii Remote",
            Quantity = quantity
        });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(AddAccessoryCommand.Quantity));
    }

    [Fact]
    public void AddAccessoryCommand_WithOnlyAName_IsValid()
    {
        var result = new AddAccessoryCommandInputValidator().Validate(new AddAccessoryCommand { Name = "Memory Card" });

        result.IsValid.Should().BeTrue();
    }
}
