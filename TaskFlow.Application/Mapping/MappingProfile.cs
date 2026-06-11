using AutoMapper;
using TaskFlow.Domain.Entities;
using TaskFlow.Application.DTOs.ProjectDTOs;
using TaskFlow.Application.DTOs.TaskDTOs;
using TaskFlow.Application.DTOs.TaskAssignmentDTOs;
using TaskFlow.Application.DTOs.AuthDTOs;
using TaskFlow.Application.DTOs.CommentsDTOs;

namespace TaskFlow.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Project <-> ProjectDto
            CreateMap<Project, ProjectDto>()
                .ForMember(dest => dest.OwnerName,
                           opt => opt.MapFrom(src => src.Owner != null ? src.Owner.Name : string.Empty))
                .ForMember(dest => dest.Tasks, opt => opt.MapFrom(src => src.Tasks));

            CreateMap<ProjectDto, Project>()
                .ForMember(dest => dest.Owner, opt => opt.Ignore())
                .ForMember(dest => dest.Tasks, opt => opt.Ignore());

            // TaskItem <-> TaskDto
            CreateMap<TaskItem, TaskDto>()
                .ForMember(dest => dest.ProjectName,
                           opt => opt.MapFrom(src => src.Project != null ? src.Project.Name : null))
                .ForMember(dest => dest.CreatedByUserName,
                           opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.Name : null))
                .ForMember(dest => dest.AssignedUsers, opt => opt.MapFrom(src => src.AssignedUsers));

            CreateMap<TaskDto, TaskItem>()
                .ForMember(dest => dest.Project, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedUsers, opt => opt.Ignore());

            // TaskAssignment <-> TaskAssignmentDto
            CreateMap<TaskAssignment, TaskAssignmentDto>()
                .ForMember(dest => dest.Task, opt => opt.MapFrom(src => src.Task != null ? src.Task.Title : null))
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null));

            CreateMap<TaskAssignmentDto, TaskAssignment>()
                .ForMember(dest => dest.Task, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());

            // User <-> UserDto
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>().ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            // Comment <-> CommentDto
            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : string.Empty));

            CreateMap<CommentDto, Comment>().ForMember(dest => dest.User, opt => opt.Ignore())
                                           .ForMember(dest => dest.Task, opt => opt.Ignore());
        }
    }
}