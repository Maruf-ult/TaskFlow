

using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs.ProjectDTOs
{
    public class UpdateProjectDto
    {

        [Required]
        [MaxLength(500)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(1000)]
        public required string Description { get; set; }

    }
}
