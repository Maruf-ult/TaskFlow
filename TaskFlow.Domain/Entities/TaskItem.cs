using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities
{
    public class TaskItem:BaseEntity
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required Taskstatus Status { get; set; }
        public required TaskPriority Priority { get; set; }
        public  DateTime DueDate { get; set; }
        public  Guid ProjectId { get; set; }
        public Project? Project { get; set; }
        public  Guid CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
        public DateTime? CompletedAt { get; set; }

        //navigation properties
        public ICollection<TaskAssignment> AssignedUsers { get; set; } = new List<TaskAssignment>();
        




    }
}
