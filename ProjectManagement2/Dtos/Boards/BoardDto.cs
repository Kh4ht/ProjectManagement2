using ProjectManagement2.Enums;

namespace ProjectManagement2.Dtos.Boards;

public class BoardDto
{
    public required long Id { get; set; }
    public required string Name { get; set; }
    public required long CreatedById { get; set; }
    public required string createdByName { get; set; }
    public required string? Description { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime JoinedAt { get; set; }
    public required BoardRole Role { get; set; }
}