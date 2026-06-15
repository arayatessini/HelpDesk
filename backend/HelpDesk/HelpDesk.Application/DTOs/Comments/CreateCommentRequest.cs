using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Application.DTOs.Comments;

public class CreateCommentRequest
{
    [Required]
    [StringLength(1000, MinimumLength = 2)]
    public string Text { get; set; } = string.Empty;
}