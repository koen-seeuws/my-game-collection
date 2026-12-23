namespace MyGameCollection.Presentation.BlazorWasm.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers one service per API controller of the server.</summary>
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<AccountApiService>();
        services.AddScoped<GamesApiService>();
        services.AddScoped<AddOnsApiService>();
        services.AddScoped<ConsolesApiService>();
        services.AddScoped<AccessoriesApiService>();
        services.AddScoped<PicturesApiService>();
        services.AddScoped<PictureChangesService>();
        services.AddScoped<FormSavingService>();
        services.AddScoped<CollectionApiService>();
        services.AddScoped<CatalogApiService>();
        services.AddScoped<InvitesApiService>();
        services.AddScoped<UsersApiService>();
        return services;
    }
}
