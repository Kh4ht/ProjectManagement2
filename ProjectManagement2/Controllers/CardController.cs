using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.Constants;
using ProjectManagement2.DbContexts;
using ProjectManagement2.Dtos.Cards;
using ProjectManagement2.Extensions;
using ProjectManagement2.Models;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CardController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveCardDto saveCardDto)
    {
        try
        {
            var boardListId = saveCardDto.BoardListId!.Value;
            var creatorId = User.GetId();

            if (!BoardListExists(boardListId))
                return BadRequest(new { message = "BoardList not found" });

            if (!CreatorIdExists(creatorId))
                return BadRequest(new { message = "CreatorId not found" });

            var newCard = new ListCard
            {
                BoardListId = boardListId,
                Title = saveCardDto.Title!,
                Description = saveCardDto.Description,
                Position = saveCardDto.Position,  // TODO: Set positon automatically (cards count + 1), order last
                DueDate = saveCardDto.DueDate,
                CreatedById = creatorId
            };

            dbContext.ListCards.Add(newCard);
            dbContext.SaveChanges();

            return Ok(newCard.Id);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    #region Card Helpers

    private bool BoardListExists(long boardListId) => dbContext.BoardLists.Any(bl => bl.Id == boardListId);
    private bool CreatorIdExists(long userId) => dbContext.Users.Any(u => u.Id == userId);

    #endregion
}
