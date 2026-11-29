using Microsoft.AspNetCore.Components;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollectionSummary;

namespace MyGameCollection.Presentation.BlazorWasm.Services;

/// <summary>Calls the server's <c>CollectionController</c> (<c>api/collection</c>).</summary>
public sealed class CollectionApiService(HttpClient http, NavigationManager navigation) : ApiServiceBase(http, navigation)
{
    public Task<CollectionSummaryDto> GetMyCollectionSummaryAsync(CancellationToken cancellationToken = default) =>
        GetAsync<CollectionSummaryDto>("api/collection/summary", cancellationToken);
}
