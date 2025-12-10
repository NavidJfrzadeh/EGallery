using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Art;

public class ArtDetailsModel : PageModel
{
    [BindProperty]
    public ArtViewModel artViewModel { get; set; }
    public void OnGet(int id)
    {

    }
}

public class ArtViewModel
{
    public int Id { get; set; }
    public string MainImg { get; set; }
    public List<string>? ImageAddresses { get; set; }
}