using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class ListCard
{
    public int Id { get; set; }

    [ForeignKey(nameof(BoardList))]
    public int BoardListId { get; set; }
    public BoardList BoardList { get; set; } = null!;

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(4000)]
    public string? Description { get; set; }

    public double Position { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(CreatedBy))]
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
}
