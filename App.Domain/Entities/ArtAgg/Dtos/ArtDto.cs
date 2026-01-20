namespace App.Domain.Entities.ArtAgg.Dtos;

public class ArtDto
{
    public ArtDto()
    {
        ImagePaths = new();
        DeleteImagePaths = new();
        NewImagePaths = new();
        NewImages = new();
    }
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string CityName { get; set; }
    public string Description { get; set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly FinishedAt { get; set; }
    public string PerCreatedAt { get; set; }
    public string? PerFinishedAt { get; set; }
    //for Displaying
    public string? MainImagePath { get; set; }
    public List<string> ImagePaths { get; set; }
    //Store new Image Paths
    public List<string> NewImagePaths { get; set; }
    //Store Paths for Delete
    public string? DeleteMainImagePath { get; set; }
    public List<string> DeleteImagePaths { get; set; }
    //Create New Images
    public List<ArtImage> NewImages { get; set; }
}
