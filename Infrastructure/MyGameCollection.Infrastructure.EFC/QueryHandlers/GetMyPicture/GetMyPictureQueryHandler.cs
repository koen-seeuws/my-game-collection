using Microsoft.EntityFrameworkCore;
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

    public GetMyPictureQueryHandler(GameCollectionDbContext dbContext, IPictureStorageService pictureStorage, IUserContext userContext)
    {
        _dbContext = dbContext;
        _pictureStorage = pictureStorage;
        _userContext = userContext;
    }

    public async Task<GetMyPictureQueryReply?> HandleAsync(GetMyPictureQuery query, CancellationToken ct = default)
    {
        // Only pictures that are in the user's own collection are looked up in the storage.
        if (await FindAsync(query, ct) is not { } picture)
            return null;

        var location = new PictureLocation(picture.CollectionId, query.ItemType, query.ItemKey, query.PictureKey);
        var content = await _pictureStorage.DownloadAsync(location, ct);

        return content is null ? null : new GetMyPictureQueryReply { Content = content, ContentType = picture.ContentType };
    }

    private async Task<StoredPicture?> FindAsync(GetMyPictureQuery query, CancellationToken ct)
    {
        var owner = _userContext.UserId;

        var pictures = query.ItemType switch
        {
            CollectionItemType.Game => _dbContext.GamePictures
                .Where(p => p.Key == query.PictureKey && p.Game.Key == query.ItemKey
                    && p.Game.GameCollection.Owner.ToUpper() == owner.ToUpper())
                .Select(p => new StoredPicture(p.Game.GameCollection.Owner, p.ContentType)),
            CollectionItemType.Console => _dbContext.ConsolePictures
                .Where(p => p.Key == query.PictureKey && p.Console.Key == query.ItemKey
                    && p.Console.GameCollection.Owner.ToUpper() == owner.ToUpper())
                .Select(p => new StoredPicture(p.Console.GameCollection.Owner, p.ContentType)),
            CollectionItemType.Accessory => _dbContext.AccessoryPictures
                .Where(p => p.Key == query.PictureKey && p.Accessory.Key == query.ItemKey
                    && p.Accessory.GameCollection.Owner.ToUpper() == owner.ToUpper())
                .Select(p => new StoredPicture(p.Accessory.GameCollection.Owner, p.ContentType)),
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.ItemType, "Unknown item type.")
        };

        return await pictures.FirstOrDefaultAsync(ct);
    }

    private sealed record StoredPicture(string CollectionId, string ContentType);
}
