using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities.MessageAgg;

public class MessageEntity
{
    public MessageEntity()
    {
        CreatedAt = DateTime.Now;
    }
    public int Id { get; set; }
    [MaxLength(100)]
    public required string Name { get; set; }
    [MaxLength(100)]
    public required string Email { get; set; }
    [MaxLength(4000)]
    public required string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}