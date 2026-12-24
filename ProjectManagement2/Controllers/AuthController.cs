using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Auth;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Login(LoginDto loginDto)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Username ==  loginDto.Username);
        
        if (user == null || IsValidPassword(loginDto.Password, user.HashedPassword))
            return Unauthorized("Invalid username or password");
        
        return Ok(); // TODO: generate token
    }

    // [HttpPost]
    // public IActionResult Register()
    // {
    //     
    // }

    #region UserHelpers

    private bool IsValidPassword(string password, string hashedPass) => BCrypt.Net.BCrypt.Verify(password, hashedPass);

    #endregion
}