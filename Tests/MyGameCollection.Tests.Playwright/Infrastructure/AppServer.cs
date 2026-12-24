using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Presentation.Server;
using MyGameCollection.Presentation.Server.Controllers;
using MyGameCollection.Tests.Playwright.Fakes;

namespace MyGameCollection.Tests.Playwright.Infrastructure;

/// <summary>
/// The real server and browser app on a free local port, with an empty database and picture folder of its own. Only what
/// is on the internet is replaced: IGDB and ScanDex by <see cref="FakeCatalogServer"/>, Resend by
/// <see cref="FakeResendServer"/>, and other websites by <see cref="FakePictureDownloadService"/>.
/// </summary>
/// <remarks>Any class of the server tells the base class which app to start: "Program" is also the browser app's.</remarks>
public sealed class AppServer : WebApplicationFactory<GamesController>
{
    private readonly string _dataFolder = Directory.CreateTempSubdirectory("my-game-collection-tests-").FullName;
    private readonly FakeCatalogServer _catalog;
    private readonly FakeResendServer _resend;

    public AppServer(FakeCatalogServer catalog, FakeResendServer resend)
    {
        _catalog = catalog;
        _resend = resend;
        UseKestrel(0);
    }

    /// <summary>Everything the server logged, e.g. the link to create the first administrator.</summary>
    public RecordedLogs Logs { get; } = new();

    /// <summary>"localhost" rather than an IP address: browsers only allow the camera and clipboard there without HTTPS.</summary>
    public string BaseUrl => $"http://localhost:{ClientOptions.BaseAddress.Port}";

    /// <summary>The app itself only does this once somebody accepts the invite for the first administrator.</summary>
    public async Task CreateAdminRoleAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>().CreateAsync(new IdentityRole(AccountRoles.Admin));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // The app uses SQLite in development, and PostgreSQL otherwise.
        builder.UseEnvironment("Development");

        // These win from appsettings.json and from the developer's own user secrets.
        builder.UseSetting("ConnectionStrings:Database", $"Data Source={Path.Combine(_dataFolder, "games.db")}");
        builder.UseSetting("PictureStorage:Provider", nameof(PictureStorageProvider.Disk));
        builder.UseSetting("PictureStorage:Disk:Path", Path.Combine(_dataFolder, "pictures"));
        builder.UseSetting("PublicBaseUrl", "");
        builder.UseSetting("Culture", "en-BE");
        builder.UseSetting("Igdb:ClientId", "test");
        builder.UseSetting("Igdb:ClientSecret", "test");
        builder.UseSetting("Igdb:ApiBaseUrl", _catalog.IgdbUrl);
        builder.UseSetting("Igdb:TokenUrl", _catalog.TokenUrl);
        builder.UseSetting("ScanDex:AccessToken", "test");
        builder.UseSetting("ScanDex:ApiBaseUrl", _catalog.ScanDexUrl);
        builder.UseSetting("Resend:ApiKey", "test");
        builder.UseSetting("Resend:From", "My Game Collection <games@example.com>");
        builder.UseSetting("Resend:ApiBaseUrl", _resend.BaseUrl);

        builder.ConfigureLogging(logging => logging.ClearProviders().AddProvider(Logs));
        builder.ConfigureTestServices(services =>
            services.Replace(ServiceDescriptor.Singleton<IPictureDownloadService, FakePictureDownloadService>()));
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        try
        {
            Directory.Delete(_dataFolder, recursive: true);
        }
        catch (IOException)
        {
            // Still in use, e.g. by a virus scanner. It is only a temporary folder.
        }
    }
}
