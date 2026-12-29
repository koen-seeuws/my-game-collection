using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Wishlist;

public sealed class WishlistItemTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    [InlineData(CollectionItemType.Game)]
    [InlineData(CollectionItemType.Console)]
    [InlineData(CollectionItemType.Accessory)]
    public async Task Open_ShowsTheDetails_WithoutAPurchase(CollectionItemType kind)
    {
        var user = await SignInAsync();
        await user.WishForAsync(kind, "Holy grail");
        await user.SetAddedAtAsync("Holy grail", new DateTime(2026, 12, 23, 12, 0, 0, DateTimeKind.Utc));
        await App.OpenAsync("/wishlist");

        var details = await App.OpenDetailsAsync("Holy grail");

        await Expect(details.Status).ToHaveTextAsync("Wishlist");
        await Expect(details.Detail("Completeness")).ToHaveTextAsync("Complete in box");
        await Expect(details.Detail("Added on")).ToHaveTextAsync("23/12/2026");
        await Expect(details.Detail("Condition")).ToBeHiddenAsync();
        await Expect(details.Detail("Purchased")).ToBeHiddenAsync();
        await Expect(details.Detail("Price paid")).ToBeHiddenAsync();
        await Expect(details.Detail("Bought")).ToBeHiddenAsync();
    }

    [Theory]
    [InlineData(CollectionItemType.Game)]
    [InlineData(CollectionItemType.Console)]
    [InlineData(CollectionItemType.Accessory)]
    public async Task Card_OnlyOffersToOpenOrGetTheItem(CollectionItemType kind)
    {
        var user = await SignInAsync();
        await user.WishForAsync(kind, "Holy grail");
        await App.OpenAsync("/wishlist");

        await ExpectOnlyOpenAndGotItAsync("Holy grail");
    }

    [Fact]
    public async Task CardOfAnAddOn_OnlyOffersToOpenOrGetIt()
    {
        var user = await SignInAsync();
        await user.WishForAddOnAsync("Celeste", "Farewell");
        await App.OpenAsync("/wishlist");

        await ExpectOnlyOpenAndGotItAsync("Farewell");
    }

    [Fact]
    public async Task Edit_ToOwned_TakesTheGameOffTheWishlist()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        await App.OpenAsync("/wishlist");

        var dialog = await App.OpenEditFormAsync("Celeste");
        await dialog.ChooseAsync("Status", "Owned");
        await dialog.SaveAsync();

        await App.ExpectMessageAsync("'Celeste' updated.");
        await Expect(Page.GetByText("No games on the wishlist.")).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).Status.Should().Be(CollectionStatus.Owned);
    }

    [Fact]
    public async Task OpenAddOn_LetsItBeEditedRightAway()
    {
        var user = await SignInAsync();
        await user.WishForAddOnAsync("Celeste", "Farewel");
        await App.OpenAsync("/wishlist");

        var form = await App.OpenDetailsAsync("Farewel");
        await form.FillAsync("Title", "Farewell");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Farewell' updated.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Farewell"]);
    }

    [Theory]
    [InlineData(CollectionItemType.Game, "No games on the wishlist.")]
    [InlineData(CollectionItemType.Console, "No consoles on the wishlist.")]
    [InlineData(CollectionItemType.Accessory, "No accessories on the wishlist.")]
    public async Task Delete_Confirmed_RemovesTheItem(CollectionItemType kind, string emptyText)
    {
        var user = await SignInAsync();
        await user.WishForAsync(kind, "Holy grail");
        await App.OpenAsync("/wishlist");

        var question = await App.AskToDeleteAsync("Holy grail");
        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Holy grail' deleted.");
        await Expect(App.Dialog("Holy grail").Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
        await Expect(Page.GetByText(emptyText)).ToBeVisibleAsync();
    }

    [Fact]
    public async Task DeleteAddOn_Confirmed_KeepsItsGame()
    {
        var user = await SignInAsync();
        await user.WishForAddOnAsync("Celeste", "Farewell");
        await App.OpenAsync("/wishlist");

        var question = await App.AskToDeleteAsync("Farewell");
        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Farewell' deleted.");
        await Expect(App.Dialog("Farewell").Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
        (await user.GetGameAsync("Celeste")).AddOns.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteAddOn_Cancelled_KeepsWhatWasTyped()
    {
        var user = await SignInAsync();
        await user.WishForAddOnAsync("Celeste", "Farewell");
        await App.OpenAsync("/wishlist");
        var form = await App.OpenDetailsAsync("Farewell");

        await form.FillAsync("Notes", "Still typing.");
        await form.Button("Delete").ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Cancel");

        await Expect(form.Field("Notes")).ToHaveValueAsync("Still typing.");
        await form.SaveAsync();
        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle(addOn => addOn.Notes == "Still typing.");
    }

    [Theory]
    [InlineData("Celeste")]
    [InlineData("Farewell")]
    public async Task Delete_ItemThatWasDeletedMeanwhile_SaysItNoLongerExists(string title)
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        await user.AddAsync("Celeste", Items.AddOn("Farewell") with { Status = CollectionStatus.Wishlist });
        await user.WishForAsync(CollectionItemType.Game, "Hades");
        await App.OpenAsync("/wishlist");
        var question = await App.AskToDeleteAsync(title);
        await user.DeleteGameAsync("Celeste");

        await question.ConfirmAsync("Delete");

        await App.ExpectMessageAsync("That item no longer exists.");
        await Expect(App.Dialog(title).Root).ToBeHiddenAsync();
        await Expect(App.ItemTitles).ToHaveTextAsync(["Hades"]);
    }

    [Fact]
    public async Task Delete_Cancelled_KeepsTheItem()
    {
        var user = await SignInAsync();
        await user.WishForAsync(CollectionItemType.Game, "Celeste");
        await App.OpenAsync("/wishlist");

        var question = await App.AskToDeleteAsync("Celeste");
        await Expect(question.Root.GetByText("Are you sure you want to delete 'Celeste'?")).ToBeVisibleAsync();
        await question.ConfirmAsync("Cancel");

        await Expect(App.Dialog("Celeste").Button("Edit")).ToBeVisibleAsync();
        await Expect(App.Item("Celeste").Root).ToBeVisibleAsync();
        (await user.GetGamesAsync()).Should().ContainSingle();
    }

    [Fact]
    public async Task Open_ShowsThePlayStatus()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Status = CollectionStatus.Wishlist, PlayStatus = PlayStatus.OnHold });
        await App.OpenAsync("/wishlist");

        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Play status")).ToHaveTextAsync("On hold");
    }

    private async Task ExpectOnlyOpenAndGotItAsync(string title)
    {
        await Expect(App.Item(title).OpenButton).ToBeVisibleAsync();
        await Expect(App.Item(title).GotItButton).ToBeVisibleAsync();
        await Expect(App.Item(title).Buttons).ToHaveCountAsync(2);
    }
}
