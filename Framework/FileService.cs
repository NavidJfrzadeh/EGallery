using Microsoft.AspNetCore.Http;

namespace Framework;

public static class FileService
{
    private const long _maxSize = 10 * 1048576; //10 megabyte
    private static string[] _allowedExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

    public static async Task<string> SaveFileAsync(IFormFile file)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("فایلی ارسال نشده است.");

        if (file.Length > _maxSize)
            throw new ArgumentException($"حجم فایل نباید بیشتر از {_maxSize / 1048576} مگابایت باشد.");

        if (!file.ContentType.StartsWith("image/"))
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

    public static async Task<List<string>> SaveManyFiles(IEnumerable<IFormFile> files)
    {
        if (files == null || !files.Any())
            throw new ArgumentException("هیچ فایلی ارسال نشده است.");

        var result = new List<string>();

        foreach (var file in files)
        {
            var path = await SaveFileAsync(file);
            result.Add(path);
        }

        return result;
    }


    public static bool DeleteFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        filePath = Path.GetFileName(filePath);
        var root = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Arts");
        var fullPath = Path.GetFullPath(Path.Combine(root, filePath.TrimStart('/', '\\')));

        if (!fullPath.StartsWith(root))
            return false;

        if (!File.Exists(fullPath))
            return false;

        File.Delete(fullPath);
        return true;
    }

    public static int DeleteManyFiles(List<string> filePaths)
    {
        if (filePaths is null || !filePaths.Any())
            return 0;

        var deletedFiles = 0;

        foreach (var path in filePaths)
        {
            if (DeleteFile(path))
                deletedFiles++;
        }

        return deletedFiles;
    }
}