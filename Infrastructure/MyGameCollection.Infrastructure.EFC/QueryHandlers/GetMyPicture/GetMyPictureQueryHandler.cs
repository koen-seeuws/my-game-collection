using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetMyPicture;
using MyGameCollection.Application.Abstractions.Services.Pictures;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Infrastructure.EFC.QueryHandlers.GetMyPicture;

public class GetMyPictureQueryHandler : IQueryHandler<GetMyPictureQuery, GetMyPictureQueryReply?>
{
    private readonly GameCollectionDbContext _dbContext;
    private readonly IPictureStorageService _pictureStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<GetMyPictureQueryHandler> _logger;

    public GetMyPictureQueryHandler(GameCollectionDbContext dbContext, IPictureStorageService pictureStorage, IUserContext userContext,
        ILogger<GetMyPictureQueryHandler> logger)
    {
        _dbContext = dbContext;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task<GetMyPictureQueryReply?> HandleAsync(GetMyPictureQuery query, CancellationToken ct = default)
    {
        // Only pictures in the user's own collection, or in one that is shared with them, are looked up in the storage.
        if (await FindAsync(query, ct) is not { } picture)
            return null;

        var location = new PictureLocation(picture.CollectionId, query.ItemType, query.ItemKey, query.PictureKey);
        var content = await _pictureStorage.DownloadAsync(location, ct);

        if (content is null)
        {
            // Should not happen: e.g. the storage was moved or restored without its pictures.
            _logger.LogWarning("The image of picture {PictureKey} of {ItemType} {ItemKey} is missing from the picture storage.",
                query.PictureKey, query.ItemType, query.ItemKey);
            return null;
        }

        return new GetMyPictureQueryReply { Content = content, ContentType = picture.ContentType };
    }

    private async Task<StoredPicture?> FindAsync(GetMyPictureQuery query, CancellationToken ct)
    {
        var userId = _userContext.UserId;

        var pictures = query.ItemType switch
        {
            CollectionItemType.Game => _dbContext.GamePictures
                .Where(p => p.Key == query.PictureKey && p.Game.Key == query.ItemKey
                    && (p.Game.GameCollection.Owner.ToUpper() == userId.ToUpper()
                        || p.Game.GameCollection.Members.Any(m => m.UserId.ToUpper() == userId.ToUpper())))
                .Select(p => new StoredPicture(p.Game.GameCollection.Owner, p.ContentType)),
            CollectionItemType.Console => _dbContext.ConsolePictures
                .Where(p => p.Key == query.PictureKey && p.Console.Key == query.ItemKey
                    && (p.Console.GameCollection.Owner.ToUpper() == userId.ToUpper()
                        || p.Console.GameCollection.Members.Any(m => m.UserId.ToUpper() == userId.ToUpper())))
                .Select(p => new StoredPicture(p.Console.GameCollection.Owner, p.ContentType)),
            CollectionItemType.Accessory => _dbContext.AccessoryPictures
                .Where(p => p.Key == query.PictureKey && p.Accessory.Key == query.ItemKey
                    && (p.Accessory.GameCollection.Owner.ToUpper() == userId.ToUpper()
                        || p.Accessory.GameCollection.Members.Any(m => m.UserId.ToUpper() == userId.ToUpper())))
                .Select(p => new StoredPicture(p.Accessory.GameCollection.Owner, p.ContentType)),
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.ItemType, "Unknown item type.")
        };

        return await pictures.FirstOrDefaultAsync(ct);
    }

    private sealed record StoredPicture(string CollectionId, string ContentType);
}
