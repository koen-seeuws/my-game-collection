using Microsoft.EntityFrameworkCore;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC;

public class GameCollectionDbContext : DbContext
{
    public GameCollectionDbContext(DbContextOptions<GameCollectionDbContext> options) : base(options)
    {
    }

    public DbSet<GameCollection> GameCollections => Set<GameCollection>();
    public DbSet<CollectionMember> CollectionMembers => Set<CollectionMember>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<GameConsole> Consoles => Set<GameConsole>();
    public DbSet<AddOn> AddOns => Set<AddOn>();
    public DbSet<Accessory> Accessories => Set<Accessory>();
    public DbSet<GamePicture> GamePictures => Set<GamePicture>();
    public DbSet<ConsolePicture> ConsolePictures => Set<ConsolePicture>();
    public DbSet<AccessoryPicture> AccessoryPictures => Set<AccessoryPicture>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameCollectionDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        foreach (var row in ChangeTracker.Entries<ItemRow>().Where(row => row.State == EntityState.Modified))
            row.Entity.Version++;

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
