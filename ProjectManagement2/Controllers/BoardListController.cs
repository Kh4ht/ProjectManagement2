using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.BoardLists;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BoardListController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveBoardListDto saveBoardListDto)
    {
        try
        {
            var boardId = saveBoardListDto.BoardId!.Value;

            if (!BoardExists(boardId))
                return BadRequest(new { message = "Board not found" });

            var newBoardList = new BoardList
            {
                BoardId = boardId,
                Name = saveBoardListDto.Name!,
                Position = saveBoardListDto.Position // TODO: Set positon automatically (list count + 1), order last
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

    #region BoardList Helpers

    private bool BoardExists(long boardId) => dbContext.Boards.Any(b => b.Id == boardId);

    #endregion
}
