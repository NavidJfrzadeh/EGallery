namespace App.Domain.Entities.ArtAgg.Dtos;

public class ArtCreateDto
{
    public ArtCreateDto(string projectName, string cityName, string description, string createdAt)
    {
        ProjectName = projectName;
        CityName = cityName;
        Description = description;
        PerCreatedAt = createdAt;
        ImagesPath = new();
        Images = new();
    }
    public string ProjectName { get; set; }
    public string CityName { get; set; }
    public string Description { get; set; }
    public string? MainImagePath { get; set; }
    public List<string> ImagesPath { get; set; }
    public DateOnly CreatedAt { get; set; }
    public DateOnly FinishedAt { get; set; }
    public string PerCreatedAt { get; set; }
    public string? PerFinishedAt { get; set; }
    public List<ArtImage> Images { get; set; }
}
