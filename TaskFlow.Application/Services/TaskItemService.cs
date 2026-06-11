using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.TaskDTOs;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class TaskItemService:ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository;
        private readonly IMapper _mapper;

        public TaskItemService(ITaskItemRepository taskItemRepository,IMapper mapper)
        {
            _taskItemRepository = taskItemRepository;
            _mapper = mapper;
        }
        public async Task<List<TaskDto>> GetByProjectIdAsync(Guid projectId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var tasks = await _taskItemRepository.GetByProjectIdAsync(projectId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<TaskDto>>(tasks);
        }
        public async Task<List<TaskDto>> GetByAssignedUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var tasks = await _taskItemRepository.GetByAssignedUserIdAsync(userId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<TaskDto>>(tasks);
        }
        public async Task<TaskDto?> GetByIdAsync(Guid id)
        {
            var task = await _taskItemRepository.GetByIdAsync(id);
            return _mapper.Map<TaskDto>(task);
        }
        public async Task<TaskDto> CreateAsync(AddTaskDto taskItem)
        {
            var taskEntity = _mapper.Map<TaskItem>(taskItem);
            var createdEntity = await _taskItemRepository.CreateAsync(taskEntity);
            return _mapper.Map<TaskDto>(createdEntity);
        }
        public async Task<TaskDto?> UpdateAsync(Guid id, UpdateTaskDto taskItem)
        {
            var updatedTask = new TaskItem
            {
                Id = id,
                Title = taskItem.Title,
                Description = taskItem.Description,
                Status = taskItem.Status,
                Priority = taskItem.Priority,
                DueDate = taskItem.DueDate,
            };
            var updated = await _taskItemRepository.UpdateAsync(updatedTask);
            if(updated == null)
            {
                return null;
            }
            return _mapper.Map<TaskDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _taskItemRepository.DeleteAsync(id);
        }
    }
}
