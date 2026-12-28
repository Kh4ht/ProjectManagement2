namespace ProjectManagement2.Dtos.BoardLists;

public class BoardListDto
{
    public required long Id { get; set; }
    public required string Name { get; set; }
    public required double Position { get; set; }
    public required bool IsArchived { get; set; }
    public required DateTime CreatedAt { get; set; }
}
