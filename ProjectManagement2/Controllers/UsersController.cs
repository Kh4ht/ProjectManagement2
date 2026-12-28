using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Users;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = nameof(AuthRoles.Admin))]
public class UsersController(ProjectManagement2Context dbContext) : ControllerBase
{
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
}
