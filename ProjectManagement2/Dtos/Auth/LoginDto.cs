using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.Auth;

public class LoginDto
{
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string? Username { get; set; }
    
    [Required]
    [StringLength(20, MinimumLength = 8)]
    public string? Password { get; set; }
    
    public bool RememberMe { get; set; }
}