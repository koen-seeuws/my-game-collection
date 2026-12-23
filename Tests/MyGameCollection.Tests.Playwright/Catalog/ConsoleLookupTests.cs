using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class ConsoleLookupTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    /// <summary>IGDB says this console is made by "70": the number of the company that was meant, Nintendo.</summary>
    [Fact]
    public async Task Search_ShowsWhoMadeTheConsoleAndWhenItCameOut()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/consoles", "Add console");

        await form.SearchCatalogAsync("switch");

        await Expect(form.CatalogResults).ToHaveCountAsync(1);
        await Expect(form.CatalogResults).ToContainTextAsync("Nintendo Switch (3 Mar 2017)");
        await Expect(form.CatalogResults).ToContainTextAsync("Nintendo · NX");
    }

    [Fact]
    public async Task Pick_AConsoleWithOneModel_FillsInTheFormWithoutAskingWhichModel()
    {
        await SignInAsync();
        var form = await App.OpenAddFormAsync("/consoles", "Add console");

        await form.PickFromCatalogAsync("Nintendo GameCube");

        await Expect(form.Field("System")).ToHaveValueAsync("GameCube");
        await Expect(form.Field("Manufacturer")).ToHaveValueAsync("Nintendo");
        await form.ExpectReleaseDateAsync(new DateOnly(2001, 9, 14));
        await Expect(form.Root.GetByText("Which model is it?")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Pick_AConsoleWithSeveralModels_AsksWhichOneItIs()
    {
        await SignInAsync();

        var form = await PickSwitchAsync();

        await Expect(form.Root.GetByText("IGDB knows 3 models of the Nintendo Switch.")).ToBeVisibleAsync();
        await Expect(form.Version("Initial version")).ToContainTextAsync("2017");
        await Expect(form.Version("Nintendo Switch Lite")).ToContainTextAsync("2019");
        await Expect(form.Version("Nintendo Switch OLED Model")).ToContainTextAsync("2021");
    }

    /// <summary>IGDB has no picture of the second one, which then gets the picture of the console.</summary>
    [Theory]
    [InlineData("Nintendo Switch Lite", "Lite", "2019-09-20", "/switch-lite.png")]
    [InlineData("Nintendo Switch OLED Model", "OLED Model", "2021-10-08", "/switch.png")]
    public async Task ChooseModel_AndSave_KeepsTheModel(string version, string model, string released, string picture)
    {
        var user = await SignInAsync();
        var form = await PickSwitchAsync();

        await form.Version(version).ClickAsync();
        await Expect(form.Field("Model / revision")).ToHaveValueAsync(model);
        await form.SaveAsync();

        var console = await user.GetConsoleAsync("Nintendo Switch");
        console.Should().BeEquivalentTo(new
        {
            CatalogId = FakeCatalog.NintendoSwitch,
            Manufacturer = "Nintendo",
            Model = model,
            ReleaseDate = ReleaseDateDto.FromDate(DateOnly.Parse(released))
        });
        console.ThumbnailUrl.Should().EndWith(picture);
    }

    [Fact]
    public async Task ChooseInitialModel_AfterAnotherOne_EmptiesTheModel()
    {
        await SignInAsync();
        var form = await PickSwitchAsync();
        await form.Version("Nintendo Switch Lite").ClickAsync();
        await Expect(form.Field("Model / revision")).ToHaveValueAsync("Lite");

        await form.Version("Initial version").ClickAsync();

        await Expect(form.Field("Model / revision")).ToHaveValueAsync("");
        await form.ExpectReleaseDateAsync(new DateOnly(2017, 3, 3));
    }

    private async Task<DialogElement> PickSwitchAsync()
    {
        var form = await App.OpenAddFormAsync("/consoles", "Add console");
        await form.PickFromCatalogAsync("Nintendo Switch");
        return form;
    }
}
