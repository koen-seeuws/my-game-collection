using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Wishlist;

/// <summary>Puts items on a user's wishlist, to start a test with.</summary>
internal static class Wishes
{
    public static Task WishForAsync(this TestUser user, CollectionItemType kind, string name) => kind switch
    {
        CollectionItemType.Game => user.AddAsync(Items.Game(name) with { Status = CollectionStatus.Wishlist }),
        CollectionItemType.Console => user.AddAsync(Items.Console(name) with { Status = CollectionStatus.Wishlist }),
        CollectionItemType.Accessory => user.AddAsync(Items.Accessory(name) with { Status = CollectionStatus.Wishlist }),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
    };

    /// <summary>Adds an owned game, with an add-on that is still wished for.</summary>
    public static async Task WishForAddOnAsync(this TestUser user, string game, string addOn)
    {
        await user.AddAsync(Items.Game(game));
        await user.AddAsync(game, Items.AddOn(addOn) with { Status = CollectionStatus.Wishlist });
    }
}
