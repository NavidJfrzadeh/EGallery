using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.ArtInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebGallery.Areas.Admin.Pages;

public class UpdateProjectModel(IArtService _artService) : PageModel
{
    [BindProperty]
    public ArtUpdateModel? artUpdateModel { get; set; }
    public async Task<IActionResult> OnGet(int id = 0, CancellationToken cancellationToken = default)
    {
        var result = await _artService.GetById(id, cancellationToken);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToPage("Index");
        }

        artUpdateModel = new ArtUpdateModel(result.Data!);
        ViewData["Title"] = artUpdateModel.ProjectName;
        return Page();
    }

    public async Task<IActionResult> OnPost(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        return Page();
    }

    public class ArtUpdateModel
    {
        public ArtUpdateModel(ArtDto dto)
        {
            Id = dto.Id;
            ProjectName = dto.ProjectName;
            Description = dto.Description;
            MainImagePath = dto.MainImage;
            ImagesPaths = dto.Images!;
            CityName = dto.CityName;
            CreatedAt = dto.PerCreatedAt;
            FinishedAt = dto.PerFinishedAt;
        }
        public ArtUpdateModel()
        {

        }
        public int Id { get; set; }
        [DisplayName("نام پروژه")]
        [Required(ErrorMessage = "نام پروژه الزامی است")]
        [MaxLength(100, ErrorMessage = "نام پروژه نباید بیشتر از 50 حرف باشد")]
        public string ProjectName { get; set; }
        [DisplayName("توضیحات")]
        [Required(ErrorMessage = "توضیحات پروژه الزامی است")]
        [MaxLength(4000, ErrorMessage = "توضیحات نباید بیشتر از 4000 حرف باشد")]
        public string Description { get; set; }
        [DisplayName("نام شهر")]
        [Required(ErrorMessage = "نام شهر را وارد کنید")]
        [MaxLength(100, ErrorMessage = "تعداد حرف ها بیش از حد مجاز شد!")]
        public string CityName { get; set; }
        public string? MainImagePath { get; set; }
        public List<string> ImagesPaths { get; set; } = new();
        [DisplayName("عکس اصلی")]
        public IFormFile? MainImageFile { get; set; }
        public List<IFormFile>? ImagesFiles { get; set; }
        [DisplayName("تاریخ شروع کار")]
        public string CreatedAt { get; set; }
        [DisplayName("تاریخ اتمام کار")]
        [Required(ErrorMessage = "تاریخ پایان کار کار را وارد کنید")]
        [RegularExpression(@"^\d{4}/(0[1-9]|1[0-2])/(0[1-9]|[12]\d|3[01])$", ErrorMessage = "فرمت تاریخ باید به صورت yyyy/mm/dd باشد")]
        public string FinishedAt { get; set; }
    }
}
