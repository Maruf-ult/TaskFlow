using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories.Implementation
{
    public class TaskItemRepository:ITaskItemRepository
    {
        private readonly TaskDbContext _dbContext;

        public TaskItemRepository(TaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<TaskItem>> GetByProjectIdAsync(Guid projectId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext.Tasks.Where(ta => ta.ProjectId == projectId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Title.Contains(search) || u.Description.Contains(search));
            }

            query = sortBy?.ToLower() switch
            {
                "title" => query.OrderBy(ta => ta.Title),
                "title_desc" => query.OrderByDescending(ta => ta.Title),
                "createdat" => query.OrderBy(ta => ta.CreatedAt),
                "createdat_desc" => query.OrderByDescending(ta => ta.CreatedAt),
            };

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return await query.ToListAsync();

        }
        public async Task<List<TaskItem>> GetByAssignedUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext.Tasks.Where(ta => ta.CreatedByUserId == userId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Title.Contains(search) || u.Description.Contains(search));
            }

            query = sortBy?.ToLower() switch
            {
                "title" => query.OrderBy(ta => ta.Title),
                "title_desc" => query.OrderByDescending(ta => ta.Title),
                "createdat" => query.OrderBy(ta => ta.CreatedAt),
                "createdat_desc" => query.OrderByDescending(ta => ta.CreatedAt),
            };

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return await query.ToListAsync();
        }
        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }
        public async Task<TaskItem> CreateAsync(TaskItem taskItem)
        {
            taskItem.CreatedAt = DateTime.UtcNow;
            await _dbContext.Tasks.AddAsync(taskItem);
            await _dbContext.SaveChangesAsync();
            return taskItem;
        }
        public async Task<TaskItem?> UpdateAsync(TaskItem taskItem)
        {
            var existingTask = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == taskItem.Id);

            if (existingTask == null)
            {
                return null;
            }
            existingTask.Title = taskItem.Title;
            existingTask.Description = taskItem.Description;
            existingTask.Status = taskItem.Status;
            existingTask.Priority = taskItem.Priority;
            existingTask.UpdatedAt = DateTime.UtcNow;

            if(existingTask.Status == Taskstatus.Complete)
            {
                existingTask.CompletedAt = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();
            return taskItem;

        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var existingTask = await _dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (existingTask == null)
            {
                return false;
            }

            _dbContext.Tasks.Remove(existingTask);
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
