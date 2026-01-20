using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities.ArtAgg;

public class Art
{
    public Art()
    {
        Images = new();
        CreatedAt = DateOnly.FromDateTime(DateTime.Now);
    }
    public int Id { get; set; }
    [MaxLength(200)]
    public required string ProjectName { get; set; }
    [MaxLength(200)]
    public required string CityName { get; set; }
    [MaxLength(4000)]
    public required string Description { get; set; }
    public List<ArtImage> Images { get; private set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly FinishedAt { get; set; }

    public void SetImages(List<ArtImage> images)
    {
        Images.AddRange(images);
    }

    public void RemoveImages(List<string> paths)
    {
        var correctPaths = paths.Select(p => string.Format("/Arts/{0}", Path.GetFileName(p))).ToList();
        Images.RemoveAll(i => correctPaths.Contains(i.ImagePath));
    }
}