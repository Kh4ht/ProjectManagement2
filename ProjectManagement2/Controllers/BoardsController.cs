using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
                return BadRequest(new { message = "CreatorId not found" });
            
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

    [HttpPut("{id:long}")]
    public IActionResult Update(long id, [FromBody] UpdateBoardDto updateBoardDto)
    {
        try
        {
            var board = dbContext.Boards.FirstOrDefault(b => b.Id == id);
            var userId = User.GetId();

            if (board == null)
                return NotFound(new { message = "Board not found" });

            if (!IsBoardOwner(id, userId))
                return StatusCode(403, new { message = "Only the board owner can update the board" });

            if (BoardNameExistsForUser(userId, updateBoardDto.Name!, id))
                return Conflict(new { message = "Board name already exists" });

            board.Name = updateBoardDto.Name!;
            board.Description = updateBoardDto.Description;

            try
            {
                dbContext.SaveChanges();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Board name already exists" });
            }

            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpDelete("{id:long}")]
    public IActionResult Delete(long id)
    {
        try
        {
            var board = dbContext.Boards.FirstOrDefault(b => b.Id == id);

            if (board == null)
                return NotFound(new { message = "Board not found" });

            if (!IsBoardOwner(id, User.GetId()))
                return StatusCode(403, new { message = "Only the board owner can delete the board" });

            dbContext.Boards.Remove(board);
            dbContext.SaveChanges();

            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    #region Board Helpers

    private bool CreatorIdExists(long userId) => dbContext.Users.Any(u => u.Id == userId);
    private bool BoardNameExistsForUser(long userId, string newBoardName, long? excludeBoardId = null) =>
        dbContext.BoardMembers.Any(bm => bm.UserId == userId
            && bm.Board!.Name == newBoardName
            && (excludeBoardId == null || bm.BoardId != excludeBoardId));

    #endregion

    #region BoardMember Helpers

    private bool BoardMemberExists(BoardMember newBoardMember) => dbContext.BoardMembers.Any(b => b.Id == newBoardMember.Id && b.UserId == newBoardMember.UserId);
    private bool IsBoardOwner(long boardId, long userId) =>
        dbContext.BoardMembers.Any(bm => bm.BoardId == boardId && bm.UserId == userId && bm.Role == BoardRole.Owner);

    #endregion
}