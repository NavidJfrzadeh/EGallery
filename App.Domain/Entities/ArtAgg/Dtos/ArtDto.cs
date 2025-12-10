namespace App.Domain.Entities.ArtAgg.Dtos;

public class ArtDto
{
    public int Id { get; set; }
    public string ProjectName { get; set; }
    public string Description { get; set; }
    public string MainImage { get; set; }
    public List<string>? ImagesAddr { get; set; } = new();
}
