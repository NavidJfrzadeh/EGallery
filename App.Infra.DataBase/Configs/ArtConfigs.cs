using App.Domain.Entities.ArtAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infra.DataBase.Configs;

public class ArtConfigs : IEntityTypeConfiguration<Art>
{
    public void Configure(EntityTypeBuilder<Art> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.CreatedAt)
            .HasColumnType("date")
            .HasDefaultValueSql("SYSDATETIME()");

        builder.HasData(
            new Art { Id = 1, ProjectName = "درخت مشهد", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 2, ProjectName = "شیر سفید", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 3, ProjectName = "فیل", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) }
            );

        builder.OwnsMany(a => a.Images, img =>
        {
            img.ToTable("ArtImages");

            img.WithOwner().HasForeignKey("ArtId");

            img.Property<int>("Id"); // shadow PK
            img.HasKey("Id");

            // Enforce ONE main image per Art
            img.HasIndex("ArtId", "IsMain")
               .IsUnique()
               .HasFilter("[IsMain] = 1");

            img.HasData(
                new { Id = 1, ArtId = 1, ImagePath = "\\Arts\\Tree3.jpg", IsMain = true },
                new { Id = 2, ArtId = 1, ImagePath = "\\Arts\\Tree4.jpg", IsMain = false },
                new { Id = 3, ArtId = 1, ImagePath = "\\Arts\\Tree.jpg", IsMain = false },
                new { Id = 4, ArtId = 1, ImagePath = "\\Arts\\Tree2.jpg", IsMain = false },

                new { Id = 5, ArtId = 2, ImagePath = "\\Arts\\Shir.JPG", IsMain = true },
                new { Id = 6, ArtId = 2, ImagePath = "\\Arts\\Shir2.JPG", IsMain = false },

                new { Id = 7, ArtId = 3, ImagePath = "\\Arts\\Fiel.jpg", IsMain = true },
                new { Id = 8, ArtId = 3, ImagePath = "\\Arts\\Fiel2.jpg", IsMain = false }
            );
        });
    }
}
