using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.Art;
using Framework;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebGallery.Areas.Admin.Pages;

public class CreateProjectModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public ArtCreateModel? CreateModel { get; set; }
    public void OnGet()
    {

    }

    public async Task<IActionResult> OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var createDto = new ArtCreateDto(CreateModel!.ProjectName, CreateModel.CityName, CreateModel.Description, CreateModel.CreatedAt);
        createDto.PerFinishedAt = CreateModel.FinishedAt;

        if (CreateModel!.MainImageFile != null)
        {
            var mainImagePath = await FileService.SaveFileAsync(CreateModel.MainImageFile);
            createDto.MainImagePath = mainImagePath;
        }

        if (CreateModel.ImagesFiles!.Any() && CreateModel.ImagesFiles != null)
        {
            var imagesPath = await FileService.SaveManyFiles(CreateModel.ImagesFiles);
            createDto.ImagesPath = imagesPath;
        }

        var result = await _artService.CreateProject(createDto);
        if (!result.IsSuccess)
        {
            TempData["Message"] = result.Message;
            return Page();
        }

        TempData["Message"] = result.Message;
        return RedirectToPage("Projects");
    }
}

public class ArtCreateModel
{
    [DisplayName("نام پروژه")]
    [Required(ErrorMessage = "نام پروژه الزامی است")]
    [MaxLength(100, ErrorMessage = "نام پروژه نباید بیشتر از 50 حرف باشد")]
    public required string ProjectName { get; set; }
    [DisplayName("توضیحات")]
    [Required(ErrorMessage = "توضیحات پروژه الزامی است")]
    [MaxLength(4000, ErrorMessage = "توضیحات نباید بیشتر از 4000 حرف باشد")]
    public required string Description { get; set; }
    [DisplayName("نام شهر")]
    [Required(ErrorMessage = "نام شهر را وارد کنید")]
    [MaxLength(100, ErrorMessage = "تعداد حرف ها بیش از حد مجاز شد!")]
    public required string CityName { get; set; }
    [DisplayName("عکس اصلی")]
    public IFormFile? MainImageFile { get; set; }
    public List<IFormFile>? ImagesFiles { get; set; } = new();
    [DisplayName("تاریخ شروع کار")]
    [Required(ErrorMessage = "تاریخ شروع را وارد کنید")]
    [RegularExpression(@"^\d{4}/(0[1-9]|1[0-2])/(0[1-9]|[12]\d|3[01])$", ErrorMessage = "فرمت تاریخ باید yyyy/mm/dd باشد")]
    public required string CreatedAt { get; set; }
    [DisplayName("تاریخ اتمام کار")]
    public string? FinishedAt { get; set; }
}
