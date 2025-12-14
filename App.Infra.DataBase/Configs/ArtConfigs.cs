using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infra.DataBase.Configs;

public class ArtConfigs : IEntityTypeConfiguration<Art>
{
    public void Configure(EntityTypeBuilder<Art> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasData(
            new Art() { Id = 1, ProjectName = "درخت مشهد", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 14), FinishedAt = new DateOnly(2025, 12, 14) }
            );

        builder.OwnsMany(a => a.Images, img =>
        {
            img.ToTable("ArtImages");

            img.WithOwner().HasForeignKey("ArtId");

            img.Property<int>("Id"); // shadow PK
            img.HasKey("Id");

            // Enforce ONE main image per Art
            img.HasIndex("ArtId", nameof(ArtImage.IsMain))
               .IsUnique()
               .HasFilter("[IsMain] = 1");

            img.HasData(
                new ArtImage(false, "/img/art/1/main.jpg")
            );
        });


    }
}
