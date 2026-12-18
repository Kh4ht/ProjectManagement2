using System.ComponentModel.DataAnnotations.Schema;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Models;

public class BoardMember
{
    public long Id { get; set; }

    // REQUIRED

    [ForeignKey(nameof(Board))]
    public long BoardId { get; set; }
    public Board? Board { get; set; }

    [ForeignKey(nameof(User))]
    public required long UserId { get; set; }
    public User? User { get; set; }

    public required BoardRole Role { get; set; }
    
    // OPTIONAL
    
    // AUTO-INITIALIZED
    
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}