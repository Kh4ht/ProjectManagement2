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
public class CardsController(ProjectManagement2Context dbContext) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] SaveCardDto saveCardDto)
    {
        try
        {
            var boardListId = saveCardDto.BoardListId;
            
            var boardList =  dbContext.BoardLists.FirstOrDefault(bl => bl.Id == boardListId);
            
            if (boardList == null)
                return NotFound(new { message = "BoardList not found" });
            
            var creatorId = User.GetId();
            var boardId = dbContext.Boards.FirstOrDefault(b => b.Id == boardList!.BoardId)!.Id;

            if (!BoardListExists(boardListId))
                return BadRequest(new { message = "BoardList not found" });

            if (!CreatorIdExists(creatorId))
                return BadRequest(new { message = "CreatorId not found" });

            if (!BoardBelongsToUser(boardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });
            
            var newCard = new Card
            {
                BoardListId = boardListId,
                Title = saveCardDto.Title!,
                Description = saveCardDto.Description,
                Position = GetNextPosition(boardListId),
                DueDate = saveCardDto.DueDate,
                CreatedById = creatorId
            };

            dbContext.Cards.Add(newCard);
            dbContext.SaveChanges();

            return Ok(newCard.Id);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpGet]
    public IActionResult GetByCriteria([FromQuery] SearchCardDto searchCardDto)
    {
        try
        {
            var userId = User.GetId();

            var data =
                from boardMember in dbContext.BoardMembers.Where(bm => bm.UserId == userId)
                from boardList in dbContext.BoardLists.Where(bl => bl.BoardId == boardMember.BoardId)
                from card in dbContext.Cards.Where(c => c.BoardListId == boardList.Id)

                where (searchCardDto.BoardListId == null || card.BoardListId == searchCardDto.BoardListId)
                    && (searchCardDto.Title == null || card.Title.ToLower().Contains(searchCardDto.Title.ToLower()))

                select new CardDto
                {
                    Id = card.Id,
                    BoardListId = card.BoardListId,
                    Title = card.Title,
                    Description = card.Description,
                    Position = card.Position,
                    DueDate = card.DueDate,
                    IsCompleted = card.IsCompleted,
                    IsArchived = card.IsArchived,
                    CreatedAt = card.CreatedAt,
                    CreatedById = card.CreatedById
                };

            return Ok(data);
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    [HttpPut("{id:long}")]
    public IActionResult Update(long id, [FromBody] UpdateCardDto updateCardDto)
    {
        try
        {
            var card = dbContext.Cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
                return NotFound(new { message = "Card not found" });

            var currentBoardList = dbContext.BoardLists.FirstOrDefault(bl => bl.Id == card.BoardListId);

            if (currentBoardList == null)
                return NotFound(new { message = "BoardList not found" });

            if (!BoardBelongsToUser(currentBoardList.BoardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });

            var targetBoardListId = updateCardDto.BoardListId!.Value;

            if (targetBoardListId != card.BoardListId)
            {
                var targetBoardList = dbContext.BoardLists.FirstOrDefault(bl => bl.Id == targetBoardListId);

                if (targetBoardList == null)
                    return NotFound(new { message = "BoardList not found" });

                if (!BoardBelongsToUser(targetBoardList.BoardId, User.GetId()))
                    return StatusCode(403, new { message = "You are not a member of this board" });
            }

            card.BoardListId = targetBoardListId;
            card.Title = updateCardDto.Title!;
            card.Description = updateCardDto.Description;
            card.Position = updateCardDto.Position!.Value;
            card.DueDate = updateCardDto.DueDate;
            card.IsCompleted = updateCardDto.IsCompleted!.Value;
            card.IsArchived = updateCardDto.IsArchived!.Value;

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
            var card = dbContext.Cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
                return NotFound(new { message = "Card not found" });

            var boardList = dbContext.BoardLists.FirstOrDefault(bl => bl.Id == card.BoardListId);

            if (boardList == null)
                return NotFound(new { message = "BoardList not found" });

            if (!BoardBelongsToUser(boardList.BoardId, User.GetId()))
                return StatusCode(403, new { message = "You are not a member of this board" });

            dbContext.Cards.Remove(card);
            dbContext.SaveChanges();

            return NoContent();
        }
        catch
        {
            return StatusCode(500, new { message = ResponseMsg.C500 });
        }
    }

    #region Card Helpers

    private bool BoardListExists(long boardListId) => dbContext.BoardLists.Any(bl => bl.Id == boardListId);
    private bool CreatorIdExists(long userId) => dbContext.Users.Any(u => u.Id == userId);
    private int GetNextPosition(long boardListId) =>
        (dbContext.Cards.Where(c => c.BoardListId == boardListId).Max(c => (int?)c.Position) ?? 0) + 1;
    private bool BoardBelongsToUser(long boardId, long userId) =>
        dbContext.BoardMembers.Any(bm => bm.UserId == userId && bm.BoardId == boardId);
    
    #endregion
}
