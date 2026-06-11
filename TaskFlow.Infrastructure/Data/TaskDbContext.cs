using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data
{
    public class TaskDbContext:DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext>options ):base(options)
        {
            
        }
        public DbSet<User>Users { get; set; }
        public DbSet<Project>Projects { get; set; }
        public DbSet<TaskItem>Tasks { get; set; }
        public DbSet<TaskAssignment>TaskAssignments { get; set; }
        public  DbSet<Comment>Comments { get; set; }
    }
}
