using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class User
{
    public long Id { get; set; }
    
    // REQUIRED
    
    [MaxLength(30)]
    public required string Username { get; set; }
    public required string HashedPassword { get; set; }
    
    // OPTIONAL
    
    [MaxLength(254)]
    public required string? Email { get; set; }
    
    // AUTO-INITIALIZED
    
    public bool IsAdmin { get; set; } // false by default
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
