using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.BoardLists;

public class UpdateBoardListDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    [Required]
    public double? Position { get; set; }

    [Required]
    public bool? IsArchived { get; set; }
}
