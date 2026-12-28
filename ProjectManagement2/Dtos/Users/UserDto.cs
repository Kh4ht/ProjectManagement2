namespace ProjectManagement2.Dtos.Users;

public class UserDto
{
    public required long Id { get; set; }
    public required string Username { get; set; }
    public required string? Email { get; set; }
    public required bool IsAdmin { get; set; }
    public required DateTime CreatedAt { get; set; }
}
