using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.Boards;

public class SaveBoardDto
{
    [Required]
    [StringLength(40, MinimumLength = 3)]
    public string? Name  { get; set; }
    
    [StringLength(1000, MinimumLength = 3)]
    public string? Description { get; set; }
}