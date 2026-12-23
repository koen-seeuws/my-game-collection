using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.Games;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

/// <summary>What the form asks about a copy depends on its format, whether it is owned, and how far it was played.</summary>
public sealed class GameCopyTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private static readonly AddGameRequest BoughtSecondhand = Items.Game("Celeste") with
    {
        PurchaseDate = new DateOnly(2024, 3, 9),
        PurchasePrice = 39.95m,
        PurchaseOrigin = PurchaseOrigin.Secondhand
    };

    [Fact]
    public async Task Format_ChangedToSubscription_AsksWhenItWasClaimedInsteadOfThePrice()
    {
        var user = await SignInAsync();
        await user.AddAsync(BoughtSecondhand);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.Option("Subscription").ClickAsync();

        await Expect(form.Field("Claimed on")).ToHaveValueAsync("09/03/2024");
        await Expect(form.Field("Purchase date")).ToBeHiddenAsync();
        await Expect(form.Field("Price paid")).ToBeHiddenAsync();
        await Expect(form.Option("Secondhand")).ToBeHiddenAsync();
        await Expect(form.Field("Completeness")).ToBeHiddenAsync();
        await form.SaveAsync();

        await Expect(App.Item("Celeste").Tags).ToHaveTextAsync(["Subscription"]);
        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Format = GameFormat.Subscription,
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = (decimal?)null,
            PurchaseOrigin = (PurchaseOrigin?)null
        });
    }

    [Fact]
    public async Task Format_ChangedToDigital_KeepsThePriceButNotThatItWasSecondhand()
    {
        var user = await SignInAsync();
        await user.AddAsync(BoughtSecondhand);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.Option("Digital").ClickAsync();
        await form.SaveAsync();

        await Expect(App.Item("Celeste").Tags).ToHaveTextAsync(["Digital"]);
        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Format = GameFormat.Digital,
            PurchasePrice = 39.95m,
            PurchaseOrigin = (PurchaseOrigin?)null
        });
    }

    [Fact]
    public async Task Status_ChangedToWishlist_ForgetsThePurchase()
    {
        var user = await SignInAsync();
        await user.AddAsync(BoughtSecondhand);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.ChooseAsync("Status", "Wishlist");
        await Expect(form.Field("Purchase date")).ToBeHiddenAsync();
        await Expect(form.Field("Price paid")).ToBeHiddenAsync();
        await form.SaveAsync();

        await Expect(App.Item("Celeste").WishlistBadge).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            Status = CollectionStatus.Wishlist,
            PurchaseDate = (DateOnly?)null,
            PurchasePrice = (decimal?)null,
            PurchaseOrigin = (PurchaseOrigin?)null
        });
    }

    [Fact]
    public async Task PlayStatus_Finished_AsksWhen()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PlayStatus = PlayStatus.Playing });
        var today = DateOnly.FromDateTime(DateTime.Today);
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await Expect(form.Field("Play status")).ToHaveValueAsync("Playing");
        await Expect(form.Field("Completed on")).ToBeHiddenAsync();

        await form.ChooseAsync("Play status", "100%");
        await form.PickDayAsync("Completed on", today.Day);
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new { PlayStatus = PlayStatus.HundredPercent, CompletedOn = today });
    }

    [Fact]
    public async Task PlayStatus_NoLongerFinished_ForgetsWhenItWas()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PlayStatus = PlayStatus.Completed, CompletedOn = new DateOnly(2024, 4, 9) });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await Expect(form.Field("Completed on")).ToHaveValueAsync("09/04/2024");

        await form.ChooseAsync("Play status", "Dropped");
        await Expect(form.Field("Completed on")).ToBeHiddenAsync();
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).Should().BeEquivalentTo(new
        {
            PlayStatus = PlayStatus.Dropped,
            CompletedOn = (DateOnly?)null
        });
    }
}
