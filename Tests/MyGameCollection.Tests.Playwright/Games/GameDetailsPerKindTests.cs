using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

/// <summary>The read-only details leave out what does not apply to a kind of game, e.g. the box of a download.</summary>
public sealed class GameDetailsPerKindTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Details_OfADigitalGame_SayNothingAboutABox()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Format = GameFormat.Digital, PurchasePrice = 19.99m });

        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Status).ToHaveTextAsync("Owned");
        await Expect(details.Detail("Format")).ToHaveTextAsync("Digital");
        await Expect(details.Detail("Price paid")).ToHaveTextAsync("19,99 €");
        await Expect(details.Detail("Completeness")).ToBeHiddenAsync();
        await Expect(details.Detail("Condition")).ToBeHiddenAsync();
        await Expect(details.Detail("Bought")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Details_OfASubscriptionGame_SayWhenItWasClaimed()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { Format = GameFormat.Subscription, PurchaseDate = new DateOnly(2024, 3, 9) });

        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Format")).ToHaveTextAsync("Subscription");
        await Expect(details.Detail("Claimed on")).ToHaveTextAsync("09/03/2024");
        await Expect(details.Detail("Purchased")).ToBeHiddenAsync();
        await Expect(details.Detail("Price paid")).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Details_OfACompletedGame_SayWhen()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PlayStatus = PlayStatus.HundredPercent, CompletedOn = new DateOnly(2024, 4, 9) });

        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync("Celeste");

        await Expect(details.Detail("Play status")).ToHaveTextAsync("100%");
        await Expect(details.Detail("Completed on")).ToHaveTextAsync("09/04/2024");
    }
}
