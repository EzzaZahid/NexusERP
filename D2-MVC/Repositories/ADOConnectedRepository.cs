
using Microsoft.Data.SqlClient;
using NexusERP_D2.Models;

namespace NexusERP_D2.Repositories
{
    public class ADOConnectedRepository
    {
        private readonly string _connectionString;

        public ADOConnectedRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string not found.");
        }

        // 1. ExecuteReader: Retrieve all employees
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            var employees = new List<Employee>();

            const string query = @"
                SELECT Id, EmployeeNumber, FullName,
                       Department, Designation, JoiningDate,
                       EmploymentStatus, ApplicationUserId
                FROM Employees";

            await using var connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            await using var command =
                new SqlCommand(query, connection);

            await using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var employee = new Employee
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    EmployeeNumber = reader.GetString(
                        reader.GetOrdinal("EmployeeNumber")),
                    FullName = reader.GetString(
                        reader.GetOrdinal("FullName")),
                    Department = reader.GetString(
                        reader.GetOrdinal("Department")),
                    Designation = reader.GetString(
                        reader.GetOrdinal("Designation")),
                    JoiningDate = reader.GetDateTime(
                        reader.GetOrdinal("JoiningDate")),
                    EmploymentStatus = reader.GetString(
                        reader.GetOrdinal("EmploymentStatus")),
                    ApplicationUserId = reader.IsDBNull(
                        reader.GetOrdinal("ApplicationUserId"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("ApplicationUserId"))
                };

                employees.Add(employee);
            }

            return employees;
        }

        // 2. ExecuteScalar: Retrieve one value (employee count)
        public async Task<int> GetEmployeeCountAsync()
        {
            const string query =
                "SELECT COUNT(*) FROM Employees";

            await using var connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            await using var command =
                new SqlCommand(query, connection);

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // 3. ExecuteNonQuery: Update employee status
        public async Task<int> UpdateEmployeeStatusAsync(
            int employeeId,
            string newStatus)
        {
            const string query = @"
                UPDATE Employees
                SET EmploymentStatus = @Status
                WHERE Id = @Id";

            await using var connection =
                new SqlConnection(_connectionString);

            await connection.OpenAsync();

            await using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Status", newStatus);
            command.Parameters.AddWithValue("@Id", employeeId);

            return await command.ExecuteNonQueryAsync();
        }
    }
}
