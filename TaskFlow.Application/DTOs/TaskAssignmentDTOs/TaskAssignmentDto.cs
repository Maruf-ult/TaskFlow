using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.DTOs.TaskAssignmentDTOs
{
    public class TaskAssignmentDto
    {
        public Guid Id { get; set; }
        public Guid TaskId { get; set; }
        public string? Task { get; set; }
        public Guid UserId { get; set; }
        public string? User { get; set; }
        public DateTime AssignedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
