using Microsoft.AspNetCore.Components;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>CollectionController</c> (<c>api/collection</c>).</summary>
public sealed class CollectionApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<GetMyCollectionSummaryResponse> GetMyCollectionSummaryAsync(CancellationToken cancellationToken = default) =>
        GetAsync<GetMyCollectionSummaryResponse>("api/collection/summary", cancellationToken);
}
