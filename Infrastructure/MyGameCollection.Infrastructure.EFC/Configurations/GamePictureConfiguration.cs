using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC.Configurations;

public class GamePictureConfiguration : IEntityTypeConfiguration<GamePicture>
{
    public void Configure(EntityTypeBuilder<GamePicture> builder)
    {
        builder.ToTable("GamePictures");

        builder.ConfigurePictureRow();

        builder.HasOne(p => p.Game)
            .WithMany(i => i.Pictures)
            .HasForeignKey(p => p.GameId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
