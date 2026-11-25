using Dapper;
using Microsoft.Data.SqlClient;
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public class DapperEmployeeRepository : IDapperEmployeeRepository
    {
        private readonly string _connectionString;

        public DapperEmployeeRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection was not found.");
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            const string sql = @"
                SELECT
                    Id,
                    EmployeeNumber,
                    FullName,
                    Department,
                    Designation,
                    JoiningDate,
                    EmploymentStatus,
                    ApplicationUserId
                FROM Employees
                ORDER BY FullName;";

            await using var connection =
                new SqlConnection(_connectionString);

            var employees = await connection.QueryAsync<Employee>(sql);

            return employees.ToList();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT
                    Id,
                    EmployeeNumber,
                    FullName,
                    Department,
                    Designation,
                    JoiningDate,
                    EmploymentStatus,
                    ApplicationUserId
                FROM Employees
                WHERE Id = @Id;";

            await using var connection =
                new SqlConnection(_connectionString);

            return await connection.QueryFirstOrDefaultAsync<Employee>(
                sql,
                new { Id = id });
        }
    }
}