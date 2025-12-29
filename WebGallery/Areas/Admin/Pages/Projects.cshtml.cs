using App.Domain.Entities._0.Common;
using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Areas.Admin.Pages
{
    public class ProjectsModel(IArtService _artService) : PageModel
    {
        [BindProperty]
        public PageResult<ArtListDto>? PageResult { get; set; } = new();
        public async Task OnGet(int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            var result = await _artService.GetByPage(pageNumber, cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Message;
            }

            PageResult = result.Data;
        }

        public async Task<IActionResult> OnPostSearch(string searchText, int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            //pagination must be fixed
            if (string.IsNullOrEmpty(searchText))
            {
                TempData["ErrorMessage"] = "کلمه ای برای جست و جو وارد کنید";
                return Page();
            }

            var result = await _artService.SearchArts(searchText, pageNumber, cancellationToken);

            if (!result.IsSuccess)
            {
                TempData["ErrorMessage"] = result.Message;
                return Page();
            }

            PageResult = result.Data;
            return Page();
        }
    }
}