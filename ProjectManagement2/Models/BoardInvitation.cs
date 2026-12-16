using System.ComponentModel.DataAnnotations.Schema;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Models;

public class BoardInvitation
{
    public int Id { get; set; }

    [ForeignKey(nameof(Board))]
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;

    [ForeignKey(nameof(InvitedUser))]
    public int InvitedUserId { get; set; }      // the person being invited
    public User InvitedUser { get; set; } = null!;

    [ForeignKey(nameof(InvitedBy))]
    public int InvitedById { get; set; }        // the owner who sent it
    public User InvitedBy { get; set; } = null!;

    public BoardInvitationStatus Status { get; set; } = BoardInvitationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}