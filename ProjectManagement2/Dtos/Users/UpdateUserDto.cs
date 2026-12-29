namespace ProjectManagement2.Dtos.Users;

public class UpdateUserDto
{
    public long Id { get; set; }
    public string Username { get; set; }
    public string? Email { get; set; }
}