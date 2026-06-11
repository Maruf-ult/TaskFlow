
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface ITaskItemRepository
    {
        public Task<List<TaskItem>> GetByProjectIdAsync(Guid projectId,string? search,string? sortBy,int pageNumber,int pageSize);
        public Task<List<TaskItem>> GetByAssignedUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<TaskItem?> GetByIdAsync(Guid id);
        public Task<TaskItem> CreateAsync(TaskItem taskItem);
        public Task<TaskItem?> UpdateAsync(TaskItem taskItem);
        public Task<bool> DeleteAsync(Guid id);

    }
}
