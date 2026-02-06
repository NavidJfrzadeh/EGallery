using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.Art;
using Framework;
using Microsoft.Extensions.Logging;

namespace App.Services.Services;

public class ArtService(IArtRepository _artRepo, ILogger<ArtService> _logger) : IArtService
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
            return Result<PageResult<ArtListDto>>.Failure("موردی یافت نشد", pageResult);

        return Result<PageResult<ArtListDto>>.Success(string.Empty, pageResult);
    }
    public async Task<Result<PageResult<ArtListDto>>> Search(string text, int pageNumber, CancellationToken cancellationToken)
    {
        if (pageNumber > 1000)
            pageNumber = 1;
        var pageResult = await _artRepo.Search(text, pageNumber, cancellationToken);

        if (!pageResult.Items.Any())
            return Result<PageResult<ArtListDto>>.Failure("موردی یافت نشد، کلمه‌ای دیگر را وارد کنید", pageResult);

        return Result<PageResult<ArtListDto>>.Success(string.Empty, pageResult);
    }

    public async Task<List<ArtImage>> GetRecentImage(CancellationToken cancellationToken)
    {
        return await _artRepo.GetRecentImage(cancellationToken);
    }

    public async Task<Result<bool>> Create(ArtCreateDto createDto)
    {
        createDto.CreatedAt = createDto.PerCreatedAt.ConvertToGregorian();
        if (!string.IsNullOrWhiteSpace(createDto.PerFinishedAt))
            createDto.FinishedAt = createDto.PerFinishedAt.ConvertToGregorian();

        if (!string.IsNullOrWhiteSpace(createDto.MainImagePath))
        {
            var mainImage = new ArtImage(true, createDto.MainImagePath);
            createDto.Images.Add(mainImage);
        }

        if (createDto.ImagesPath.Any())
            foreach (var path in createDto.ImagesPath)
            {
                var image = new ArtImage(false, path);
                createDto.Images.Add(image);
            }

        var isCreated = await _artRepo.Create(createDto);
        if (!isCreated)
        {

            FileService.DeleteFile(createDto.MainImagePath);
            FileService.DeleteManyFiles(createDto.ImagesPath);
            return Result<bool>.Failure("مشکلی در ایجاد پروژه به وجود آمد", false);
        }

        return Result<bool>.Success("با موفقیت ساخته شد", true);
    }

    public async Task<Result<bool>> Update(ArtDto artDto)
    {
        artDto.CreatedAt = artDto.PerCreatedAt.ConvertToGregorian();
        if (!string.IsNullOrWhiteSpace(artDto.PerFinishedAt))
            artDto.FinishedAt = artDto.PerFinishedAt.ConvertToGregorian();

        if (!string.IsNullOrWhiteSpace(artDto.MainImagePath))
            artDto.NewImages.Add(new ArtImage(true, artDto.MainImagePath));

        if (artDto.NewImagePaths.Any())
            foreach (var path in artDto.NewImagePaths)
                artDto.NewImages.Add(new ArtImage(false, path));

        var isEdited = await _artRepo.Update(artDto);

        if (!isEdited)
            return Result<bool>.Failure("مشکلی در ویرایش به وجود آمد", false);

        if (artDto.DeleteImagePaths.Any())
            FileService.DeleteManyFiles(artDto.DeleteImagePaths);

        return Result<bool>.Success("با موفقیت بروز شد", true);
    }

    public async Task<Result<bool>> Delete(int id, CancellationToken cancellationToken)
    {
        var art = await _artRepo.GetById(id, cancellationToken);
        if (art == null)
            return Result<bool>.Failure($"پیدا نشد{id}پروژه ای با آیدی", false);

        var paths = art.ImagePaths;
        paths.Add(art.MainImagePath ?? string.Empty);

        var isDeleted = await _artRepo.Delete(id, cancellationToken);

        if (isDeleted)
        {
            var countDeleted = FileService.DeleteManyFiles(paths);
            if (countDeleted < paths.Count)
            {
                foreach (var path in paths)
                {
                    _logger.LogWarning($"this image not deleted => {path} :: ArtId => {id}");
                }
            }
            return Result<bool>.Success("پروژه با موفقیت پاک شد", true);
        }

        return Result<bool>.Failure("عملیات ناموفق بود!", false);
    }
}
