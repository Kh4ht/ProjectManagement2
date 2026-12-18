using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class BoardList
{
    public long Id { get; set; }

    [ForeignKey(nameof(Board))]
    public long BoardId { get; set; }
    public Board Board { get; set; } = null!;

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public double Position { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
