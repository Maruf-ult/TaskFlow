using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.CommentsDTOs;
using TaskFlow.Application.DTOs.Common;
using TaskFlow.Application.Interfaces.Services;

namespace TaskFlow.API.Controllers
{
    [Route("api/tasks/{taskId:guid}/comments")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetComments(Guid taskId, [FromQuery] TaskQueryDto query)
        {
            var comments = await _commentService.GetByTaskIdAsync(taskId, query.Search, query.SortBy, query.PageNumber, query.PageSize);

            return Ok(new ApiResponse<List<CommentDto>>
            {
                Success = true,
                Message = "Comments retrived successfully",
                Data = comments
            });
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult>GetCommentById(Guid id)
        {
            var comment = await _commentService.GetByIdAsync(id);

            if(comment == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Comment not found",
                    Errors = new List<string> { "Invalid comment id" }
                });
            }

            return Ok(new ApiResponse<CommentDto>
            {
                Success = true,
                Message = "Comment retrived successfully",
                Data = comment
            });

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateComment(Guid taskId, [FromBody] AddCommentDto request)
        {
            var comment = await _commentService.CreateAsync(taskId, request);

            return Ok(comment);

        }

        [Authorize]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateComment(
            Guid id,
            [FromBody] UpdateCommentDto request)
        {
            var updated = await _commentService.UpdateAsync(id, request);

            if (updated == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Comment not found",
                    Errors = new List<string> { "Invalid comment ID" }
                });
            }

            return Ok(new ApiResponse<CommentDto>
            {
                Success = true,
                Message = "Comment updated successfully",
                Data = updated
            });
        }

        // DELETE
        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var result = await _commentService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Comment not found",
                    Errors = new List<string> { "Invalid comment ID" }
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Comment deleted successfully"
            });
        }


    }
}
