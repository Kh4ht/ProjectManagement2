using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Auth;
using ProjectManagement2.Enums;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(ProjectManagement2Context dbContext, SymmetricSecurityKey signingKey) : ControllerBase
{
    [HttpPost("users")]
    public ActionResult Create([FromBody] RegisterDto registerDto)
    {
        try
        {
            var newUser = new User
            {
                Username = registerDto.Username!,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password!),
                Email = registerDto.Email,
            };

            if (UsernameExists(newUser.Username))
                return Conflict(new { message = "Username already exists" });

            dbContext.Users.Add(newUser);
            dbContext.SaveChanges();

            return Ok(newUser.Id);
        }
        catch
        {
            return StatusCode(500, new {message = ResponseMsg.C500});
        }
    }

    [HttpPost("tokens")]
    public IActionResult Login(LoginDto loginDto)
    {
        var user = dbContext.Users.FirstOrDefault(u => u.Username ==  loginDto.Username);
        
        if (user == null || !IsValidPassword(loginDto.Password!, user.HashedPassword))
            return Unauthorized("Invalid username or password");
        
        // TODO: generate token
        var token = GenerateJwtToken(user, loginDto.RememberMe);
        
        return Ok(token); 
    }

    #region UserHelpers

    private bool UsernameExists(string username) => dbContext.Users.Any(user => user.Username.ToLower() == username.ToLower());
    private bool IsValidPassword(string password, string hashedPass) => BCrypt.Net.BCrypt.Verify(password, hashedPass);

    private string GenerateJwtToken(User user, bool rememberMe)
    {
        // Claims
        var claims = new List<Claim>();
        
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
        claims.Add(new Claim(ClaimTypes.Name, user.Username));
        claims.Add(user.IsAdmin
            ? new Claim(ClaimTypes.Role, nameof(AuthRoles.Admin))
            : new Claim(ClaimTypes.Role, nameof(AuthRoles.User)));

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(rememberMe ? TokenInfo.ValidityPeriodLong : TokenInfo.ValidityPeriodShort),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    #endregion
}