using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Sharing;

/// <summary>A test about a collection that Peach shares with Mario.</summary>
public abstract class SharingTest(TestEnvironment environment) : PlaywrightTest(environment)
{
    protected SharingPage SharingPage => new(Page);

    protected SharedCollectionElement SharedCollection => new(Page);

    /// <summary>Signs in as Mario, who can open Peach's collection.</summary>
    protected async Task<(TestUser Owner, TestUser Member)> SignInAsMemberAsync(CollectionRole role)
    {
        var owner = await CreateUserAsync("Peach");
        var member = await SignInAsync();
        await owner.ShareWithAsync(member, role);
        return (owner, member);
    }

    /// <summary>Opens a page, e.g. "/games", of somebody else's collection.</summary>
    protected async Task OpenCollectionOfAsync(TestUser owner, string path) =>
        await App.OpenAsync($"{path}?collection={await owner.GetCollectionKeyAsync()}");

    /// <summary>Goes to the games of somebody who doesn't share them, and checks that they are not shown.</summary>
    protected async Task ExpectNoAccessToAsync(TestUser owner)
    {
        await Page.GotoAsync($"/games?collection={await owner.GetCollectionKeyAsync()}");
        await Expect(SharedCollection.NotSharedWarning).ToBeVisibleAsync();
        await Expect(App.ItemTitles).ToHaveCountAsync(0);
    }
}
