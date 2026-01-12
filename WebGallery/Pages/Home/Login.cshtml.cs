using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebGallery.Pages.Home;

public class LoginModel : PageModel
{
    public InputModel? Model { get; set; }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPost(CancellationToken cancellationToken)
    {
        return Page();
    }
}

public class InputModel
{
    [Required(ErrorMessage = "نام کاربری را وارد کنید")]
    [MaxLength(100)]
    public string UserName { get; set; }
    [Required(ErrorMessage = "رمز عبور را وارد کنید")]
    [MaxLength(100)]
    public string Password { get; set; }
}