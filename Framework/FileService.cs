using Microsoft.AspNetCore.Http;

namespace Framework;

public static class FileService
{
    private const long _maxSize = 10 * 1048576; //10 megabyte
    private static string[] _allowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

    public static async Task<string> SaveFile(IFormFile file)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("فایلی ارسال نشده است.");

        if (file.Length > _maxSize)
            throw new ArgumentException($"حجم فایل نباید بیشتر از {_maxSize / 1048576} مگابایت باشد.");

        if (file.ContentType.StartsWith("image/"))
            throw new ArgumentException("فایل باید تصویر باشد.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(extension) || !_allowedExtensions.Contains(extension))
            throw new ArgumentException("فرمت فایل مجاز نیست.");

        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Arts");

        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/Arts/{fileName}";
    }

    public static async Task DeleteFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/', '\\'));

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
