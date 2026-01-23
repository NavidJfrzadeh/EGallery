using App.Domain.Entities.AdminAgg;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace WebGallery.Pages.Account;

public class LoginModel(IOptions<AdminUserOption> admin) : PageModel
{
    [BindProperty]
    public string Username { get; set; } = string.Empty;
    [BindProperty]
    public string Password { get; set; } = string.Empty;
    public void OnGet()
    {

    }

    public async Task<IActionResult> OnPostAsync(string? ReturnUrl=null)
    {
        //Create Service Method for login
        if (Username != admin.Value.Username || Password != admin.Value.Password)
        {
            ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است");
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, Username),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(claims, "AdminCookie");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            "AdminCookie",
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true
            });


        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Admin/Index");
    }
}
