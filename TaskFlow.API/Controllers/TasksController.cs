using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Common;
using TaskFlow.Application.DTOs.TaskDTOs;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskItemService _taskItemService;

        public TasksController(ITaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }

        // GET: tasks by project
        [Authorize]
        [HttpGet("project/{projectId:guid}")]
        public async Task<IActionResult> GetByProjectId(
            Guid projectId,
            [FromQuery] TaskQueryDto query)
        {
            var tasks = await _taskItemService.GetByProjectIdAsync(
                projectId,
                query.Search,
                query.SortBy,
                query.PageNumber,
                query.PageSize);

            return Ok(new ApiResponse<List<TaskDto>>
            {
                Success = true,
                Message = "Tasks retrieved successfully",
                Data = tasks
            });
        }

        // GET: tasks by user
        [Authorize]
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetByUserId(
            Guid userId,
            [FromQuery] TaskQueryDto query)
        {
            var tasks = await _taskItemService.GetByAssignedUserIdAsync(
                userId,
                query.Search,
                query.SortBy,
                query.PageNumber,
                query.PageSize);

            return Ok(new ApiResponse<List<TaskDto>>
            {
                Success = true,
                Message = "User tasks retrieved successfully",
                Data = tasks
            });
        }

        // GET: task by id
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _taskItemService.GetByIdAsync(id);

            if (task == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Task not found",
                    Errors = new List<string> { "Invalid task ID" }
                });
            }

            return Ok(new ApiResponse<TaskDto>
            {
                Success = true,
                Message = "Task retrieved successfully",
                Data = task
            });
        }

        // CREATE TASK
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddTaskDto request)
        {
            var task = await _taskItemService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = task.Id },
                new ApiResponse<TaskDto>
                {
                    Success = true,
                    Message = "Task created successfully",
                    Data = task
                });
        }

        // UPDATE TASK
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateTaskDto request)
        {
            var task = await _taskItemService.UpdateAsync(id, request);

            if (task == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Task not found",
                    Errors = new List<string> { "Invalid task ID" }
                });
            }

            return Ok(new ApiResponse<TaskDto>
            {
                Success = true,
                Message = "Task updated successfully",
                Data = task
            });
        }

        // DELETE TASK
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _taskItemService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Task not found",
                    Errors = new List<string> { "Invalid task ID" }
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Task deleted successfully"
            });
        }
    }
}