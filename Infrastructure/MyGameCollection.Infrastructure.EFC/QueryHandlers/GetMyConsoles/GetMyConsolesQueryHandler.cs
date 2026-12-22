using MyGameCollection.Core.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyConsoles;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyConsoles;

public record GetMyConsolesQueryHandler : IQueryHandler<GetMyConsolesQuery, IReadOnlyList<GetMyConsolesQueryReply>>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly IUserContext _userContext;

    public GetMyConsolesQueryHandler(GameCollectionDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task<IReadOnlyList<GetMyConsolesQueryReply>> HandleAsync(GetMyConsolesQuery query, CancellationToken ct = default)
    {
        var owner = _userContext.UserId;

        return await _dbContext.Consoles
            .Where(console => console.GameCollection.Owner.ToUpper() == owner.ToUpper())
            .OrderBy(console => console.Manufacturer).ThenBy(console => console.Name)
            .Select(console => new GetMyConsolesQueryReply
            {
                Key = console.Key,
                Name = console.Name,
                Manufacturer = console.Manufacturer,
                Model = console.Model,
                Colour = console.Colour,
                Region = console.Region,
                Condition = console.Condition,
                Completeness = console.Completeness,
                Status = console.Status,
                ReleaseDate = console.ReleaseYear == null ? null : new ReleaseDate(console.ReleaseYear.Value, console.ReleaseMonth, console.ReleaseDay),
                PurchaseDate = console.PurchaseDate,
                PurchasePrice = console.PurchasePrice,
                PurchaseOrigin = console.PurchaseOrigin,
                Notes = console.Notes,
                ThumbnailUrl = console.ThumbnailUrl,
                PictureKeys = console.Pictures.OrderBy(picture => picture.Position).Select(picture => picture.Key).ToList(),
                ThumbnailPictureKey = console.Pictures
                    .Where(picture => picture.IsThumbnail)
                    .Select(picture => (Guid?)picture.Key)
                    .FirstOrDefault(),
                CatalogId = console.CatalogId
            })
            .ToListAsync(ct);
    }
}
