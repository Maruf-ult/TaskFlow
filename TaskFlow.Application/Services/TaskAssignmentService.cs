using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class TaskAssignmentService:ITaskAssignmentService
    {
        private readonly ITaskAssignmentRepository _taskAssignmentRepository;
        private readonly IMapper _mapper;

        public TaskAssignmentService(ITaskAssignmentRepository taskAssignmentRepository,IMapper mapper)
        {
            _taskAssignmentRepository = taskAssignmentRepository;
            _mapper = mapper;
        }
        public async Task<TaskAssignmentDto> CreateAsync(AddTaskAssigmentDto assignment)
        {
            var TaskAssignmentEntity = _mapper.Map<TaskAssignment>(assignment);
            var createdEntity = await _taskAssignmentRepository.CreateAsync(TaskAssignmentEntity);
            return _mapper.Map<TaskAssignmentDto>(createdEntity);
        }

        public async Task<List<TaskAssignmentDto>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var taskAssignment = await _taskAssignmentRepository.GetByTaskIdAsync(taskId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<TaskAssignmentDto>>(taskAssignment);

        }

        public async Task<List<TaskAssignmentDto>> GetByUserIdAsync(Guid userId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var taskAssignments = await _taskAssignmentRepository.GetByUserIdAsync(userId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<TaskAssignmentDto>>(taskAssignments);
        }

        public async Task<bool> IsUserAssignedAsync(Guid taskId, Guid userId)
        {
            return await _taskAssignmentRepository.IsUserAssignedAsync(taskId, userId);        

        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _taskAssignmentRepository.DeleteAsync(id);
        }
    }
}
