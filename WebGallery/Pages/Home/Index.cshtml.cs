using App.Domain.Entities.ArtAgg;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Home
{
    public class IndexModel(IArtService _artService) : PageModel
    {
        [BindProperty]
        public List<ArtImage> artImages { get; set; }
        public async Task OnGet(CancellationToken cancellationToken)
        {
            artImages = await _artService.GetRecentImage(cancellationToken);
        }
    }
}
