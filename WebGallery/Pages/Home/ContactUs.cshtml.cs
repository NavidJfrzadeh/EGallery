using App.Domain.Entities.MessageAgg.Dtos;
using App.Services.Contracts.Message;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Pages.Home;

public class ContactUsModel(IMessageService _messageService) : PageModel
{
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPost(string name, string email, string comments)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError(string.Empty, "تمام ورودی ها را وارد کنید");
            return Page();
        }

        var messageDto = new CreateMessageDto()
        {
            Name = name,
            Email = email,
            Comments = comments
        };

        var result = await _messageService.CreateMessage(messageDto);

        TempData["Message"] = result.Message;
        return Page();
    }
}