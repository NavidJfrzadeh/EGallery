using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Domain.Entities._0.Common;

namespace WebGallery.Pages.Home;

public class ArtMenuModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public PageResult<ArtListDto>? pageResult { get; set; }

    public async Task OnGet(int pageNumber = 0, CancellationToken cancellationToken = default)
    {
        var result = await _artService.GetByPage(pageNumber = 0, cancellationToken);

        if (result.IsSuccess)
        {
            pageResult = result.Data;
        }
    }
}
