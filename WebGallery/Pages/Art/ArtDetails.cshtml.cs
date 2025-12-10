using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Art;

public class ArtDetailsModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public ArtViewModel artViewModel { get; set; }
    public async Task OnGetAsync(int id = 0, CancellationToken cancellationToken = default)
    {
        var artDto = _artService.GetById(id, cancellationToken).Result;
        artViewModel = new ArtViewModel(artDto);
        ViewData["Title"] = artViewModel.ProjectName;
    }
}

public class ArtViewModel
{
    public ArtViewModel()
    {

    }
    public ArtViewModel(ArtDto dto)
    {
        Id = dto.Id;
        ProjectName = dto.ProjectName;
        Description = dto.Description;
        MainImg = dto.MainImage;
        ImageAddresses = dto.ImagesAddr;
    }
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string Description { get; set; }
    public string MainImg { get; set; }
    public List<string>? ImageAddresses { get; set; }
}