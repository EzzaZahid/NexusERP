using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public interface IDapperEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
    }
}