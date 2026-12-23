using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyAccessories;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyAccessories;

public record GetMyAccessoriesQueryHandler : IQueryHandler<GetMyAccessoriesQuery, IReadOnlyList<GetMyAccessoriesQueryReply>>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly IUserContext _userContext;

    public GetMyAccessoriesQueryHandler(GameCollectionDbContext dbContext, IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task<IReadOnlyList<GetMyAccessoriesQueryReply>> HandleAsync(GetMyAccessoriesQuery query, CancellationToken ct = default)
    {
        var owner = _userContext.UserId;

        return await _dbContext.Accessories
            .Where(accessory => accessory.GameCollection.Owner.ToUpper() == owner.ToUpper())
            // In the order they were added.
            .OrderBy(accessory => accessory.Id)
            .Select(accessory => new GetMyAccessoriesQueryReply
            {
                Key = accessory.Key,
                Name = accessory.Name,
                Type = accessory.Type,
                Platform = accessory.Platform,
                Manufacturer = accessory.Manufacturer,
                Model = accessory.Model,
                Colour = accessory.Colour,
                Quantity = accessory.Quantity,
                Region = accessory.Region,
                Condition = accessory.Condition,
                Completeness = accessory.Completeness,
                Status = accessory.Status,
                PurchaseDate = accessory.PurchaseDate,
                PurchasePrice = accessory.PurchasePrice,
                PurchaseOrigin = accessory.PurchaseOrigin,
                Notes = accessory.Notes,
                ThumbnailUrl = accessory.ThumbnailUrl,
                PictureKeys = accessory.Pictures.OrderBy(picture => picture.Position).Select(picture => picture.Key).ToList(),
                ThumbnailPictureKey = accessory.Pictures
                    .Where(picture => picture.IsThumbnail)
                    .Select(picture => (Guid?)picture.Key)
                    .FirstOrDefault()
            })
            .ToListAsync(ct);
    }
}
