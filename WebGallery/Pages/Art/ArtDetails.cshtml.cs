using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.Art;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Art;

public class ArtDetailsModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public ArtViewModel? artViewModel { get; set; }
    public async Task<IActionResult> OnGetAsync(int id = 0, CancellationToken cancellationToken = default)
    {
        var result = await _artService.GetById(id, cancellationToken);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToPage("/Art/ArtMenu");
        }

        artViewModel = new ArtViewModel(result.Data!);
        ViewData["Title"] = artViewModel.ProjectName;
        return Page();
    }
}

public class ArtViewModel
{
    public ArtViewModel(ArtDto dto)
    {
        Id = dto.Id;
        ProjectName = dto.ProjectName;
        CityName = dto.CityName;
        Description = dto.Description;
        MainImage = dto.MainImage?.ImagePath;
        Images = dto.Images;
        CreatedAt = dto.PerFinishedAt;
        FinishedAt = dto.PerFinishedAt;
    }
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string CityName { get; set; }
    public string Description { get; set; }
    public string? MainImage { get; set; }
    public List<(int Id, string ImagePath)> Images { get; set; } = new();
    public string? CreatedAt { get; set; }
    public string? FinishedAt { get; set; }
}