using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class Board
{
    public long Id { get; set; }
    
    [MaxLength(40)]
    public string Name { get; set; }

    // Who created it (history only). Current ownership lives in BoardMember.Role.
    [ForeignKey(nameof(CreatedBy))]
    public long? CreatedById { get; set; }
    public User? CreatedBy { get; set; }

    // OPTIONAL
    
    [MaxLength(1000)]
    public string? Description { get; set; }

    // AUTO-INITIALIZED
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
