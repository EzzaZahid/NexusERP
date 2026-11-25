
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync(string? search = null);

        Task<Project?> GetByIdAsync(int id);

        Task AddAsync(Project project);

        Task UpdateAsync(Project project);

        Task DeleteAsync(Project project);
    }
}
