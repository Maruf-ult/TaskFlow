using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Domain.Entities
{
    public class TaskAssignment:BaseEntity
    {
        public Guid TaskId { get; set; }
        public TaskItem? Task { get; set; }
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}
