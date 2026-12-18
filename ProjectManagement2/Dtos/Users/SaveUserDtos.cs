using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtls.Users;

public class SaveUserDtos
{
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Username { get; set; }
    
    [EmailAddress]
    public string? Email { get; set; }
    
    [Required]
    [StringLength(20, MinimumLength = 8)]
    public string Password { get; set; }
}