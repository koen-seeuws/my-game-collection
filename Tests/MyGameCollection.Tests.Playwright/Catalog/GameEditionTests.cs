using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Catalog;

public sealed class GameEditionTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Pick_AGameWithEditions_AsksWhichOneItIs()
    {
        await SignInAsync();

        var form = await PickGoatSimulatorAsync();

        await Expect(form.Root.GetByText("IGDB knows 3 editions of Goat Simulator 3.")).ToBeVisibleAsync();
        await Expect(form.Version("Standard edition")).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(form.Version("Pre-Udder Edition")).ToContainTextAsync("2022");
        await Expect(form.Version("Goat in a Box Edition")).ToBeVisibleAsync();
    }

    /// <summary>IGDB has no cover of the second one, which then gets the cover of the game.</summary>
    [Theory]
    [InlineData("Pre-Udder Edition", "/goat-udder.png")]
    [InlineData("Goat in a Box Edition", "/goat.png")]
    public async Task ChooseEdition_AndSave_KeepsTheEditionAndItsCover(string edition, string cover)
    {
        var user = await SignInAsync();
        var form = await PickGoatSimulatorAsync();
        await form.ReleasedOn("PlayStation 5").ClickAsync();

        await form.Version(edition).ClickAsync();
        await Expect(form.Field("Edition")).ToHaveValueAsync(edition);
        await form.SaveAsync();

        var game = await user.GetGameAsync("Goat Simulator 3");
        game.Edition.Should().Be(edition);
        game.ThumbnailUrl.Should().EndWith(cover);
    }

    [Fact]
    public async Task ChooseStandardEdition_AfterAnotherOne_EmptiesTheEdition()
    {
        await SignInAsync();
        var form = await PickGoatSimulatorAsync();
        await form.Version("Pre-Udder Edition").ClickAsync();
        await Expect(form.Field("Edition")).ToHaveValueAsync("Pre-Udder Edition");

        await form.Version("Standard edition").ClickAsync();

        await Expect(form.Field("Edition")).ToHaveValueAsync("");
        await Expect(form.Version("Standard edition")).ToHaveAttributeAsync("aria-pressed", "true");
    }

    private async Task<DialogElement> PickGoatSimulatorAsync()
    {
        var form = await App.OpenAddFormAsync("/games", "Add game");
        await form.PickFromCatalogAsync("Goat Simulator 3");
        return form;
    }
}
