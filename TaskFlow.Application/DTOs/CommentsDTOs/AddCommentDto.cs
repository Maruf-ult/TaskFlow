
using System.ComponentModel.DataAnnotations;


namespace TaskFlow.Application.DTOs.CommentsDTOs
{
    public class AddCommentDto
    {

        [Required]
        [MaxLength(1000)]
        public required string Message { get; set; }
    }
}
