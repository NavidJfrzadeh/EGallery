using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;

namespace App.Services.Contracts.Art;

public interface IArtRepository
{
    Task<ArtDto> GetById(int id, CancellationToken cancellationToken);
    Task<PageResult<ArtListDto>> GetByPage(int pageNumber, CancellationToken cancellationToken);
    Task<List<ArtImage>> GetRecentImage(CancellationToken cancellationToken);
    Task<PageResult<ArtListDto>> SearchArts(string text, int pageNumber, CancellationToken cancellationToken);
    Task<bool> CreateProject(ArtCreateDto createDto);
    Task<bool> UpdateProject(ArtDto artDto);
}
