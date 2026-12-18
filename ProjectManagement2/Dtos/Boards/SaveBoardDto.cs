using System.ComponentModel.DataAnnotations;

namespace ProjectManagement2.Dtls.Boards;

public class SaveBoardDto
{
    [Required]
    [StringLength(40, MinimumLength = 3)]
    public string Name  { get; set; }
    
    [Required]
    public long CreatedById { get; set; }
    
    [StringLength(1000, MinimumLength = 3)]
    public string? Description { get; set; }
}