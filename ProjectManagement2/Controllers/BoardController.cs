using Microsoft.AspNetCore.Mvc;
using ProjectManagement2.DbContexts;

namespace ProjectManagement2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BoardController(ProjectManagement2Context dbContext) : ControllerBase
{
    private readonly ProjectManagement2Context _dbContext = dbContext;

    // [HttpGet]
    // public IActionResult GetAllBoards()
    // {
    //     try
    //     {
    //         var data = from board in _dbContext.Boards
    //         
    //         return Ok(data);
    //     }
    //     catch (Exception e)
    //     {
    //         return StatusCode(500, new Exception("An unexpected error occurred"));
    //     }
    // }
}