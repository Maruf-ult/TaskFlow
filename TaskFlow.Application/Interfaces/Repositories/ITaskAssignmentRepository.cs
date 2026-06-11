
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces.Repositories
{
    public interface ITaskAssignmentRepository
    {
        public Task<TaskAssignment> CreateAsync(TaskAssignment assignment);

        public Task<List<TaskAssignment>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize);

        public Task<List<TaskAssignment>> GetByUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize);

        public Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId);

        public Task<bool> DeleteAsync(Guid id);


    }
}
