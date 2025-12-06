namespace App.Domain.Entities;

public class Image
{
    public int ArtId { get; set; }
    public Art Art { get; set; }
    public string Address { get; set; }
}