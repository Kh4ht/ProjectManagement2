using System.ComponentModel.DataAnnotations.Schema;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Models;

public class BoardMember
{
    public int Id { get; set; }

    [ForeignKey(nameof(Board))]
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;

    [ForeignKey(nameof(User))]
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public BoardRole Role { get; set; } = BoardRole.Member;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}