using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Application.Repositories.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories.Implementation
{
    public class ProjectRepository:IProjectRepository
    {
        private readonly TaskDbContext _dbContext;

        public ProjectRepository(TaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Project>> GetByOwnerIdAsync(Guid ownerId, string? search, string? sortBy, int pageNumber, int pageSize)
        {
            var query = _dbContext.Projects
                       .Where(u => u.OwnerId == ownerId)
                       .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            query = sortBy?.ToLower() switch {
                "name" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "date" => query.OrderBy(p => p.CreatedAt),
                "date_desc" => query.OrderByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            query = query
                   .Skip((pageNumber - 1) * pageSize)
                   .Take(pageSize);

            return await query.ToListAsync();

        }
        public async Task<Project?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<Project> CreateAsync(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            await _dbContext.Projects.AddAsync(project);
            await _dbContext.SaveChangesAsync();
            return project;
        }
        public async Task<Project?> UpdateAsync(Project project)
        {
            var existingProject = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);
            if (existingProject == null)
            {
                return null;
            }

            existingProject.Name = project.Name;
            existingProject.Description = project.Description;
            existingProject.IsDeleted = project.IsDeleted;
            existingProject.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return existingProject;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id);
            if (project == null)
            {
                return false;
            }

            //soft delete
            //project.IsDeleted = true;

            _dbContext.Projects.Remove(project);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
