using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Common;
using TaskFlow.Application.DTOs.ProjectDTOs;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: projects by owner
        [Authorize(Roles = "Admin")]
        [HttpGet("owner/{ownerId:guid}")]
        public async Task<IActionResult> GetByOwnerId(
            Guid ownerId,
            [FromQuery] TaskQueryDto request)
        {
            var projects = await _projectService.GetByOwnerIdAsync(
                ownerId,
                request.Search,
                request.SortBy,
                request.PageNumber,
                request.PageSize);

            return Ok(new ApiResponse<List<ProjectDto>>
            {
                Success = true,
                Message = "All projects retrieved successfully",
                Data = projects
            });
        }

        // GET: project by id
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var project = await _projectService.GetByIdAsync(id);

            if (project == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Project not found",
                    Errors = new List<string> { "Invalid project ID" }
                });
            }

            return Ok(new ApiResponse<ProjectDto>
            {
                Success = true,
                Message = "Project retrieved successfully",
                Data = project
            });
        }

        // CREATE
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] AddProjectDto request)
        {
            var project = await _projectService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = project.Id },
                new ApiResponse<ProjectDto>
                {
                    Success = true,
                    Message = "Project created successfully",
                    Data = project
                });
        }

        // UPDATE
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateProjectDto request)
        {
            var project = await _projectService.UpdateAsync(id, request);

            if (project == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Project not found",
                    Errors = new List<string> { "Invalid project ID" }
                });
            }

            return Ok(new ApiResponse<ProjectDto>
            {
                Success = true,
                Message = "Project updated successfully",
                Data = project
            });
        }

        // DELETE
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _projectService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Project not found",
                    Errors = new List<string> { "Invalid project ID" }
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Project deleted successfully"
            });
        }
    }
}