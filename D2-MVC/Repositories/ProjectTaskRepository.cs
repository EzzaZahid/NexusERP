
using Microsoft.EntityFrameworkCore;
using NexusERP_D2.Data;
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public class ProjectTaskRepository : IProjectTaskRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectTaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectTask>> GetAllAsync(int? projectId = null)
        {
            var query = _context.ProjectTasks
                .AsNoTracking()
                .Include(t => t.Project)
                    .ThenInclude(p => p!.Client)
                .Include(t => t.AssignedEmployee)
                .AsQueryable();

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectId == projectId.Value);

            return await query
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<ProjectTask?> GetByIdAsync(int id)
        {
            return await _context.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.AssignedEmployee)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task AddAsync(ProjectTask task)
        {
            await _context.ProjectTasks.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProjectTask task)
        {
            _context.ProjectTasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ProjectTask task)
        {
            _context.ProjectTasks.Remove(task);
            await _context.SaveChangesAsync();
        }
        public async Task<ProjectTask?> GetAssignedTaskAsync( int taskId,int employeeId)
        {
            return await _context.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.AssignedEmployee)
                .FirstOrDefaultAsync(t =>
                    t.Id == taskId &&
                    t.AssignedEmployeeId == employeeId);
        }

        public async Task<List<ProjectTask>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.ProjectTasks
                .AsNoTracking()
                .Include(t => t.Project)
                .Include(t => t.AssignedEmployee)
                .Where(t => t.AssignedEmployeeId == employeeId)
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }
    }
}
