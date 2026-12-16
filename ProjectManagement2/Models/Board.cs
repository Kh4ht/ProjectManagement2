using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class Board
{
    public int Id { get; set; }

    [MaxLength(40)]
    public string Name { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Who created it (history only). Current ownership lives in BoardMember.Role.
    [ForeignKey(nameof(CreatedBy))]
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
}
