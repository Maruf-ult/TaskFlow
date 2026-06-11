
namespace TaskFlow.Application.DTOs.CommentsDTOs
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public Guid UserId { get; set; }
        public required string UserName { get; set; }
        public required string Message { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
