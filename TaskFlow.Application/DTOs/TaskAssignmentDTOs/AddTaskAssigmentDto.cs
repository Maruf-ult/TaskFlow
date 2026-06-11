using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TaskFlow.Application.DTOs.TaskAssignmentDTOs
{
    public class AddTaskAssigmentDto
    {
        [Required]
        public Guid UserId { get; set; }
        
    }
}
