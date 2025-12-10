using App.Domain.Entities.ArtAgg.Dtos;

namespace App.Services.Contracts.ArtInterfaces;

public interface IArtRepository
{
    Task<ArtDto> GetById(int id, CancellationToken cancellationToken);
}
