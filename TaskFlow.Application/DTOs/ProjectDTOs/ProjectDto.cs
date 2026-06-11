
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.DTOs.ProjectDTOs
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public Guid OwnerId { get; set; }
        public required string OwnerName { get; set; }
        public bool IsDeleted { get; set; }
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public DateTime CreatedAt { get; set; }
    }
}
