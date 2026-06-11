using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.ProjectDTOs;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Application.Repositories.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class ProjectService:IProjectService
    {
        private readonly IProjectRepository _ProjectRepository;
        private readonly IMapper _mapper;

        public ProjectService(IProjectRepository projectRepository,IMapper mapper)
        {
            _ProjectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<List<ProjectDto>> GetByOwnerIdAsync(Guid ownerId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var projects = await _ProjectRepository.GetByOwnerIdAsync(ownerId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<ProjectDto>>(projects);
        }
        public async Task<ProjectDto?> GetByIdAsync(Guid id)
        {
            var project = await _ProjectRepository.GetByIdAsync(id);
            return _mapper.Map < ProjectDto > (project);

        }
        public async Task<ProjectDto> CreateAsync(AddProjectDto project)
        {
            var ProjectEntity = _mapper.Map<Project>(project);
            var createdProject = await _ProjectRepository.CreateAsync(ProjectEntity);
            return _mapper.Map<ProjectDto>(createdProject);
        }
        public async Task<ProjectDto?> UpdateAsync(Guid id, UpdateProjectDto project)
        {
            var updateEnitity = new Project
            {
                Id = id,
                Name = project.Name,
                Description = project.Description

            };
            var updated = await _ProjectRepository.UpdateAsync(updateEnitity);
            if(updated == null)
            {
                return null;
            }
            return _mapper.Map<ProjectDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _ProjectRepository.DeleteAsync(id);
        }
    }
}
