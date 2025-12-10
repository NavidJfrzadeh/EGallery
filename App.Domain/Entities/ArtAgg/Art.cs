using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities;

public class Art
{
    public int Id { get; set; }
    [MaxLength(300)]
    public string ProjectName { get; set; }
    [MaxLength(4000)]
    public string Description { get; set; }
    [MaxLength(4000)]
    public required string MainImg { get; set; }
    public List<string>? ImagesAddr { get; set; } = new();
}