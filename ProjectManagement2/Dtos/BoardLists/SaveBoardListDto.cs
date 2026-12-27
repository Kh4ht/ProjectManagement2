using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.BoardLists;

public class SaveBoardListDto
{
    [Required]
    public long? BoardId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    public double Position { get; set; }
}
