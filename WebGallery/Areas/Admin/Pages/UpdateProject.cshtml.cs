using App.Domain.Entities.ArtAgg;
using App.Domain.Entities.ArtAgg.Dtos;
using App.Services.Contracts.Art;
using Framework;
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
            TempData["Message"] = result.Message;
            return RedirectToPage("Index");
        }

        artUpdateModel = new ArtUpdateModel(result.Data!);
        return Page();
    }

    public async Task<IActionResult> OnPost(CancellationToken cancellationToken)
    {
        var artResult = await _artService.GetById(artUpdateModel?.Id ?? 0, cancellationToken);
        if (!artResult.IsSuccess)
        {
            TempData["Message"] = artResult.Message;
            return RedirectToPage("Index");
        }

        if (!ModelState.IsValid)
        {
            artUpdateModel = new ArtUpdateModel(artResult.Data!);
            return Page();
        }

        var artDto = new ArtDto()
        {
            Id = artUpdateModel!.Id,
            ProjectName = artUpdateModel.ProjectName,
            Description = artUpdateModel.Description,
            CityName = artUpdateModel.CityName,
            PerCreatedAt = artUpdateModel.CreatedAt,
            PerFinishedAt = artUpdateModel.FinishedAt,
            Images = artUpdateModel.Images,
            DeleteIds = artUpdateModel.DeletedImageIds
        };

        string mainImagePath = string.Empty;
        if (artUpdateModel.MainImageFile is not null)
        {
            FileService.DeleteFile(artResult.Data!.MainImage?.ImagePath);
            mainImagePath = await FileService.SaveFileAsync(artUpdateModel.MainImageFile);
            artDto.MainImage = new ArtImage(true, mainImagePath);
        }

        var ResultUpdate = await _artService.UpdateProject(artDto);
        TempData["Message"] = ResultUpdate.Message;
        return RedirectToPage("Projects");
    }

    public class ArtUpdateModel
    {
        public ArtUpdateModel(ArtDto dto)
        {
            Id = dto.Id;
            ProjectName = dto.ProjectName;
            Description = dto.Description;
            MainImage = dto.MainImage;
            Images = dto.Images!;
            CityName = dto.CityName;
            CreatedAt = dto.PerCreatedAt;
            FinishedAt = dto.PerFinishedAt;
            DeletedImageIds = dto.DeleteIds;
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
        public ArtImage? MainImage { get; set; }
        public List<(int Id, string ImagePath)> Images { get; set; } = new();
        public List<int> DeletedImageIds { get; set; } = new();
        [DisplayName("عکس اصلی")]
        public IFormFile? MainImageFile { get; set; }
        public List<IFormFile>? ImagesFiles { get; set; }
        [DisplayName("تاریخ شروع کار")]
        [Required(ErrorMessage = "تاریخ شروع را وارد کنید")]
        [RegularExpression(@"^\d{4}/(0[1-9]|1[0-2])/(0[1-9]|[12]\d|3[01])$", ErrorMessage = "فرمت تاریخ باید yyyy/mm/dd باشد")]
        public string CreatedAt { get; set; }
        [DisplayName("تاریخ اتمام کار")]
        public string? FinishedAt { get; set; }
    }
}
