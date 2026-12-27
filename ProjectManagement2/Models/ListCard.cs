using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Models;

public class ListCard
{
    public long Id { get; set; }

    [ForeignKey(nameof(BoardList))]
    public long BoardListId { get; set; }
    public BoardList? BoardList { get; set; }

    [MaxLength(200)]
    public string Title { get; set; }

    public double Position { get; set; }
    
    [ForeignKey(nameof(CreatedBy))]
    public long CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    
    // OPTIONAL
    
    [MaxLength(4000)]
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    
    // AUTO-INITIALIZED

    public bool IsArchived { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
