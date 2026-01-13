using App.Domain.Entities.AdminAgg;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.MessageAgg;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.DataBase;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Admin> Admins { get; set; }
    public DbSet<Art> Arts { get; set; }
    public DbSet<MessageEntity> Messages { get; set; }
}
