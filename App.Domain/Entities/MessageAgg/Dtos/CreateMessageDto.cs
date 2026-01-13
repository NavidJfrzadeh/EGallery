namespace App.Domain.Entities.MessageAgg.Dtos;

public class CreateMessageDto
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Comments { get; set; }
}
