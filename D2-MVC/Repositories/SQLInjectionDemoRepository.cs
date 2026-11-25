
using Microsoft.Data.SqlClient;
using System.Data;
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public class SQLInjectionDemoRepository
    {
        private readonly string _connectionString;

        public SQLInjectionDemoRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string not found.");
        }

        public async Task<List<Employee>> SearchEmployeesAsync(string searchTerm)
        {
            var employees = new List<Employee>();

            const string query = @"
                SELECT Id, EmployeeNumber, FullName,
                       Department, Designation, JoiningDate,
                       EmploymentStatus, ApplicationUserId
                FROM dbo.Employees
                WHERE FullName LIKE @SearchTerm";

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command =
                new SqlCommand(query, connection);

            // User input is passed as a parameter, not SQL code.
            command.Parameters.Add("@SearchTerm", SqlDbType.NVarChar, 100)
                .Value = $"%{searchTerm}%";

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                employees.Add(new Employee
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    EmployeeNumber = reader.GetString(reader.GetOrdinal("EmployeeNumber")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Department = reader.GetString(reader.GetOrdinal("Department")),
                    Designation = reader.GetString(reader.GetOrdinal("Designation")),
                    JoiningDate = reader.GetDateTime(reader.GetOrdinal("JoiningDate")),
                    EmploymentStatus = reader.GetString(reader.GetOrdinal("EmploymentStatus")),
                    ApplicationUserId = reader.IsDBNull(
                        reader.GetOrdinal("ApplicationUserId"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("ApplicationUserId"))
                });
            }

            return employees;
        }
    }
}
