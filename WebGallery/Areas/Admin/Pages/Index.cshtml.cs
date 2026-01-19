using App.Domain.Entities.MessageAgg;
using App.Services.Contracts.Message;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebGallery.Areas.Admin.Pages;

public class IndexModel(IMessageService _messageService) : PageModel
{
    [BindProperty]
    public List<MessageEntity> Messages { get; set; } = new();
    public async Task OnGet(CancellationToken cancellationToken)
    {
        //var result = await _messageService.GetRecent(cancellationToken);
        //if (!result.IsSuccess)
        //{
        //    TempData["Message"] = result.Message;
        //    Page();
        //}
        //Messages = result.Data!;
    }
}
