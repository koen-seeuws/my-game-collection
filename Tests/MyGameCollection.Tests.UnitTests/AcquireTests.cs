using MyGameCollection.Core.Domain;
using MyGameCollection.Core.Domain.Abstractions;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

public class AcquireTests
{
    private static readonly DateOnly Today = new(2026, 11, 26);

    [Fact]
    public void AcquireGame_WishlistGame_BecomesOwnedWithPurchaseDetails()
    {
        var wished = SomeGame("Chrono Trigger", CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, 120m);

        acquired.Key.Should().Be(wished.Key);
        acquired.Title.Should().Be("Chrono Trigger");
        acquired.Status.Should().Be(CollectionStatus.Owned);
        acquired.PurchaseDate.Should().Be(Today);
        acquired.PurchasePrice.Should().Be(120m);
    }

    [Fact]
    public void AcquireGame_WithoutPrice_IsAllowed()
    {
        var wished = SomeGame(status: CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, null);

        acquired.PurchasePrice.Should().BeNull();
    }

    [Fact]
    public void AcquireGame_AlreadyOwned_ThrowsInvalidOperationException()
    {
        var owned = SomeGame(status: CollectionStatus.Owned);

        owned.Invoking(i => i.Acquire(Today, 10m)).Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AcquireGame_NegativePrice_Throws()
    {
        var wished = SomeGame(status: CollectionStatus.Wishlist);

        wished.Invoking(i => i.Acquire(Today, -5m)).Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AcquireConsole_WishlistConsole_BecomesOwnedWithPurchaseDetails()
    {
        var wished = SomeConsole("Dreamcast", CollectionStatus.Wishlist);

        var acquired = wished.Acquire(Today, 80m);

        acquired.Status.Should().Be(CollectionStatus.Owned);
        acquired.PurchaseDate.Should().Be(Today);
        acquired.PurchasePrice.Should().Be(80m);
    }

    [Fact]
    public void AcquireConsole_AlreadyOwned_ThrowsInvalidOperationException()
    {
        var owned = SomeConsole();

        owned.Invoking(i => i.Acquire(Today, null)).Should().Throw<InvalidOperationException>();
    }
}
