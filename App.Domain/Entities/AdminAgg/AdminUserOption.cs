using System.ComponentModel.DataAnnotations;

namespace App.Domain.Entities.AdminAgg;

public class AdminUserOption
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}
