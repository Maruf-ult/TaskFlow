using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.ProjectDTOs;


namespace TaskFlow.Application.Interfaces.Services
{
    public interface IProjectService
    {
        public Task<List<ProjectDto>> GetByOwnerIdAsync(Guid ownerId, string? search, string? sortBy, int pageNumber, int pageSize);
        public Task<ProjectDto?> GetByIdAsync(Guid id);
        public Task<ProjectDto> CreateAsync(AddProjectDto project);
        public Task<ProjectDto?> UpdateAsync(Guid id,UpdateProjectDto project);
        public Task<bool> DeleteAsync(Guid id);
    }
}
