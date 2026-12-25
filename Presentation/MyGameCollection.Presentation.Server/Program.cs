using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.CreateFirstAdminInvite;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business;
using MyGameCollection.Infrastructure.AzureBlobStorage;
using MyGameCollection.Infrastructure.DiskStorage;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Infrastructure.IGDB;
using MyGameCollection.Infrastructure.Migrations;
using MyGameCollection.Infrastructure.PictureDownload;
using MyGameCollection.Infrastructure.Resend;
using MyGameCollection.Infrastructure.ScanDex;
using MyGameCollection.Presentation.Server;
using MyGameCollection.Presentation.Server.Api;
using MyGameCollection.Presentation.Server.Components;
using MyGameCollection.Presentation.Server.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGameCollectionApplicationServices();

var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("The connection string 'Database' is missing.");
var databaseProvider = builder.Environment.IsDevelopment() ? DatabaseProvider.Sqlite : DatabaseProvider.Postgres;
if (databaseProvider == DatabaseProvider.Sqlite)
{
    builder.Services.AddSqlLitePersistenceServices(builder.Configuration);
    builder.Services.AddAccountServices(options => options.UseSqlite(connectionString));
}
else
{
    builder.Services.AddPostgresPersistenceServices(builder.Configuration);
    builder.Services.AddAccountServices(options => options.UseNpgsql(connectionString));
}

// Where the owners' own pictures are kept.
var pictureStorageProvider = builder.Configuration.GetValue("PictureStorage:Provider", PictureStorageProvider.Disk);
switch (pictureStorageProvider)
{
    case PictureStorageProvider.AzureBlobStorage:
        builder.Services.AddAzureBlobPictureStorage(builder.Configuration);
        break;
    default:
        builder.Services.AddDiskPictureStorage(builder.Configuration);
        break;
}

// Adding a picture from another website.
builder.Services.AddPictureDownload();

// Prefilling the add game / console forms from an IGDB search.
builder.Services.AddIgdbServices(builder.Configuration);
builder.Services.AddScanDexServices(builder.Configuration);

// Emailing invites, and links to choose a new password or to confirm an email address.
builder.Services.AddResendServices(builder.Configuration);
builder.Services.AddSingleton<IAccountLinks, AccountLinks>();
builder.Services.AddSingleton<PasswordResetQueue>();
builder.Services.AddHostedService(services => services.GetRequiredService<PasswordResetQueue>());

// Who is signed in: taken from the login cookie of each request.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, HttpUserContext>();
builder.Services.AddSingleton<LoginCookie>();

// The API answers 401/403 instead of redirecting to the sign-in page, so the browser app can handle it.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context => ReplyOrRedirect(context, StatusCodes.Status401Unauthorized);
    options.Events.OnRedirectToAccessDenied = context =>
    {
        // The category of app.Logger, which does not exist yet here.
        context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(builder.Environment.ApplicationName)
            .LogWarning("User {UserId} has no access to {Endpoint}.",
                context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), context.HttpContext.GetEndpoint()?.DisplayName);
        return ReplyOrRedirect(context, StatusCodes.Status403Forbidden);
    };
});

// Re-check the signed-in account every few minutes, so a removed account, or one whose password changed, loses
// access without waiting for the login cookie to expire.
builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(10));

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>())
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
    // Empty texts are checked by the command validators, with friendlier messages.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddProblemDetails();

// Describes the API at /openapi/v1.json, browsable with Swagger UI at /swagger (development only).
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "My Game Collection API";
        return Task.CompletedTask;
    });
    options.AddOperationTransformer<JsonPartOperationTransformer>();
    // Each endpoint's response nests its own parts (e.g. SearchCatalogGamesResponse.PlatformResponse); name them after
    // their parent too, or parts of different responses that share a name would become one schema.
    options.CreateSchemaReferenceId = typeInfo =>
        OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo) is { } id && typeInfo.Type.DeclaringType is { } parent
            ? parent.Name + id
            : OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);
});
// The OpenAPI document describes types with these options: enums go over the wire by name.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Sign-in and registration are rendered on the server; the rest of the app runs in the browser (WebAssembly).
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

LogSetup(app, databaseProvider, pictureStorageProvider);

// Bring the database schema up to date (FluentMigrator) before anything reads from it.
DatabaseMigrator.MigrateUp(connectionString, databaseProvider, app.Services.GetRequiredService<ILoggerFactory>());

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();

    // The API's endpoints, to read and try out; calls use the login cookie of this browser.
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My Game Collection API");
        options.DocumentTitle = "My Game Collection API";
    });
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Prices and dates are shown in this culture (euro, day/month/year by default).
var culture = app.Configuration["Culture"] ?? "en-BE";
app.UseRequestLocalization(options => options
    .SetDefaultCulture(culture)
    .AddSupportedCultures(culture)
    .AddSupportedUICultures(culture));

// Pages get the not-found page; the API keeps its own (empty or problem details) replies.
// Turned off per request rather than left out with UseWhen: inside a branch, /not-found would not be routed.
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.Use((context, next) =>
{
    if (IsApiRequest(context.Request) && context.Features.Get<IStatusCodePagesFeature>() is { } statusCodePages)
        statusCodePages.Enabled = false;
    return next(context);
});
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MyGameCollection.Presentation.BlazorWasm._Imports).Assembly);

await LogFirstAdminInviteAsync(app);

app.Run();

static bool IsApiRequest(HttpRequest request) => request.Path.StartsWithSegments("/api");

static Task ReplyOrRedirect(Microsoft.AspNetCore.Authentication.RedirectContext<Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationOptions> context, int statusCode)
{
    if (IsApiRequest(context.Request))
        context.Response.StatusCode = statusCode;
    else
        context.Response.Redirect(context.RedirectUri);
    return Task.CompletedTask;
}

// What the app runs with, to tell a wrong setting from a bug.
static void LogSetup(WebApplication app, DatabaseProvider databaseProvider, PictureStorageProvider pictureStorageProvider)
{
    app.Logger.LogInformation("Starting with a {DatabaseProvider} database and {PictureStorageProvider} picture storage.",
        databaseProvider, pictureStorageProvider);

    if (!app.Services.GetRequiredService<IOptions<IgdbOptions>>().Value.IsConfigured)
        app.Logger.LogWarning("Searching games and consoles on IGDB won't work: Igdb:ClientId and Igdb:ClientSecret are not configured.");
    if (!app.Services.GetRequiredService<IOptions<ScanDexOptions>>().Value.IsConfigured)
        app.Logger.LogWarning("Looking up barcodes on ScanDex won't work: ScanDex:AccessToken is not configured.");
    if (!app.Services.GetRequiredService<IOptions<ResendOptions>>().Value.IsConfigured)
        app.Logger.LogWarning("Emailing invites and new passwords, and changing email addresses won't work: Resend:ApiKey and Resend:From are not configured.");
    else if (!app.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(app.Configuration["PublicBaseUrl"]))
        app.Logger.LogWarning("The links in emails won't work: PublicBaseUrl is not configured.");
}

// Until somebody is an administrator, log a one-time link to create the administrator account.
static async Task LogFirstAdminInviteAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var invite = await scope.ServiceProvider.GetRequiredService<IUseCaseDispatcher>()
        .SendAsync(new CreateFirstAdminInviteCommand { ValidFor = TimeSpan.FromDays(1) });
    if (invite is null)
        return;

    // The server only knows its own address once it has started.
    app.Lifetime.ApplicationStarted.Register(() => app.Logger.LogWarning(
        "There is no administrator yet. Create the administrator account within 24 hours at: {InviteUrl}",
        app.Services.GetRequiredService<IAccountLinks>().ToRegister(invite.Token)));
}
