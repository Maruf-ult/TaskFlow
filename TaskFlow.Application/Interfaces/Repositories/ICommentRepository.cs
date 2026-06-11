
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface ICommentRepository
    {
        public Task<List<Comment>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<Comment?> GetByIdAsync(Guid id);
        public Task<Comment> CreateAsync(Comment comment);
        public Task<Comment?> UpdateAsync(Comment comment);
        public Task<bool> DeleteAsync(Guid id);

    }
}
