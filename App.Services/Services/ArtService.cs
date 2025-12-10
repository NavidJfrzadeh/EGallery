using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;

namespace App.Services.Services;

public class ArtService(IArtRepository _artRepo) : IArtService
{
    public async Task<ArtDto> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new InvalidDataException("شناسه یا آیدی را درست وارد کنید");
        return await _artRepo.GetById(id, cancellationToken);
    }
}
