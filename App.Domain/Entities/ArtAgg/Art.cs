using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities;

public class Art
{
    public Art()
    {
        Images = new();
        CreatedAt = DateOnly.FromDateTime(DateTime.Now);
    }
    public int Id { get; set; }
    [MaxLength(300)]
    public required string ProjectName { get; set; }
    [MaxLength(4000)]
    public required string Description { get; set; }
    public List<ArtImage> Images { get; private set; } //ValueObject
    public DateOnly CreatedAt { get; set; }
    public DateOnly FinishedAt { get; set; }
}