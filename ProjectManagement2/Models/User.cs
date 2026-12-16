using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class User
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Username { get; set; } = null!;

    [MaxLength(254)]
    public string? Email { get; set; }

    public string HashedPassword { get; set; } = null!;
    public bool IsAdmin { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
