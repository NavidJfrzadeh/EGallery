using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;

namespace App.Services.Contracts.Art;

public interface IArtService
{
    Task<Result<ArtDto>> GetById(int id = 0, CancellationToken cancellationToken = default);
    Task<Result<PageResult<ArtListDto>>> GetByPage(int pageNumber = 1, CancellationToken cancellationToken = default);
    Task<List<ArtImage>> GetRecentImage(CancellationToken cancellationToken);
    Task<Result<PageResult<ArtListDto>>> SearchArts(string text, int pageNumber, CancellationToken cancellationToken);
    Task<Result<bool>> CreateProject(ArtCreateDto createDto);
    Task<Result<bool>> UpdateProject(ArtDto artDto);
}
