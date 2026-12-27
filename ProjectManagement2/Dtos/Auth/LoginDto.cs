using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.Auth;

public class LoginDto
{
    [Required]
    public string? Username { get; set; }
    
    [Required]
    public string? Password { get; set; }
    
    public bool RememberMe { get; set; }
}