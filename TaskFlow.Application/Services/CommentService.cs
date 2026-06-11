using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.CommentsDTOs;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services
{
    public class CommentService:ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IMapper _mapper;
        public CommentService(ICommentRepository commentRepository, IMapper mapper)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
        }
        public async Task<List<CommentDto>> GetByTaskIdAsync(Guid taskId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var comments =  await _commentRepository.GetByTaskIdAsync(taskId, search, sortBy, pageNumber, pageSize);
            return _mapper.Map<List<CommentDto>>(comments);
        }
        public async Task<CommentDto?> GetByIdAsync(Guid id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            return _mapper.Map<CommentDto?>(comment);
        }
        public async Task<CommentDto> CreateAsync(Guid taskId, AddCommentDto comment)
        {
            var commentEntity = _mapper.Map<Comment>(comment);

            commentEntity.TaskId = taskId; // assign from route

            var createdComment = await _commentRepository.CreateAsync(commentEntity);

            return _mapper.Map<CommentDto>(createdComment);
        }
        public async Task<CommentDto?> UpdateAsync(Guid id,UpdateCommentDto comment)
        {
            var updateEntity = new Comment
            {
                Id = id,
                Message = comment.Message
            };

            var updated = await _commentRepository.UpdateAsync(updateEntity);
            if (updated == null) return null;
            return _mapper.Map<CommentDto>(updated);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _commentRepository.DeleteAsync(id);
        }
    }
}
