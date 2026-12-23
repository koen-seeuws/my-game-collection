using System.Net;
using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Fakes;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Pictures;

public sealed class SharedPicturesTests(TestEnvironment environment) : PicturesTest(environment)
{
    [Fact]
    public async Task Viewer_SeesThePictures_ButCannotChangeThem()
    {
        var (_, details) = await OpenSharedDetailsAsync(CollectionRole.Viewer);
        var pictures = new ItemPicturesElement(details);

        await Thumbnail.ExpectToShowAsync(TestPictures.Green);
        await pictures.Image(PictureNames.First).ExpectToShowAsync(TestPictures.Green);
        await pictures.Image(PictureNames.Second).ExpectToShowAsync(TestPictures.Blue);
        await Expect(pictures.ThumbnailButton(PictureNames.First)).ToHaveCountAsync(0);
        await Expect(pictures.DeleteButton(PictureNames.First)).ToHaveCountAsync(0);
        await Expect(pictures.AddPicturesButton).ToHaveCountAsync(0);
        await Expect(details.Button("Close")).ToBeVisibleAsync();
        await Expect(details.Button("Edit")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Editor_ChangesThePictures()
    {
        var (owner, form) = await OpenSharedDetailsAsync(CollectionRole.Editor);
        var before = await owner.GetGameAsync(Title);
        await form.EditAsync();
        var pictures = new ItemPicturesElement(form);

        await pictures.DeleteAsync(PictureNames.First);
        await pictures.AddAsync(GreenFile);
        await Expect(pictures.All).ToHaveCountAsync(2);
        await form.SaveAsync();

        await Thumbnail.ExpectToShowAsync(TestPictures.Blue);
        var after = await owner.GetGameAsync(Title);
        after.PictureKeys.Should().HaveCount(2).And.StartWith(before.PictureKeys[1]);
    }

    [Fact]
    public async Task Picture_IsOnlyAvailable_ToWhomTheCollectionIsSharedWith()
    {
        var owner = await CreateUserAsync("Mario");
        await owner.AddAsync(Items.Game(Title), TestPictures.Green);
        var game = await owner.GetGameAsync(Title);
        var picture = $"/api/pictures/{CollectionItemType.Game}/{game.Key}/{game.PictureKeys.Single()}";
        var viewer = await CreateUserAsync("Luigi");
        await owner.ShareWithAsync(viewer, CollectionRole.Viewer);

        (await GetStatusAsync(picture)).Should().Be(HttpStatusCode.Unauthorized);

        await SignInAsync(owner);
        (await GetStatusAsync(picture)).Should().Be(HttpStatusCode.OK);

        await SignInAsync(viewer);
        (await GetStatusAsync(picture)).Should().Be(HttpStatusCode.OK);

        await SignInAsync("Wario");
        (await GetStatusAsync(picture)).Should().Be(HttpStatusCode.NotFound);
    }

    /// <summary>Opens a game with a green and a blue picture, as somebody its collection is shared with.</summary>
    private async Task<(TestUser Owner, DialogElement Details)> OpenSharedDetailsAsync(CollectionRole role)
    {
        var owner = await CreateUserAsync("Peach");
        await owner.AddAsync(Items.Game(Title), TestPictures.Green, TestPictures.Blue);
        await owner.ShareWithAsync(await SignInAsync(), role);

        await App.OpenAsync($"/games?collection={await owner.GetCollectionKeyAsync()}");
        return (owner, await App.OpenDetailsAsync(Title));
    }

    /// <summary>Asks for something with the cookies of the browser window.</summary>
    private async Task<HttpStatusCode> GetStatusAsync(string url) => (HttpStatusCode)(await Context.APIRequest.GetAsync(url)).Status;
}
