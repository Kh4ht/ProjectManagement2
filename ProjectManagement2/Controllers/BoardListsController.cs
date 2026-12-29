using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.BoardLists;
using ProjectManagement2.Extensions;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BoardListsController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveBoardListDto saveBoardListDto)
    {
        try
        {
            var boardId = saveBoardListDto.BoardId!.Value;

            if (!BoardExists(boardId))
                return NotFound(new { message = "Board not found" });
            
            if (!BoardBelongsToUser(boardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });
            
            var newBoardList = new BoardList
            {
                BoardId = boardId,
                Name = saveBoardListDto.Name!,
                Position = GetNextPosition(boardId),
            };

            dbContext.BoardLists.Add(newBoardList);
            dbContext.SaveChanges();

            return Ok(newBoardList.Id);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpGet]
    public IActionResult GetByCriteria([FromQuery] SearchBoardListDto searchBoardListDto)
    {
        try
        {
            var userId = User.GetId();

            var data =
                from boardMember in dbContext.BoardMembers.Where(bm => bm.UserId == userId)
                from boardList in dbContext.BoardLists.Where(bl => bl.BoardId == boardMember.BoardId)

                where (searchBoardListDto.BoardId == null || boardList.BoardId == searchBoardListDto.BoardId)
                    && (searchBoardListDto.Name == null || boardList.Name.ToLower().Contains(searchBoardListDto.Name.ToLower()))

                select new BoardListDto
                {
                    Id = boardList.Id,
                    Name = boardList.Name,
                    Position = boardList.Position,
                    IsArchived = boardList.IsArchived,
                    CreatedAt = boardList.CreatedAt
                };

            return Ok(data);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpPut("{id:long}")]
    public IActionResult Update(long id, [FromBody] UpdateBoardListDto updateBoardListDto)
    {
        try
        {
            var boardList = dbContext.BoardLists.FirstOrDefault(bl => bl.Id == id);

            if (boardList == null)
                return NotFound(new { message = "BoardList not found" });

            if (!BoardBelongsToUser(boardList.BoardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });

            boardList.Name = updateBoardListDto.Name!;
            boardList.Position = updateBoardListDto.Position!.Value;
            boardList.IsArchived = updateBoardListDto.IsArchived!.Value;

            dbContext.SaveChanges();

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
            var boardList = dbContext.BoardLists.FirstOrDefault(bl => bl.Id == id);

            if (boardList == null)
                return NotFound(new { message = "BoardList not found" });

            if (!BoardBelongsToUser(boardList.BoardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });

            dbContext.BoardLists.Remove(boardList);
            dbContext.SaveChanges();

            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    #region BoardList Helpers

    private bool BoardExists(long boardId) => dbContext.Boards.Any(b => b.Id == boardId);
    private int GetNextPosition(long boardId) =>
        (dbContext.BoardLists.Where(c => c.BoardId == boardId).Max(c => (int?)c.Position) ?? 0) + 1;
    private bool BoardBelongsToUser(long boardId, long userId) =>
        dbContext.BoardMembers.Any(bm => bm.UserId == userId && bm.BoardId == boardId);
    
    #endregion
}
