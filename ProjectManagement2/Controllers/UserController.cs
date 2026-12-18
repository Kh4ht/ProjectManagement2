using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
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
            
            if (UsernameExists(newUser.Username))
                return Conflict(new Exception("Username already exists"));

            dbContext.Users.Add(newUser);
            dbContext.SaveChanges();

            return Ok(newUser.Id);
        }
        catch (Exception)
        {
            return StatusCode(500, new Exception(ResponseMsg.C500));
        }
    }

    #region User Helpers

    private bool UsernameExists(string username) => dbContext.Users.Any(user => user.Username == username);

    #endregion
}