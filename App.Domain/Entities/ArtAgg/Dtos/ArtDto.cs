namespace App.Domain.Entities.ArtAgg.Dtos;

public class ArtDto
{
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string CityName { get; set; }
    public string Description { get; set; }
    public string MainImage { get; set; }
    public List<string>? Images { get; set; } = new();
    public DateOnly CreatedAt { get; set; }
    public DateOnly FinishedAt { get; set; }
    public string PerCreatedAt { get; set; }
    public string PerFinishedAt { get; set; }
}
