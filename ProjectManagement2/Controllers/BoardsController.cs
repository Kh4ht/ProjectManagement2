using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Boards;
using ProjectManagement2.Enums;
using ProjectManagement2.Extensions;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BoardsController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveBoardDto saveBoardDto)
    {
        try
        {
            var creatorId = User.GetId();
            
            // CRAETE Board
            var newBoard = new Board()
            {
                Name = saveBoardDto.Name!,
                CreatedById = creatorId,
                Description = saveBoardDto.Description
            };
            
            if (BoardNameExistsForUser(creatorId, newBoard.Name))
                return Conflict(new { message = "Board name already exists" });
            
            if (!CreatorIdExists(creatorId))
                return BadRequest(new { message = "CreatorId not found" }); // TODO: Check if the this is the correct response code for this error
            
            dbContext.Boards.Add(newBoard);
            
            // CREATE BoardMember
            var newBoardMember = new BoardMember()
            {
                Board = newBoard,
                UserId = creatorId,
                Role = BoardRole.Owner
            };
            
            if (BoardMemberExists(newBoardMember))
                return Conflict(new { message = "Board member already exists" });
            
            dbContext.BoardMembers.Add(newBoardMember);
            
            dbContext.SaveChanges();
            
            return Ok(newBoard.Id);
        }
        catch 
        {
            // TODO: Ask if we need this for production: logger.LogError(e, "Failed to create board for user {UserId}", saveBoardDto.CreatedById);
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpGet]
    public IActionResult GetByCriteria([FromQuery] SearchBoardDto searchBoardDto)
    {
        try
        {
            var userId = User.GetId();
            
            var data = 
                from boardMember in dbContext.BoardMembers.Where(bm => bm.UserId == userId)
                from board in dbContext.Boards.Where(b => b.Id == boardMember.BoardId)

                where searchBoardDto.Name == null || board.Name.ToLower().Contains(searchBoardDto.Name.ToLower())
                
                select new BoardDto
                {
                    Id = board.Id,
                    Name = board.Name,
                    CreatedById = board.CreatedById,
                    createdByName = board.CreatedBy.Username,
                    Description = board.Description,
                    CreatedAt = board.CreatedAt,
                    JoinedAt = boardMember.JoinedAt,
                    Role = boardMember.Role
                };
            
            return Ok(data);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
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