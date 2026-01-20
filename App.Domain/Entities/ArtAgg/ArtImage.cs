using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities.ArtAgg;

public class ArtImage
{
    [MaxLength(500)]
    public string ImagePath { get; private set; }
    public bool IsMain { get; private set; }
    public ArtImage(bool isMain, string imagePath)
    {
        ImagePath = imagePath;
        IsMain = isMain;
    }

    public override bool Equals(object? obj)
    {
        return obj is ArtImage other &&
               ImagePath == other.ImagePath &&
               IsMain == other.IsMain;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImagePath, IsMain);
    }
}