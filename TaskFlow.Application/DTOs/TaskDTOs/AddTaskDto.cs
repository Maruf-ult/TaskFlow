using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.TaskDTOs
{
    public class AddTaskDto
    {
        [Required]
        [MaxLength(250)]
        public required string Title { get; set; }

        [Required]
        [MaxLength(2000)]
        public required string Description { get; set; }

        [Required]
        public required Taskstatus Status { get; set; }

        [Required]
        public required TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }

    }
}
