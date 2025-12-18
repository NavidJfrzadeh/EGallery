using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Domain.Entities._0.Common;
using Microsoft.IdentityModel.Tokens;

namespace WebGallery.Pages.Home;

public class ArtMenuModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public PageResult<ArtListDto>? pageResult { get; set; } = new();

    public async Task OnGet(int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        var result = await _artService.GetByPage(pageNumber, cancellationToken);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Message;
        }

        pageResult = result.Data;
    }
}
