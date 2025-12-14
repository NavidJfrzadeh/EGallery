using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities.AdminAgg;

public class Admin
{
    public int Id { get; set; }
    [MaxLength(300)]
    public required string Name { get; set; }
    [MaxLength(300)]
    public required string Family { get; set; }
    [DataType(DataType.PhoneNumber)]
    public required string Mobile { get; set; }
    [MaxLength(300)]
    [DataType(DataType.EmailAddress)]
    public required string Email { get; set; }
}
