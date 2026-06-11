using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.DTOs.CommentsDTOs;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.AuthDTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required UserRole Role { get; set; }
    }
}
