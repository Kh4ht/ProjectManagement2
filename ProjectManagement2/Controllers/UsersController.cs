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
    public IActionResult Delete(long id)
    {
        try
        {
            if (User.GetId() != id)
                return StatusCode(403, new { message = "You can only delete your own account" });
            
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);
            
            if (user == null)
                return NotFound(new { message = "User not found" });
            
            // Rolls back automatically if we don't reach Commit
            using var transaction = dbContext.Database.BeginTransaction();

            TransferSharedBoards(id);

            var userOnly1MemberBoards =
                from boardMember in dbContext.BoardMembers.Where(bm => bm.UserId == id)
                from board in dbContext.Boards.Where(b => b.Id == boardMember.BoardId)

                where !dbContext.BoardMembers.Any(bm => bm.BoardId == board.Id && bm.UserId != id)

                select board;
            
            dbContext.BoardInvitations.RemoveRange(dbContext.BoardInvitations.Where(i => i.InvitedById == id));

            // Cascades to the lists, cards, members and invitations of these boards
            dbContext.Boards.RemoveRange(userOnly1MemberBoards);

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
            transaction.Commit();
            
            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    #region Helpers

    private void TransferSharedBoards(long userId)
    {
        // His ownerships on boards that have other members
        var ownerships = dbContext.BoardMembers.Where(bm => bm.UserId == userId && bm.Role == BoardRole.Owner
            && dbContext.BoardMembers.Any(other => other.BoardId == bm.BoardId && other.UserId != userId)).ToList();

        foreach (var ownership in ownerships)
        {
            var others = dbContext.BoardMembers.Where(bm => bm.BoardId == ownership.BoardId && bm.UserId != userId).ToList();
            var newOwner = others[Random.Shared.Next(others.Count)];

            // Remove his membership first: a board can't have two owners
            dbContext.BoardMembers.Remove(ownership);
            dbContext.SaveChanges();

            newOwner.Role = BoardRole.Owner;
            dbContext.SaveChanges();
        }
    }

    // Board names are unique per creator, so add a number if the name is taken
    private string GetAvailableBoardName(long userId, string name)
    {
        var newName = name;

        for (var i = 2; dbContext.Boards.Any(b => b.CreatedById == userId && b.Name == newName); i++)
        {
            var suffix = $" ({i})";
            newName = name[..Math.Min(name.Length, 40 - suffix.Length)] + suffix; // 40 = max name length
        }

        return newName;
    }

    #endregion
}
