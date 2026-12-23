using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class AddOnLookupTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private const string Game = "The Witcher 3";

    [Fact]
    public async Task Pick_AnAddOnOfTheGame_KeepsWhatIgdbKnows()
    {
        var user = await SignInAsync();
        var form = await OpenAddOnFormAsync(user, FakeCatalog.Witcher3);

        await form.ChooseAsync("Pick from IGDB (3 add-ons known)", "Hearts of Stone");
        await Expect(form.Field("Title")).ToHaveValueAsync("Hearts of Stone");
        await form.SaveAsync();

        var addOn = (await user.GetGameAsync(Game)).AddOns.Should().ContainSingle().Subject;
        addOn.Should().BeEquivalentTo(new
        {
            Title = "Hearts of Stone",
            Type = AddOnType.Expansion,
            ReleaseDate = new ReleaseDateDto(2015, 10, 13)
        });
        addOn.ThumbnailUrl.Should().EndWith("/hearts.png");
    }

    /// <summary>The first game is not from IGDB, and IGDB knows no add-ons of the second one.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData(FakeCatalog.SuperMarioOdyssey)]
    public async Task AddOnForm_WhenIgdbKnowsNoAddOnsOfTheGame_SearchesByItsTitle(long? catalogId)
    {
        var user = await SignInAsync();

        var form = await OpenAddOnFormAsync(user, catalogId);

        await Expect(form.Field("Find the add-on on IGDB")).ToHaveValueAsync(Game);
    }

    [Fact]
    public async Task Search_ShowsWhatKindOfAddOnItIsAndOfWhichGame()
    {
        var user = await SignInAsync();
        var form = await OpenAddOnFormAsync(user, catalogId: null);

        await form.Button("Search").ClickAsync();

        await Expect(form.CatalogResults).ToHaveCountAsync(3);
        await Expect(form.CatalogResults.Filter(new LocatorFilterOptions { HasText = "Hearts of Stone" }))
            .ToContainTextAsync("Expansion · The Witcher 3: Wild Hunt · 13 Oct 2015");
    }

    [Fact]
    public async Task Pick_ASearchResult_FillsInTheForm()
    {
        var user = await SignInAsync();
        var form = await OpenAddOnFormAsync(user, catalogId: null);

        await form.PickFromCatalogAsync("Blood and Wine");

        await Expect(form.Field("Title")).ToHaveValueAsync("Blood and Wine");
        await Expect(form.Field("Type")).ToHaveValueAsync("Expansion");
        await form.ExpectReleaseDateAsync(new DateOnly(2016, 5, 31));
    }

    private async Task<DialogElement> OpenAddOnFormAsync(TestUser user, long? catalogId)
    {
        await user.AddAsync(Items.Game(Game) with { CatalogId = catalogId });
        await App.OpenAsync("/games");
        var details = await App.OpenDetailsAsync(Game);
        await details.Button("Add DLC or expansion").ClickAsync();
        return App.Dialog($"Add-on for {Game}");
    }
}
