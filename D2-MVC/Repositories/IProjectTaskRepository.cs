
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public interface IProjectTaskRepository
    {
        Task<List<ProjectTask>> GetAllAsync(int? projectId = null);
        Task<ProjectTask?> GetByIdAsync(int id);
        Task AddAsync(ProjectTask task);
        Task UpdateAsync(ProjectTask task);
        Task DeleteAsync(ProjectTask task);
        Task<ProjectTask?> GetAssignedTaskAsync(int taskId, int employeeId);
        Task<List<ProjectTask>> GetByEmployeeIdAsync(int employeeId);
    }
}
