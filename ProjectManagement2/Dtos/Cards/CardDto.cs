namespace ProjectManagement2.Dtos.Cards;

public class CardDto
{
    public required long Id { get; set; }
    public required long BoardListId { get; set; }
    public required string Title { get; set; }
    public required string? Description { get; set; }
    public required double Position { get; set; }
    public required DateTime? DueDate { get; set; }
    public required bool IsCompleted { get; set; }
    public required bool IsArchived { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required long? CreatedById { get; set; }
}
