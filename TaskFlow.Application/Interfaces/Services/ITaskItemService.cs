using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.TaskDTOs;


namespace TaskFlow.Application.Interfaces.Services
{
    public interface ITaskItemService
    {
        public Task<List<TaskDto>> GetByProjectIdAsync(Guid projectId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<List<TaskDto>> GetByAssignedUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<TaskDto?> GetByIdAsync(Guid id);
        public Task<TaskDto> CreateAsync(AddTaskDto taskItem);
        public Task<TaskDto?> UpdateAsync(Guid id,UpdateTaskDto taskItem);
        public Task<bool> DeleteAsync(Guid id);
    }
}
