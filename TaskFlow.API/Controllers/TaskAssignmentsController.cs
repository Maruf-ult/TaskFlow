using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Common;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskAssignmentsController : ControllerBase
    {
        private readonly ITaskAssignmentService _taskAssignmentService;

        public TaskAssignmentsController(ITaskAssignmentService taskAssignmentService)
        {
            _taskAssignmentService = taskAssignmentService;
        }

        // CREATE ASSIGNMENT
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] AddTaskAssigmentDto request)
        {
            var result = await _taskAssignmentService.CreateAsync(request);

            return Ok(new ApiResponse<TaskAssignmentDto>
            {
                Success = true,
                Message = "Task assigned successfully",
                Data = result
            });
        }

        // GET BY TASK ID
        [Authorize]
        [HttpGet("task/{taskId:guid}")]
        public async Task<IActionResult> GetByTaskId(
            Guid taskId,
            [FromQuery] TaskQueryDto query)
        {
            var result = await _taskAssignmentService.GetByTaskIdAsync(
                taskId,
                query.Search,
                query.SortBy,
                query.PageNumber,
                query.PageSize);

            return Ok(new ApiResponse<List<TaskAssignmentDto>>
            {
                Success = true,
                Message = "Task assignments retrieved successfully",
                Data = result
            });
        }

        // GET BY USER ID
        [Authorize]
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetByUserId(
            Guid userId,
            [FromQuery] TaskQueryDto query)
        {
            var result = await _taskAssignmentService.GetByUserIdAsync(
                userId,
                query.Search,
                query.SortBy,
                query.PageNumber,
                query.PageSize);

            return Ok(new ApiResponse<List<TaskAssignmentDto>>
            {
                Success = true,
                Message = "User task assignments retrieved successfully",
                Data = result
            });
        }

        // CHECK ASSIGNMENT
        [Authorize]
        [HttpGet("check")]
        public async Task<IActionResult> IsUserAssigned(
            Guid taskId,
            Guid userId)
        {
            var isAssigned = await _taskAssignmentService.IsUserAssignedAsync(taskId, userId);

            return Ok(new ApiResponse<bool>
            {
                Success = true,
                Message = "Assignment check completed",
                Data = isAssigned
            });
        }

        // DELETE ASSIGNMENT
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _taskAssignmentService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Assignment not found",
                    Errors = new List<string>
                    {
                        "Invalid assignment ID"
                    }
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Task assignment deleted successfully"
            });
        }
    }
}