using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Wishlist;

public sealed class DuplicateWishTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    [InlineData(CollectionItemType.Game, "game", "Title")]
    [InlineData(CollectionItemType.Console, "console", "System")]
    [InlineData(CollectionItemType.Accessory, "accessory", "Name")]
    public async Task Duplicate_AddsAnotherWish(CollectionItemType type, string kind, string nameLabel)
    {
        var user = await SignInAsync();
        await user.WishForAsync(type, "Holy grail");
        await App.OpenAsync("/wishlist");

        var form = await App.OpenDuplicateFormAsync("Holy grail", kind);
        await form.FillAsync(nameLabel, "Holy grail 2");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Holy grail 2' added.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Holy grail", "Holy grail 2"]);
    }
}
