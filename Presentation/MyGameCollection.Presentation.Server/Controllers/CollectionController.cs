using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Queries.GetMyCollectionSummary;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Presentation.Contracts.Collection;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>Figures about the signed-in user's whole collection, for the dashboard.</summary>
[ApiController]
[Authorize]
[Route("api/collection")]
public sealed class CollectionController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public CollectionController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet("summary")]
    public async Task<GetMyCollectionSummaryResponse> GetMyCollectionSummary(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetMyCollectionSummaryQuery(), cancellationToken)).ToResponse();
}
