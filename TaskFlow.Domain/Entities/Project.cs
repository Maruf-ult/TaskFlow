using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Domain.Entities
{
    public class Project:BaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public Guid OwnerId { get; set; }
        public User? Owner { get; set; }
        public bool IsDeleted { get; set; }

        //navigation properties
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
