using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtls.Boards;
using ProjectManagement2.Enums;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BoardController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveBoardDto saveBoardDto)
    {
        try
        {
            var creatorId = saveBoardDto.CreatedById;
            
            // CRAETE Board
            var newBoard = new Board()
            {
                Name = saveBoardDto.Name,
                CreatedById = creatorId,
                Description = saveBoardDto.Description
            };
            
            if (BoardNameExistsForUser(creatorId, newBoard.Name))
                return Conflict(new Exception("Board name already exists"));
            
            if (!CreatorIdExists(creatorId))
                return BadRequest(new Exception("CreatorId not found")); // TODO: Check if the this is the correct response code for this error
            
            dbContext.Boards.Add(newBoard);
            
            // CREATE BoardMember
            var newBoardMember = new BoardMember()
            {
                Board = newBoard,
                UserId = creatorId,
                Role = BoardRole.Owner
            };
            
            if (BoardMemberExists(newBoardMember))
                return Conflict(new Exception("Board member already exists"));
            
            dbContext.BoardMembers.Add(newBoardMember);
            
            dbContext.SaveChanges();
            
            return Ok(newBoard.Id);
        }
        catch (Exception)
        {
            // TODO: Ask if we need this for production: logger.LogError(e, "Failed to create board for user {UserId}", saveBoardDto.CreatedById);
            return StatusCode(500, new Exception(ResponseMsg.C500));
        }
    }

    #region Board Helpers

    private bool CreatorIdExists(long userId) => dbContext.Users.Any(u => u.Id == userId);
    private bool BoardNameExistsForUser(long userId, string boardName) => dbContext.Boards.Any(b => b.CreatedById == userId && b.Name == boardName);

    #endregion

    #region BoardMember Helpers

    private bool BoardMemberExists(BoardMember  newBoardMember) => dbContext.BoardMembers.Any(b => b.Id == newBoardMember.Id && b.UserId == newBoardMember.UserId);

    #endregion
}