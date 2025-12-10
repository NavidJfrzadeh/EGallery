using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Home;

public class ArtMenuModel : PageModel
{
    [BindProperty]
    public List<ArtListModel>? artListModel { get; set; }
    public void OnGet()
    {

    }

    public class ArtListModel
    {
        public int Id { get; set; }
        public string ImgAddr { get; set; }
        public string Title { get; set; }
        public string? ProjectName { get; set; }
    }
}
