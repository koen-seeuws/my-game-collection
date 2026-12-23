using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC.Configurations;

public class AccessoryPictureConfiguration : IEntityTypeConfiguration<AccessoryPicture>
{
    public void Configure(EntityTypeBuilder<AccessoryPicture> builder)
    {
        builder.ToTable("AccessoryPictures");

        builder.ConfigurePictureRow();

        builder.HasOne(p => p.Accessory)
            .WithMany(i => i.Pictures)
            .HasForeignKey(p => p.AccessoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
