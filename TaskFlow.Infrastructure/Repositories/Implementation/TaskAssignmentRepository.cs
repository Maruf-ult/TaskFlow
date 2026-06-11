using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories.Implementation
{

    public class TaskAssignmentRepository:ITaskAssignmentRepository
    {
        private readonly TaskDbContext _dbContext;

        public TaskAssignmentRepository(TaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskAssignment> CreateAsync(TaskAssignment assignment)
        {
            assignment.CreatedAt = DateTime.Now;
            await _dbContext.TaskAssignments.AddAsync(assignment);
            await _dbContext.SaveChangesAsync();
            return assignment;


        }

        public async Task<List<TaskAssignment>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext.TaskAssignments.Where(ta => ta.TaskId == taskId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(ta => ta.User!.Name.Contains(search) || ta.User.Email.Contains(search));
            }

            query = sortBy?.ToLower() switch
            {
                "name" => query.OrderBy(ta => ta.User!.Name),
                "name_desc" => query.OrderByDescending(ta => ta.User!.Name),
                "assignedat" => query.OrderBy(ta => ta.User!.CreatedAt),
                "assignedat_desc" => query.OrderByDescending(ta => ta.User!.CreatedAt),
            };

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return await query.ToListAsync();


        }

        public async Task<List<TaskAssignment>> GetByUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext.TaskAssignments.Where(ta => ta.UserId == userId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(ta => ta.User!.Name.Contains(search) || ta.User.Email.Contains(search));
            }

            query = sortBy?.ToLower() switch
            {
                "name" => query.OrderBy(ta => ta.User!.Name),
                "name_desc" => query.OrderByDescending(ta => ta.User!.Name),
                "assignedat" => query.OrderBy(ta => ta.User!.CreatedAt),
                "assignedat_desc" => query.OrderByDescending(ta => ta.User!.CreatedAt),
            };

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return await query.ToListAsync();
        }

        public async Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId)
        {
            return await _dbContext.TaskAssignments.AnyAsync(ta => ta.TaskId == taskId && ta.UserId == userId);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existingAssignment = await _dbContext.TaskAssignments.FirstOrDefaultAsync(ta => ta.Id == id);
            if (existingAssignment == null)
            {
                return false;
            }

            _dbContext.TaskAssignments.Remove(existingAssignment);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
