using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.TaskDTOs
{
    public class TaskDto
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required Taskstatus Status { get; set; }
        public required TaskPriority Priority { get; set; }
        public DateTime DueDate { get; set; }
        public Guid ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public Guid CreatedByUserId { get; set; }
        public string? CreatedByUserName { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<TaskAssignmentDto> AssignedUsers { get; set; } = new List<TaskAssignmentDto>();
    }
}
