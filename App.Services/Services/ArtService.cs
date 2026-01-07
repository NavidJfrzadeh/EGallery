using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Framework;

namespace App.Services.Services;

public class ArtService(IArtRepository _artRepo) : IArtService
{
    public async Task<Result<ArtDto>> GetById(int id = 0, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<ArtDto>.Failure("شناسه یا آیدی را درست وارد کنید", new ArtDto());

        var artDto = await _artRepo.GetById(id, cancellationToken);
        artDto.PerCreatedAt = artDto.CreatedAt.ToPersianDate();
        artDto.PerFinishedAt = artDto.FinishedAt.ToPersianDate();

        if (artDto.Id == 0)
            return Result<ArtDto>.Failure("موردی یافت نشد", new ArtDto());

        return Result<ArtDto>.Success(string.Empty, artDto);
    }

    public async Task<Result<PageResult<ArtListDto>>> GetByPage(int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        if (pageNumber > 1000)
            pageNumber = 1;
        var pageResult = await _artRepo.GetByPage(pageNumber, cancellationToken);

        if (!pageResult.Items.Any())
            return Result<PageResult<ArtListDto>>.Failure("موردی یافت نشد", new PageResult<ArtListDto>());

        return Result<PageResult<ArtListDto>>.Success(string.Empty, pageResult);
    }
    public async Task<Result<PageResult<ArtListDto>>> SearchArts(string text, int pageNumber, CancellationToken cancellationToken)
    {
        if (pageNumber > 1000)
            pageNumber = 1;
        var pageResult = await _artRepo.SearchArts(text, pageNumber, cancellationToken);

        if (!pageResult.Items.Any())
            return Result<PageResult<ArtListDto>>.Failure("موردی یافت نشد، کلمه‌ای دیگر را وارد کنید", new PageResult<ArtListDto>());

        return Result<PageResult<ArtListDto>>.Success(string.Empty, pageResult);
    }

    public async Task<List<ArtImage>> GetRecentImage(CancellationToken cancellationToken)
    {
        return await _artRepo.GetRecentImage(cancellationToken);
    }

}
