using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;


namespace TaskFlow.Application.Interfaces.Services
{
    public interface ITaskAssignmentService
    {
        public Task<TaskAssignmentDto> CreateAsync(AddTaskAssigmentDto assignment);

        public Task<List<TaskAssignmentDto>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize);

        public Task<List<TaskAssignmentDto>> GetByUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize);

        public Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId);

        public Task<bool> DeleteAsync(Guid id);
    }
}
