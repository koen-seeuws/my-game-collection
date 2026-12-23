using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Dashboard;

/// <summary>The figures at the top of the dashboard.</summary>
public sealed class DashboardFiguresTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private DashboardPage Dashboard => new(Page);

    [Fact]
    public async Task Games_CountsTheOwnedGamesWithTheirPlatformsAndAddOns()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades"));
        await user.AddAsync(Items.Game("Bloodborne", "PlayStation 4"));
        await user.AddAsync(Items.Game("Halo Infinite", "Xbox Series X") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync("Celeste", Items.AddOn("Farewell"));
        await user.AddAsync("Bloodborne", Items.AddOn("The Old Hunters"));

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("Games").Value).ToHaveTextAsync("3");
        await Expect(Dashboard.Stat("Games").Detail).ToHaveTextAsync("on 2 platforms · 2 add-ons");
    }

    [Fact]
    public async Task Consoles_CountsTheOwnedConsolesAndEveryAccessory()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("Nintendo Switch"));
        await user.AddAsync(Items.Console("PlayStation 4", "Sony"));
        await user.AddAsync(Items.Console("Xbox Series X", "Microsoft") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Accessory("Joy-Con") with { Quantity = 2 });
        await user.AddAsync(Items.Accessory("Pro Controller"));

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("Consoles").Value).ToHaveTextAsync("2");
        await Expect(Dashboard.Stat("Consoles").Detail).ToHaveTextAsync("+ 3 accessories");
    }

    [Fact]
    public async Task Wishlist_CountsEverythingThatIsWishedFor()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync("Celeste", Items.AddOn("Farewell") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Game("Bloodborne") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Console("Nintendo Switch") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Console("PlayStation 4", "Sony") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Accessory("Pro Controller") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("On the wishlist").Value).ToHaveTextAsync("6");
        await Expect(Dashboard.Stat("On the wishlist").Detail).ToHaveTextAsync("2 games, 2 consoles, 1 add-on, 1 accessory");
    }

    [Fact]
    public async Task TotalSpent_AddsUpThePricesOfEverythingOwned()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { PurchasePrice = 19.95m });
        await user.AddAsync(Items.Game("Hades"));
        await user.AddAsync("Celeste", Items.AddOn("Farewell") with { PurchasePrice = 5.50m });
        await user.AddAsync(Items.Console("Nintendo Switch") with { PurchasePrice = 200 });
        await user.AddAsync(Items.Accessory("Pro Controller") with { PurchasePrice = 60 });
        await user.AddAsync(Items.Console("PlayStation 5", "Sony") with { Status = CollectionStatus.Wishlist, PurchasePrice = 500 });

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("Total spent").Value).ToContainTextAsync("285,45");
    }

    [Fact]
    public async Task Figures_AreAboutTheUsersOwnCollectionOnly()
    {
        var other = await CreateUserAsync("Peach");
        await other.AddAsync(Items.Game("Bloodborne") with { PurchasePrice = 70 });
        await other.AddAsync(Items.Console("PlayStation 4", "Sony"));
        var user = await SignInAsync();
        await other.ShareWithAsync(user, CollectionRole.Editor);
        await user.AddAsync(Items.Game("Celeste") with { PurchasePrice = 19.95m });

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("Games").Value).ToHaveTextAsync("1");
        await Expect(Dashboard.Stat("Consoles").Value).ToHaveTextAsync("0");
        await Expect(Dashboard.Stat("Total spent").Value).ToContainTextAsync("19,95");
    }

    [Fact]
    public async Task Figures_OfOneThing_AreSingular()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await user.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await user.AddAsync(Items.Console("Nintendo Switch") with { Status = CollectionStatus.Wishlist });

        await App.OpenAsync("/");

        await Expect(Dashboard.Stat("Games").Detail).ToHaveTextAsync("on 1 platform");
        await Expect(Dashboard.Stat("On the wishlist").Detail).ToHaveTextAsync("1 game, 1 console");
    }
}
