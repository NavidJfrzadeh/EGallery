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
}