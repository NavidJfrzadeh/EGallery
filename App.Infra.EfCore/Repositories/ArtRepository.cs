using App.Domain;
using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;
using App.Infra.DataBase;
using App.Services.Contracts.Art;
using Microsoft.EntityFrameworkCore;

namespace App.Infra.EfCore.Repositories;

public class ArtRepository(AppDbContext _context, SiteSettings _siteSettings) : IArtRepository
{
    public async Task<ArtDto> GetById(int id, CancellationToken cancellationToken)
    {
        var TargetArt = await _context.Arts.AsNoTracking().Where(a => a.Id == id)
            .Select(a => new ArtDto
            {
                Id = a.Id,
                ProjectName = a.ProjectName,
                Description = a.Description,
                MainImagePath = a.Images.First(ai => ai.IsMain).ImagePath,
                ImagePaths = a.Images.Where(ai => !ai.IsMain).Select(i => i.ImagePath).ToList(),
                CreatedAt = a.CreatedAt,
                FinishedAt = a.FinishedAt,
                CityName = a.CityName
            }).SingleOrDefaultAsync(cancellationToken);
        return TargetArt ?? new();
    }

    public async Task<PageResult<ArtListDto>> GetByPage(int pageNumber, CancellationToken cancellationToken)
    {
        var query = _context.Arts.AsNoTracking().OrderByDescending(a => a.Id);

        var totalArts = await query.CountAsync(cancellationToken);

        var arts = await query.Skip((pageNumber - 1) * _siteSettings.PageSize)
            .Take(_siteSettings.PageSize)
            .Select(a => new ArtListDto
            {
                Id = a.Id,
                MainImage = a.Images.First(ai => ai.IsMain).ImagePath,
                ProjectName = a.ProjectName
            }).ToListAsync(cancellationToken);

        return new PageResult<ArtListDto>()
        {
            Items = arts.Count == 0 ? new List<ArtListDto>() : arts,
            PageNumber = pageNumber,
            TotalPages = (int)Math.Ceiling(totalArts / (double)_siteSettings.PageSize)
        };
    }

    public async Task<List<ArtImage>> GetRecentImage(CancellationToken cancellationToken)
    {
        var images = await _context.Arts.AsNoTracking()
            .OrderByDescending(a => a.Id)
            .Take(3)
            .Select(a => a.Images.Where(ai => ai.IsMain).First())
            .ToListAsync(cancellationToken);
        return images;
    }

    public async Task<PageResult<ArtListDto>> Search(string text, int pageNumber, CancellationToken cancellationToken)
    {
        var query = _context.Arts.AsNoTracking()
            .Where(a => a.ProjectName.Contains(text));

        var totalArts = await query.CountAsync(cancellationToken);

        var arts = await query.Skip((pageNumber - 1) * _siteSettings.PageSize)
            .Take(_siteSettings.PageSize)
            .Select(a => new ArtListDto
            {
                Id = a.Id,
                MainImage = a.Images.First(ai => ai.IsMain).ImagePath,
                ProjectName = a.ProjectName
            }).ToListAsync(cancellationToken);

        return new PageResult<ArtListDto>()
        {
            Items = arts.Count == 0 ? new List<ArtListDto>() : arts,
            PageNumber = pageNumber,
            TotalPages = (int)Math.Ceiling(totalArts / (double)_siteSettings.PageSize)
        };
    }

    public async Task<bool> Create(ArtCreateDto createDto)
    {
        var newProject = new Art()
        {
            ProjectName = createDto.ProjectName,
            CityName = createDto.CityName,
            Description = createDto.Description,
            CreatedAt = createDto.CreatedAt,
            FinishedAt = createDto.FinishedAt
        };
        newProject.Images.AddRange(createDto.Images);
        //newProject.SetImages(createDto.Images);

        await _context.Arts.AddAsync(newProject);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> Update(ArtDto artDto)
    {
        var art = await _context.Arts.FirstOrDefaultAsync(a => a.Id == artDto.Id);

        if (art == null)
            return false;

        if (!string.IsNullOrWhiteSpace(artDto.DeleteMainImagePath))
            artDto.DeleteImagePaths.Add(artDto.DeleteMainImagePath);

        if (artDto.DeleteImagePaths.Any())
            art.RemoveImages(artDto.DeleteImagePaths);

        if (artDto.NewImages.Any())
            art.Images.AddRange(artDto.NewImages);

        art.ProjectName = artDto.ProjectName;
        art.Description = artDto.Description;
        art.CityName = artDto.CityName;
        art.CreatedAt = artDto.CreatedAt;
        art.FinishedAt = artDto.FinishedAt;

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> Delete(int id, CancellationToken cancellationToken)
    {
        var art = await _context.Arts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        if (art == null) return false;
        _context.Arts.Remove(art);
        return await _context.SaveChangesAsync() > 0;
    }
}