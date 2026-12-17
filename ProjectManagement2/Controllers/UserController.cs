using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtls.Users;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public ActionResult Create([FromBody] SaveUserDtos saveUserDtos)
    {
        try
        {
            var newUser = new User
            {
                Username = saveUserDtos.Username,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(saveUserDtos.Password),
                
                Email = saveUserDtos.Email,
            };
            
            var userAlreadyExists = dbContext.Users.Any(user => user.Username == newUser.Username);
            if (userAlreadyExists)
                return Conflict(new { message = "Username already exists" });

            dbContext.Users.Add(newUser);
            dbContext.SaveChanges();

            return Ok(newUser.Id);
        }
        catch (Exception)
        {
            return StatusCode(500, new Exception("An unexpected error occurred"));
        }
    }
}