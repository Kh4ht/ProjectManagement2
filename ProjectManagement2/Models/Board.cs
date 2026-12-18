using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class Board
{
    public long Id { get; set; }

    // REQUIRED
    
    [MaxLength(40)]
    public required string Name { get; set; }

    // Who created it (history only). Current ownership lives in BoardMember.Role.
    [ForeignKey(nameof(CreatedBy))]
    public required long CreatedById { get; set; }
    public User? CreatedBy { get; set; }

    // OPTIONAL
    
    [MaxLength(1000)]
    public required string? Description { get; set; }

    // AUTO-INITIALIZED
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
