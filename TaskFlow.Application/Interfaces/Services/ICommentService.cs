using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.CommentsDTOs;


namespace TaskFlow.Application.Interfaces.Services
{
    public interface ICommentService
    {
        public Task<List<CommentDto>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<CommentDto?> GetByIdAsync(Guid id);
        public Task<CommentDto> CreateAsync(Guid taskId,AddCommentDto comment);
        public Task<CommentDto?> UpdateAsync(Guid id,UpdateCommentDto comment);
        public Task<bool> DeleteAsync(Guid id);
    }
}
