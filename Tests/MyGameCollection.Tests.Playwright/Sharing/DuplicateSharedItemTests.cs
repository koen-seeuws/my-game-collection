using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Sharing;

public sealed class DuplicateSharedItemTests(TestEnvironment environment) : SharingTest(environment)
{
    [Fact]
    public async Task Editor_Duplicating_AddsTheCopyToTheCollectionOfTheOwner()
    {
        var (owner, editor) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste") with { PurchasePrice = 39.95m, Notes = "From the flea market." }, TestPictures.Green);
        await OpenCollectionOfAsync(owner, "/games");

        var form = await App.OpenDuplicateFormAsync("Celeste", "game");
        await form.FillAsync("Title", "Celeste for Luigi");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Celeste for Luigi' added.");
        await Expect(App.ItemTitles).ToHaveTextAsync(["Celeste", "Celeste for Luigi"]);
        var copy = await owner.GetGameAsync("Celeste for Luigi");
        copy.Should().BeEquivalentTo(new { PurchasePrice = 39.95m, Notes = "From the flea market." });
        copy.PictureKeys.Should().ContainSingle();
        (await editor.GetGamesAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Duplicating_GoingBackToTheOwnCollection_ClosesTheForm()
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Editor);
        await owner.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        await SharedCollection.PickAsync(owner.Name);
        await App.OpenDuplicateFormAsync("Celeste", "game");

        await Page.GoBackAsync();

        await Expect(SharedCollection.Banner).ToHaveCountAsync(0);
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
        await App.Button("Add game").ClickAsync();
        await Expect(App.Dialog("Add game").Root).ToBeVisibleAsync();
    }

    [Theory]
    [InlineData("/games", "Celeste")]
    [InlineData("/consoles", "Nintendo Switch")]
    [InlineData("/accessories", "Pro Controller")]
    [InlineData("/wishlist", "Hades")]
    public async Task Viewer_CanNotDuplicate(string path, string item)
    {
        var (owner, _) = await SignInAsMemberAsync(CollectionRole.Viewer);
        await owner.AddAsync(Items.Game("Celeste"));
        await owner.AddAsync(Items.Console("Nintendo Switch"));
        await owner.AddAsync(Items.Accessory("Pro Controller"));
        await owner.AddAsync(Items.Game("Hades") with { Status = CollectionStatus.Wishlist });
        await OpenCollectionOfAsync(owner, path);

        var details = await App.OpenDetailsAsync(item);

        await Expect(details.Button("Close")).ToBeVisibleAsync();
        await Expect(details.Button("Duplicate")).ToHaveCountAsync(0);
    }
}
