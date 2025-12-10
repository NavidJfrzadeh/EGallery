using App.Domain.Entities.ArtAgg.Dtos;
using App.Infra.DataBase;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.EfCore;

public class ArtRepository(AppDbContext _context) : IArtRepository
{
    public async Task<ArtDto> GetById(int id, CancellationToken cancellationToken)
    {
        var TargetArt = await _context.Arts.Where(a => a.Id == id)
            .Select(a => new ArtDto
            {
                Id = a.Id,
                ProjectName = a.ProjectName,
                Description = a.Description,
                ImagesAddr = a.ImagesAddr,
                MainImage = a.MainImg
            }).SingleOrDefaultAsync(cancellationToken);
        return TargetArt ?? new();
    }
}
