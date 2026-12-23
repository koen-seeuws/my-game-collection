using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

/// <summary>A game that came out on several platforms, at another time in every region.</summary>
public sealed class GamePlatformAndRegionTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Pick_AGameOnSeveralPlatforms_LetsTheUserChoose()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.PickFromCatalogAsync("Resident Evil 4");

        await Expect(form.Root.GetByText("Released on:")).ToBeVisibleAsync();
        await Expect(form.ReleasedOn("GameCube")).ToBeVisibleAsync();
        await Expect(form.ReleasedOn("PlayStation 2")).ToBeVisibleAsync();
        await Expect(form.Field("Platform")).ToHaveValueAsync("");
    }

    [Theory]
    [InlineData("GameCube", "2005-03-18")]
    [InlineData("PlayStation 2", "2005-11-04")]
    public async Task ChoosePlatform_FillsInWhenTheGameCameOutOnIt(string platform, string released)
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");

        await form.PickFromCatalogAsync("Resident Evil 4");
        await form.ReleasedOn(platform).ClickAsync();

        await Expect(form.Field("Platform")).ToHaveValueAsync(platform);
        await form.ExpectReleaseDateAsync(DateOnly.Parse(released));
    }

    [Fact]
    public async Task Pick_AGameOnOnePlatformInTheCollection_ChoosesItByTheNameUsedThere()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Metroid Prime", platform: "Nintendo GameCube"));
        await App.OpenAsync("/games");
        // The form only knows the platforms of games that are loaded.
        await Expect(App.Item("Metroid Prime").Root).ToBeVisibleAsync();

        await App.Button("Add game").ClickAsync();
        var form = App.Dialog("Add game");
        await form.PickFromCatalogAsync("Resident Evil 4");

        await Expect(form.Field("Platform")).ToHaveValueAsync("Nintendo GameCube");
    }

    [Theory]
    [InlineData("NTSC-U", "2005-01-11", "ESRB M")]
    [InlineData("NTSC-J", "2005-01-27", "CERO Z")]
    public async Task ChooseRegion_FillsInTheReleaseDateAndAgeRatingThere(string region, string released, string ageRating)
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/games", "Add game");
        await form.PickFromCatalogAsync("Resident Evil 4");
        await form.ReleasedOn("GameCube").ClickAsync();
        await Expect(form.Field("Age rating")).ToHaveValueAsync("PEGI 18");

        await form.ChooseAsync("Region", region);

        await Expect(form.Field("Age rating")).ToHaveValueAsync(ageRating);
        await Expect(form.Root.GetByText($"Filled in from IGDB for {region}")).ToBeVisibleAsync();
        await form.ExpectReleaseDateAsync(DateOnly.Parse(released));
    }
}
