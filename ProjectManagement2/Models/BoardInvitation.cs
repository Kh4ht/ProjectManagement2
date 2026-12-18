using System.ComponentModel.DataAnnotations.Schema;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Models;

public class BoardInvitation
{
    public long Id { get; set; }

    [ForeignKey(nameof(Board))]
    public long BoardId { get; set; }
    public Board Board { get; set; } = null!;

    [ForeignKey(nameof(InvitedUser))]
    public long InvitedUserId { get; set; }      // the person being invited
    public User InvitedUser { get; set; } = null!;

    [ForeignKey(nameof(InvitedBy))]
    public long InvitedById { get; set; }        // the owner who sent it
    public User InvitedBy { get; set; } = null!;

    public BoardInvitationStatus Status { get; set; } = BoardInvitationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RespondedAt { get; set; }
}