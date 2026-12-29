using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Users;
using ProjectManagement2.Enums;
using ProjectManagement2.Extensions;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(ProjectManagement2Context dbContext) : ControllerBase
{
    
    [Authorize(Roles = nameof(AuthRoles.Admin))]
    [HttpGet]
    public IActionResult GetByCriteria([FromQuery] SearchUserDto searchUserDto)
    {
        try
        {
            var data =
                from user in dbContext.Users

                where (searchUserDto.Username == null || user.Username.ToLower().Contains(searchUserDto.Username.ToLower()))
                    && (searchUserDto.Email == null || (user.Email != null && user.Email.ToLower().Contains(searchUserDto.Email.ToLower())))
                    && (searchUserDto.IsAdmin == null || user.IsAdmin == searchUserDto.IsAdmin)

                select new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin,
                    CreatedAt = user.CreatedAt
                };

            return Ok(data);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [Authorize]
    [HttpPut("{id:long}")]
    public IActionResult Update(long id, UpdateUserDto updateUserDto)
    {
        try
        {
            if (id != updateUserDto.Id)
                return BadRequest(new { message = "Id Mismatch" });
            
            if (id != User.GetId())
                return StatusCode(403, new { message = "You can only update your own account" });

            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            if (dbContext.Users.Any(u => u.Id != id && u.Username.ToLower() == updateUserDto.Username.ToLower()))
                return Conflict(new { message = "Username already exists" });

            if (updateUserDto.Email != null && dbContext.Users.Any(u => u.Id != id && u.Email == updateUserDto.Email))
                return Conflict(new { message = "Email already exists" });

            user.Username = updateUserDto.Username;
            user.Email = updateUserDto.Email;

            dbContext.SaveChanges();
            
            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [Authorize]
    [HttpDelete("{id:long}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (User.GetId() != id)
                return BadRequest(new { message = "Id Mismatch" });
            
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            dbContext.Users.Remove(user);
            
            dbContext.SaveChanges();
            
            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }
}
