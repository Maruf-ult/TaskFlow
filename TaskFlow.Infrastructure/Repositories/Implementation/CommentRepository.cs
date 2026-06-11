using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories.Implementation
{
    public class CommentRepository:ICommentRepository
    {
        private readonly TaskDbContext _dbContext;

        public CommentRepository(TaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Comment>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext
                        .Comments.Where(c => c.TaskId == taskId)
                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c=> c.Message.Contains(search));
            }

            query = sortBy?.ToLower() switch
            {
                "createdat" => query.OrderBy(c => c.CreatedAt),
                "createdat_desc" => query.OrderByDescending(c => c.CreatedAt),
                _ => query.OrderByDescending(c => c.CreatedAt) 
            };

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return await query.ToListAsync();
    

        }
        public async Task<Comment?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<Comment> CreateAsync(Comment comment)
        {
            comment.CreatedAt = DateTime.UtcNow;
            await _dbContext.Comments.AddAsync(comment);
            await _dbContext.SaveChangesAsync();
            return comment;
            
        }
        public async Task<Comment?> UpdateAsync(Comment comment)
        {
            var existingComment = await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == comment.Id);

            if (existingComment == null) {
                return null;
            }

            existingComment.Message = comment.Message;
            existingComment.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return existingComment;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var existingComment = await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);

            if (existingComment == null) {
                return false;
            }
            _dbContext.Comments.Remove(existingComment);
            await _dbContext.SaveChangesAsync();
            return true;

        }
    }
}
