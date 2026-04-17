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
            new Art { Id = 3, ProjectName = "فیل", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 4, ProjectName = "نمونه 1", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 5, ProjectName = "نمونه 2", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 6, ProjectName = "نمونه 3", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 7, ProjectName = "نمونه 4", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 8, ProjectName = "نمونه 5", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 9, ProjectName = "نمونه 6", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 10, ProjectName = "نمونه 7", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) },
            new Art { Id = 11, ProjectName = "نمونه 8", CityName = "تهران", Description = "لورم ایپسوم متن ساختگی با تولید سادگی نامفهوم از صنعت چاپ و با استفاده از طراحان گرافیک است.", CreatedAt = new DateOnly(2025, 12, 17), FinishedAt = new DateOnly(2025, 12, 17) }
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
                new { Id = 8, ArtId = 3, ImagePath = "\\Arts\\Fiel2.jpg", IsMain = false },

                new { Id = 9, ArtId = 4, ImagePath = "\\Arts\\4.jpg", IsMain = true },
                new { Id = 10, ArtId = 4, ImagePath = "\\Arts\\5.jpg", IsMain = false },

                new { Id = 11, ArtId = 5, ImagePath = "\\Arts\\Kargadan.jpg", IsMain = true },
                new { Id = 12, ArtId = 5, ImagePath = "\\Arts\\Fiel2.jpg", IsMain = false },

                new { Id = 13, ArtId = 6, ImagePath = "\\Arts\\Parandeh.jpg", IsMain = true },
                new { Id = 14, ArtId = 6, ImagePath = "\\Arts\\Parabdeh2.jpg", IsMain = false },

                new { Id = 15, ArtId = 7, ImagePath = "\\Arts\\Khers.jpg", IsMain = true },

                new { Id = 16, ArtId = 8, ImagePath = "\\Arts\\Fiel.jpg", IsMain = true },
                new { Id = 17, ArtId = 8, ImagePath = "\\Arts\\Fiel2.jpg", IsMain = false },

                new { Id = 18, ArtId = 9, ImagePath = "\\Arts\\Fiel2.jpg", IsMain = true },

                new { Id = 19, ArtId = 10, ImagePath = "\\Arts\\Cheeta.jpg", IsMain = true },

                new { Id = 20, ArtId = 11, ImagePath = "\\Arts\\Oghab.jpg", IsMain = true }


            );
        });
    }
}
