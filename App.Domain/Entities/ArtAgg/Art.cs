namespace App.Domain.Entities;

public class Art
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public List<Image> Images { get; set; }
    public int MyProperty { get; set; }
}