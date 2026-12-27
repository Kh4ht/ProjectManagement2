using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtos.Cards;

public class SaveCardDto
{
    [Required]
    public long? BoardListId { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }

    public double Position { get; set; }

    public DateTime? DueDate { get; set; }
}
