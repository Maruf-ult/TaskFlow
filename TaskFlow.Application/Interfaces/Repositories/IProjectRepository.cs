
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        public Task<List<Project>> GetByOwnerIdAsync(Guid ownerId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<Project?> GetByIdAsync(Guid id);
        public Task<Project> CreateAsync(Project project);
        public Task<Project?> UpdateAsync(Project project);
        public Task<bool> DeleteAsync(Guid id);
    }
}
